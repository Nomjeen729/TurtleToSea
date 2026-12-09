using Unity.MLAgents;
using Unity.MLAgents.Policies;
using UnityEngine;
using UnityEngine.SceneManagement;

internal sealed class TurtleBeachView : MonoBehaviour
{
    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
    private static void Decorate()
    {
        if (SceneManager.GetActiveScene().name != "TurtleBeach" || Academy.Instance.IsCommunicatorOn)
            return;

        var turtle = GameObject.Find("TurtleAgent");
        if (turtle == null)
            return;

        Paint(GameObject.Find("Beach"), new Color(0.88f, 0.72f, 0.48f));
        GameObject water = GameObject.Find("WaterGoal");
        Paint(water, new Color(0.02f, 0.44f, 0.57f));
        AddShoreline(water.transform);
        AddWildlife(water.transform);
        AddRock(GameObject.Find("RockLeft").transform, new Color(0.32f, 0.35f, 0.36f));
        AddRock(GameObject.Find("RockRight").transform, new Color(0.37f, 0.39f, 0.40f));
        Camera.main.backgroundColor = new Color(0.14f, 0.24f, 0.29f);
        Camera.main.clearFlags = CameraClearFlags.SolidColor;

        turtle.GetComponent<Renderer>().enabled = false;
        Color skin = new Color(0.42f, 0.59f, 0.27f);
        Color shell = new Color(0.24f, 0.35f, 0.17f);
        Transform root = turtle.transform;
        Part(root, "Shell", new Vector3(0, 0.13f, 0), new Vector3(1.05f, 0.85f, 1.33f), shell);
        Part(root, "Shell center", new Vector3(0, 0.53f, 0), new Vector3(0.34f, 0.09f, 0.42f),
             new Color(0.50f, 0.52f, 0.24f));
        Part(root, "Head", new Vector3(0, 0.02f, 0.75f), new Vector3(0.38f, 0.5f, 0.49f), skin);
        foreach (int side in new[] { -1, 1 })
        {
            Part(root, "Front flipper", new Vector3(side * 0.54f, -0.22f, 0.37f),
                 new Vector3(0.54f, 0.18f, 0.24f), skin).localRotation = Quaternion.Euler(0, side * -30, 0);
            Part(root, "Rear flipper", new Vector3(side * 0.41f, -0.22f, -0.49f),
                 new Vector3(0.37f, 0.16f, 0.26f), skin).localRotation = Quaternion.Euler(0, side * 25, 0);
            Part(root, "Eye", new Vector3(side * 0.14f, 0.13f, 0.88f),
                 new Vector3(0.075f, 0.1f, 0.08f), new Color(0.04f, 0.05f, 0.04f));
        }
        new GameObject("Beach interface").AddComponent<TurtleBeachView>().Initialize(turtle);
    }

    private static void AddShoreline(Transform water)
    {
        Part(water, "Shallows", new Vector3(0, 0.51f, -0.29f),
             new Vector3(1f, 0.025f, 0.42f), new Color(0.12f, 0.69f, 0.70f), PrimitiveType.Cube);
        for (int index = 0; index < 8; index++)
        {
            float x = -0.43f + index * 0.12f;
            float z = -0.47f + (index % 2) * 0.017f;
            Part(water, "Sea foam", new Vector3(x, 0.54f, z),
                 new Vector3(0.13f, 0.03f, 0.026f), new Color(0.83f, 0.96f, 0.88f));
        }
    }

