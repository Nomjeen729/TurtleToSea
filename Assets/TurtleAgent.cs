using Unity.MLAgents;
using Unity.MLAgents.Actuators;
using Unity.MLAgents.Sensors;
using Unity.MLAgents.Policies;
using UnityEngine;
using UnityEngine.InputSystem;

[RequireComponent(typeof(Rigidbody))]
public class TurtleAgent : Agent
{
    [SerializeField] private Transform spawn;
    [SerializeField] private Collider waterGoal;
    [SerializeField] private Collider rockLeft;
    [SerializeField] private Collider rockRight;

    public event System.Action<string> EpisodeFinished;
    private bool presentingEpisode;
    private Transform adventureSpawn;
    private Collider adventureGoal;
    private Collider[] adventureObstacles;
    private Collider[] checkpoints;
    private Bounds adventureBounds;
    private int checkpointIndex;

    public int CheckpointsPassed => checkpointIndex;
    public float EpisodeReward { get; private set; }
    public int Decisions { get; private set; }
    public int Collisions { get; private set; }

    internal void SetAdventure(Transform start, Collider goal, Collider[] obstacles,
        Collider[] routeCheckpoints, Bounds bounds)
    {
        adventureSpawn = start;
        adventureGoal = goal;
        adventureObstacles = obstacles;
        checkpoints = routeCheckpoints;
        adventureBounds = bounds;
    }

    private Rigidbody body;
    private float previousDistance;
    private int trainingSuccesses;
    private bool startedFromFullCourse;
    private bool testingDemo;
    private bool awaitingOutcome;
    private int demoAttempts;
    private int demoSuccesses;

    public override void Initialize()
    {
        body = GetComponent<Rigidbody>();
        testingDemo = GetComponent<BehaviorParameters>().BehaviorType == BehaviorType.InferenceOnly;
    }

    public void RestartPresentationEpisode()
    {
        presentingEpisode = false;
        awaitingOutcome = false;
        EndEpisode();
    }

    public override void OnEpisodeBegin()
    {
        if (presentingEpisode)
            EpisodeFinished?.Invoke("Time ran out");
        presentingEpisode = EpisodeFinished != null;
        if (testingDemo && awaitingOutcome)
            RecordDemoOutcome(false);
        awaitingOutcome = testingDemo;

        body.linearVelocity = Vector3.zero;
        body.angularVelocity = Vector3.zero;
        checkpointIndex = 0;
        EpisodeReward = 0;
        Decisions = 0;
        Collisions = 0;
        Transform startPoint = adventureSpawn != null ? adventureSpawn : spawn;
        Vector3 start = startPoint.position;
        if (Academy.Instance.IsCommunicatorOn && Academy.Instance.EnvironmentParameters.GetWithDefault("full_course_only", 0f) < 0.5f)
        {
            float nearShore = waterGoal.bounds.min.z - 1f;
            if (trainingSuccesses < 4 && Random.value < 0.75f)
                start.z = nearShore;
            else if (trainingSuccesses < 8 && Random.value < 0.5f)
                start.z = Mathf.Lerp(nearShore, spawn.position.z, 0.35f);
        }

        startedFromFullCourse = Mathf.Approximately(start.z, spawn.position.z);
        body.position = start;
        body.rotation = startPoint.rotation;
        previousDistance = DistanceToShore(start);
    }

    public override void CollectObservations(VectorSensor sensor)
    {
        ObservePosition(sensor, waterGoal.bounds.center);
        ObservePosition(sensor, rockLeft.bounds.center);
        ObservePosition(sensor, rockRight.bounds.center);
    }

    private void ObservePosition(VectorSensor sensor, Vector3 target)
    {
        Vector3 offset = Quaternion.Inverse(body.rotation) * (target - body.position);
        sensor.AddObservation(offset.x / 16f);
        sensor.AddObservation(offset.z / 16f);
    }

