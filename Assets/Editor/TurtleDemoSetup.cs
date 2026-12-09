using Unity.MLAgents.Policies;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;

internal static class TurtleDemoSetup
{
    private const string ModelPath =
        "Assets/TurtleWideBest.onnx";

    [MenuItem("TurtleToSea/Set Up Training")]
    private static void ConfigureTraining()
    {
        if (EditorApplication.isPlayingOrWillChangePlaymode)
            return;

        var agent = GameObject.Find("TurtleAgent");
        var behavior = agent == null ? null : agent.GetComponent<BehaviorParameters>();
        if (behavior == null)
        {
            Debug.LogError("Open TurtleBeach before setting up training.");
            return;
        }

        var settings = new SerializedObject(behavior);
        settings.FindProperty("m_BehaviorType").intValue = (int)BehaviorType.Default;
        settings.FindProperty("m_Model").objectReferenceValue = null;
        settings.ApplyModifiedProperties();
        EditorSceneManager.SaveScene(agent.scene);
    }

    [MenuItem("TurtleToSea/Apply Wider Beach Layout")]
    private static void ConfigureBeach()
    {
        if (EditorApplication.isPlayingOrWillChangePlaymode)
            return;

        var left = GameObject.Find("RockLeft");
        var right = GameObject.Find("RockRight");
        if (left == null || right == null || left.scene.name != "TurtleBeach")
        {
            Debug.LogError("Open TurtleBeach before applying the beach layout.");
            return;
        }

        Undo.RecordObjects(new Object[] { left.transform, right.transform }, "Widen beach route");
        ResizeRock(left.transform, -2.05f, new Vector3(2.4f, 0.83f, 1.55f));
        ResizeRock(right.transform, 2.15f, new Vector3(2.4f, 0.83f, 1.45f));
        EditorSceneManager.SaveScene(left.scene);
    }

    private static void ResizeRock(Transform rock, float x, Vector3 scale)
    {
        Vector3 position = rock.position;
        position.x = x;
        position.y = scale.y * 0.5f;
        rock.position = position;
        rock.localScale = scale;
    }

    [MenuItem("TurtleToSea/Set Up Manual Play")]
    private static void ConfigureManual()
    {
        if (EditorApplication.isPlayingOrWillChangePlaymode)
            return;

        var agent = GameObject.Find("TurtleAgent");
        var behavior = agent == null ? null : agent.GetComponent<BehaviorParameters>();
        if (behavior == null)
        {
            Debug.LogError("Open TurtleBeach before setting up manual play.");
            return;
        }

        var settings = new SerializedObject(behavior);
        settings.FindProperty("m_BehaviorType").intValue = (int)BehaviorType.HeuristicOnly;
        settings.ApplyModifiedProperties();
        EditorSceneManager.SaveScene(agent.scene);
        Selection.activeGameObject = agent;
    }

    [MenuItem("TurtleToSea/Set Up Trained Demo")]
    private static void Configure()
    {
        if (EditorApplication.isPlayingOrWillChangePlaymode)
        {
            Debug.LogError("Stop Play mode before setting up the demo.");
            return;
        }

        var agent = GameObject.Find("TurtleAgent");
        var behavior = agent == null ? null : agent.GetComponent<BehaviorParameters>();
        var model = AssetDatabase.LoadMainAssetAtPath(ModelPath);
        if (behavior == null || model == null)
        {
            Debug.LogError("Open TurtleBeach and let Unity finish importing the curriculum ONNX model.");
            return;
        }

        var settings = new SerializedObject(behavior);
        var modelField = settings.FindProperty("m_Model");
        modelField.objectReferenceValue = model;
        if (modelField.objectReferenceValue != model)
        {
            Debug.LogError("The ONNX importer did not produce a compatible ML-Agents model.");
            return;
        }

        settings.FindProperty("m_BehaviorType").intValue = (int)BehaviorType.InferenceOnly;
        settings.FindProperty("m_DeterministicInference").boolValue = false;
        settings.ApplyModifiedProperties();
        EditorSceneManager.SaveScene(agent.scene);
        Selection.activeGameObject = agent;
    }
}








