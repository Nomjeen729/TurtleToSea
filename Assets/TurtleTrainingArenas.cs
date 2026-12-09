using Unity.MLAgents;
using UnityEngine;
using UnityEngine.SceneManagement;

internal static class TurtleTrainingArenas
{
    private const int ArenaCount = 24;
    private const float ArenaSpacing = 24f;

    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
    private static void CreateParallelArenas()
    {
        if (SceneManager.GetActiveScene().name != "TurtleBeach" ||
            !Academy.Instance.IsCommunicatorOn)
            return;

        string[] names = { "Beach", "WaterGoal", "RockLeft", "RockRight",
                           "TurtleSpawn", "TurtleAgent" };
        var parts = new GameObject[names.Length];
        for (int index = 0; index < names.Length; index++)
        {
            parts[index] = GameObject.Find(names[index]);
            if (parts[index] == null)
            {
                Debug.LogError($"Parallel turtle training needs an active {names[index]} object.");
                return;
            }
        }

        // Cloning a common parent remaps the agent's serialized collider and spawn references.
        Transform arena = new GameObject("Training Arena").transform;
        foreach (GameObject part in parts)
            part.transform.SetParent(arena, true);

        for (int index = 1; index < ArenaCount; index++)
        {
            Vector3 offset = new Vector3(index % 6, 0, index / 6) * ArenaSpacing;
            Object.Instantiate(arena.gameObject, offset, Quaternion.identity);
        }
    }
}