    private static void AddWildlife(Transform water)
    {
        var accents = new GameObject("Beach plants and wildlife").transform;
        Color grass = new Color(0.34f, 0.47f, 0.22f);
        foreach (float side in new[] { -1f, 1f })
        {
            for (int cluster = 0; cluster < 5; cluster++)
            {
                float z = -6.8f + cluster * 2.45f;
                for (int blade = -1; blade <= 1; blade++)
                {
                    Transform leaf = Part(accents, "Dune grass",
                        new Vector3(side * 5.47f + blade * 0.09f, 0.21f, z + blade * 0.07f),
                        new Vector3(0.09f, 0.48f + 0.07f * blade, 0.12f), grass);
                    leaf.rotation = Quaternion.Euler(blade * 13f, cluster * 32f, blade * 21f);
                }
            }
        }

        Color coral = new Color(0.83f, 0.32f, 0.19f);
        Color gold = new Color(0.97f, 0.68f, 0.22f);
        float shoreZ = water.position.z;
        for (int index = 0; index < 4; index++)
        {
            var fish = new GameObject("Reef fish").transform;
            fish.SetParent(accents, false);
            fish.position = new Vector3(-4.3f + index * 2.75f, 0.13f, shoreZ + (index % 2) * 0.64f);
            fish.rotation = Quaternion.Euler(0, index % 2 == 0 ? 18f : 167f, 0);
            Color tint = index % 2 == 0 ? coral : gold;
            Part(fish, "Body", Vector3.zero, new Vector3(0.46f, 0.12f, 0.20f), tint);
            Part(fish, "Tail", new Vector3(-0.25f, 0, 0), new Vector3(0.19f, 0.07f, 0.20f), tint)
                .localRotation = Quaternion.Euler(0, 43f, 0);
            Part(fish, "Eye", new Vector3(0.13f, 0.05f, 0),
                 new Vector3(0.04f, 0.025f, 0.04f), new Color(0.08f, 0.14f, 0.17f));
        }
    }

    private static void AddRock(Transform rock, Color color)
    {
        rock.GetComponent<Renderer>().enabled = false;
        Part(rock, "Boulder", new Vector3(-0.15f, -0.05f, 0),
             new Vector3(0.79f, 1.03f, 0.99f), color).localRotation = Quaternion.Euler(0, -11, 0);
        Part(rock, "Boulder shoulder", new Vector3(0.24f, -0.13f, 0.04f),
             new Vector3(0.52f, 0.79f, 0.82f), color * 0.86f).localRotation = Quaternion.Euler(0, 18, 0);
    }

    private static Transform Part(Transform parent, string name, Vector3 position, Vector3 scale, Color color, PrimitiveType shape = PrimitiveType.Sphere)
    {
        var part = GameObject.CreatePrimitive(shape);
        part.name = name;
        part.GetComponent<Collider>().enabled = false;
        part.transform.SetParent(parent, false);
        part.transform.localPosition = position;
        part.transform.localScale = scale;
        Paint(part, color);
        return part.transform;
    }

    private static void Paint(GameObject target, Color color)
    {
        if (target != null && target.TryGetComponent<Renderer>(out var renderer))
            renderer.material.color = color;
    }

    private enum ScreenMode { Menu, Playing, Paused, Result }

    private static readonly Color Ink = new Color(0.90f, 0.98f, 0.97f);
    private static readonly Color Paper = new Color(0.035f, 0.15f, 0.19f, 0.97f);
    private static readonly Color Sea = new Color(0.19f, 0.73f, 0.66f);
    private TurtleAgent agent;
    private BehaviorParameters behavior;
    private ScreenMode mode;
    private bool watching;
    private int attempts;
    private int successes;
    private string outcome;
    private float elapsed;

    private TurtleAdventureCourse adventure;
    private bool challenge;
    private int beachMaxSteps;
    private int lastMarkers, lastCollisions, lastDecisions;
    private float lastReward;

    private void Initialize(GameObject turtle)
    {
        agent = turtle.GetComponent<TurtleAgent>();
        behavior = turtle.GetComponent<BehaviorParameters>();
        beachMaxSteps = agent.MaxStep;
        agent.EpisodeFinished += Finish;
        FrameCourse();
        ShowMenu();
    }

    private void FrameCourse()
    {
        var camera = Camera.main;
        Vector3 center = challenge ? TurtleAdventureCourse.Center : Vector3.zero;
        camera.transform.position = center + (challenge ? new Vector3(12, 31, -21) : new Vector3(7, 18, -12));
        camera.transform.LookAt(center + new Vector3(0, 0, 0.4f));
        camera.orthographic = true;
        camera.orthographicSize = challenge ? 14.5f : 10.1f;
        camera.backgroundColor = challenge ? new Color(0.06f, 0.32f, 0.39f) : new Color(0.14f, 0.24f, 0.29f);
    }

    private void OnDestroy()
    {
        if (agent != null)
            agent.EpisodeFinished -= Finish;
        Time.timeScale = 1f;
    }

    private void Update()
    {
        if (mode != ScreenMode.Playing)
            return;
        elapsed += Time.deltaTime;
        if (challenge)
            adventure.DisplayCheckpoints(agent.CheckpointsPassed);
    }