    public override void OnActionReceived(ActionBuffers actions)
    {
        Decisions++;
        bool outside = adventureSpawn != null
            ? !adventureBounds.Contains(body.position)
            : Mathf.Abs(body.position.x - spawn.position.x) > 5.85f;
        if (body.position.y < -0.5f || outside)
        {
            FinishEpisode(-1f, "Left the beach");
            return;
        }

        float distance = DistanceToShore(body.position);
        Reward(0.18f * (previousDistance - distance) - 0.002f);
        previousDistance = distance;

        int action = actions.DiscreteActions[0];
        float turn = action == 2 ? -1f : action == 3 ? 1f : 0f;
        Quaternion heading = body.rotation *
            Quaternion.Euler(0f, turn * 140f * Time.fixedDeltaTime, 0f);

        body.MoveRotation(heading);

        Vector3 movement = action == 1
            ? heading * Vector3.forward * 3f
            : Vector3.zero;

        movement.y = body.linearVelocity.y;
        body.linearVelocity = movement;
    }

    private float DistanceToShore(Vector3 position)
    {
        Collider target = adventureGoal == null ? waterGoal
            : checkpointIndex < checkpoints.Length ? checkpoints[checkpointIndex] : adventureGoal;
        Vector3 shore = target.bounds.center;
        shore.y = position.y;
        if (adventureGoal == null)
            shore.z = waterGoal.bounds.min.z;
        return Vector3.Distance(position, shore);
    }

    public override void Heuristic(in ActionBuffers actionsOut)
    {
        var discrete = actionsOut.DiscreteActions;
        var keyboard = Keyboard.current;

        discrete[0] = 0;
        if (keyboard == null)
            return;

        if (keyboard.aKey.isPressed)
            discrete[0] = 2;
        else if (keyboard.dKey.isPressed)
            discrete[0] = 3;
        else if (keyboard.wKey.isPressed)
            discrete[0] = 1;
    }

    private void OnTriggerEnter(Collider other)
    {
        if (adventureGoal != null)
        {
            if (checkpointIndex < checkpoints.Length && other == checkpoints[checkpointIndex])
            {
                checkpointIndex++;
                Reward(0.25f);
                previousDistance = DistanceToShore(body.position);
            }
            else if (other == adventureGoal && checkpointIndex == checkpoints.Length)
            {
                FinishEpisode(1f, "Reached the sea!");
            }
            return;
        }

        if (other != waterGoal)
            return;

        if (Academy.Instance.IsCommunicatorOn)
        {
            trainingSuccesses++;
            if (startedFromFullCourse)
                Academy.Instance.StatsRecorder.Add("Turtle/Full Course Successes", 1f, StatAggregationMethod.Sum);
            Academy.Instance.StatsRecorder.Add("Turtle/Water Reached", 1f, StatAggregationMethod.Sum);
        }
        FinishEpisode(1f, "Reached the sea!");
    }

    private void OnCollisionEnter(Collision collision)
    {
        bool hit = adventureObstacles == null
            ? collision.collider == rockLeft || collision.collider == rockRight
            : System.Array.IndexOf(adventureObstacles, collision.collider) >= 0;
        if (!hit)
            return;
        Collisions++;
        FinishEpisode(-1f, adventureObstacles == null ? "Hit a rock" : "Hit an obstacle");
    }

    private void FinishEpisode(float reward, string outcome)
    {
        Reward(reward);
        if (testingDemo && awaitingOutcome)
            RecordDemoOutcome(reward > 0f);
        if (presentingEpisode)
            EpisodeFinished?.Invoke(outcome);
        presentingEpisode = false;
        EndEpisode();
    }

    private void Reward(float value)
    {
        EpisodeReward += value;
        AddReward(value);
    }

    private void RecordDemoOutcome(bool success)
    {
        awaitingOutcome = false;
        demoAttempts++;
        if (success)
            demoSuccesses++;

        if (demoAttempts == 30)
            Debug.Log($"Turtle demo: {demoSuccesses}/30 full-course successes.", this);
    }
}