    private void ShowMenu()
    {
        mode = ScreenMode.Menu;
        Time.timeScale = 0f;
    }

    private void ResetSession()
    {
        attempts = 0;
        successes = 0;
    }

    private void StartEpisode(bool ai, bool advanced = false)
    {
        if (ai && (advanced || behavior.Model == null))
            return;

        if (ai != watching || advanced != challenge)
            ResetSession();
        watching = ai;
        challenge = advanced;
        if (challenge)
        {
            adventure ??= new TurtleAdventureCourse();
            adventure.SetActive(true);
            adventure.Assign(agent);
            adventure.DisplayCheckpoints(0);
        }
        else
        {
            adventure?.SetActive(false);
            agent.SetAdventure(null, null, null, null, default);
        }

        agent.MaxStep = challenge ? 6000 : beachMaxSteps;
        behavior.BehaviorType = ai ? BehaviorType.InferenceOnly : BehaviorType.HeuristicOnly;
        elapsed = 0f;
        mode = ScreenMode.Playing;
        FrameCourse();
        Physics.SyncTransforms();
        agent.RestartPresentationEpisode();
        Time.timeScale = 1f;
    }

    private void Finish(string result)
    {
        if (mode != ScreenMode.Playing)
            return;

        outcome = result;
        lastMarkers = agent.CheckpointsPassed;
        lastCollisions = agent.Collisions;
        lastDecisions = agent.Decisions;
        lastReward = agent.EpisodeReward;
        attempts++;
        if (result == "Reached the sea!")
            successes++;
        mode = ScreenMode.Result;
        Time.timeScale = 0f;
    }

    private void OnGUI()
    {
        var oldMatrix = GUI.matrix;
        float scale = Mathf.Min(Screen.width / 1024f, Screen.height / 576f);
        GUI.matrix = Matrix4x4.TRS(Vector3.zero, Quaternion.identity, new Vector3(scale, scale, 1));
        float width = Screen.width / scale;
        float height = Screen.height / scale;

        if (mode == ScreenMode.Menu)
        {
            Panel(new Rect(28, 28, 306, 292), Paper);
            Label(new Rect(48, 42, 266, 42), "Turtle to Sea", 29, FontStyle.Bold);
            Label(new Rect(48, 94, 266, 26), "Level 1  /  Turtle Beach", 17, FontStyle.Bold);
            if (Button(new Rect(48, 125, 125, 37), "Play Yourself", Sea))
                StartEpisode(false);
            bool enabled = GUI.enabled;
            GUI.enabled = enabled && behavior.Model != null;
            if (Button(new Rect(183, 125, 131, 37), "Watch PPO Agent", Sea))
                StartEpisode(true);
            GUI.enabled = enabled;
            Label(new Rect(48, 185, 266, 26), "Level 2  /  Coral Passage", 17, FontStyle.Bold);
            if (Button(new Rect(48, 216, 266, 37), "Play Coral Passage", Sea))
                StartEpisode(false, true);
            Label(new Rect(48, 268, 266, 25), "W  Move forward     A / D  Turn", 14);
        }
        else
        {
            bool finished = mode == ScreenMode.Result;
            int markers = finished ? lastMarkers : agent.CheckpointsPassed;
            int score = markers * 20;
            if (finished && outcome == "Reached the sea!")
                score += challenge ? 40 : 100;
            string rate = attempts == 0 ? "—" : (successes / (float)attempts).ToString("P0");

            Panel(new Rect(24, 24, 220, 162), Paper);
            Label(new Rect(39, 33, 190, 25), challenge ? "02 / Coral Passage" : "01 / Turtle Beach", 17, FontStyle.Bold);
            Label(new Rect(39, 61, 190, 30), $"Score  {score} / 100", 23, FontStyle.Bold);
            Label(new Rect(39, 99, 190, 21), watching ? "Watch PPO Agent" : "Manual play", 14);
            Label(new Rect(39, 124, 190, 21), challenge ? $"Tide markers  {markers} / 3" : "Goal  Reach the sea", 14);

            if (challenge)
            {
                for (int gate = 0; gate < 3; gate++)
                    Panel(new Rect(42 + gate * 61, 154, 54, 6), gate < markers ? Sea : new Color(0.23f, 0.36f, 0.40f));
            }
            float x = width - 244;
            Panel(new Rect(x, 24, 220, 222), Paper);
            Label(new Rect(x + 15, 33, 190, 23), "Current attempt", 17, FontStyle.Bold);
            Label(new Rect(x + 15, 61, 190, 20), $"Time  {elapsed:0.0}s", 14);
            Label(new Rect(x + 15, 83, 190, 20), $"Collisions  {(finished ? lastCollisions : agent.Collisions)}", 14);
            Label(new Rect(x + 15, 105, 190, 20), $"Decisions  {(finished ? lastDecisions : agent.Decisions)}", 14);
            Label(new Rect(x + 15, 127, 190, 20), $"RL reward  {(finished ? lastReward : agent.EpisodeReward):0.00}", 14);
            Label(new Rect(x + 15, 158, 190, 23), "Session results", 17, FontStyle.Bold);
            Label(new Rect(x + 15, 185, 195, 21), $"Success  {successes}     Failed  {attempts - successes}", 14);
            Label(new Rect(x + 15, 209, 195, 21), $"Completed  {attempts}     Rate  {rate}", 14);

            Panel(new Rect(x, height - 122, 220, 98), Paper);
            Label(new Rect(x + 15, height - 112, 195, 24), "Independent evaluation", 16, FontStyle.Bold);
            Label(new Rect(x + 15, height - 85, 195, 21), challenge ? "Coral Passage · pending" : "Turtle Beach PPO · 80%", 15);
            Label(new Rect(x + 15, height - 62, 195, 21), challenge ? "Manual mode available" : "48 / 60 · 149,990 training steps", 13);

            Panel(new Rect(24, height - 61, 437, 39), Paper);
            if (Button(new Rect(30, height - 56, 90, 29), mode == ScreenMode.Paused ? "Resume" : "Pause", Sea)
                && mode != ScreenMode.Result)
            {
                bool pause = mode == ScreenMode.Playing;
                mode = pause ? ScreenMode.Paused : ScreenMode.Playing;
                Time.timeScale = pause ? 0f : 1f;
            }
            if (Button(new Rect(126, height - 56, 90, 29), "Restart", Sea))
                StartEpisode(watching, challenge);
            if (Button(new Rect(222, height - 56, 112, 29), "Reset Session", Sea))
                ResetSession();
            if (Button(new Rect(340, height - 56, 115, 29), "Main Menu", Sea))
                ShowMenu();

            if (finished && mode == ScreenMode.Result)
            {
                float cardX = (width - 330) * 0.5f;
                float cardY = (height - 150) * 0.5f;
                Panel(new Rect(cardX, cardY, 330, 150), Paper);
                Label(new Rect(cardX + 24, cardY + 15, 282, 38), outcome, 27, FontStyle.Bold);
                Label(new Rect(cardX + 24, cardY + 59, 282, 23), $"Score  {score}/100     Time  {elapsed:0.0}s", 14);
                if (Button(new Rect(cardX + 24, cardY + 96, 133, 34), "Try Again", Sea))
                    StartEpisode(watching, challenge);
                if (Button(new Rect(cardX + 169, cardY + 96, 137, 34), "Main Menu", Sea))
                    ShowMenu();
            }
        }

        GUI.matrix = oldMatrix;
    }
    private static void Panel(Rect rect, Color color)
    {
        var previous = GUI.color;
        GUI.color = color;
        GUI.DrawTexture(rect, Texture2D.whiteTexture);
        if (color == Paper)
        {
            GUI.color = Sea;
            GUI.DrawTexture(new Rect(rect.x, rect.y, rect.width, 3), Texture2D.whiteTexture);
        }
        GUI.color = previous;
    }

    private static bool Button(Rect rect, string text, Color color)
    {
        var previous = GUI.backgroundColor;
        GUI.backgroundColor = color;
        bool pressed = GUI.Button(rect, text);
        GUI.backgroundColor = previous;
        return pressed;
    }

    private static void Label(Rect rect, string text, int size, FontStyle weight = FontStyle.Normal)
    {
        var style = new GUIStyle(GUI.skin.label) { fontSize = size, fontStyle = weight };
        style.normal.textColor = Ink;
        GUI.Label(rect, text, style);
    }
}


