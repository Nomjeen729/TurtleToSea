using System.Collections.Generic;
using UnityEngine;

internal sealed class TurtleAdventureCourse
{
    internal static readonly Vector3 Center = new Vector3(48, 0, 0);
    private static readonly Color Sand = new Color(0.94f, 0.76f, 0.49f);
    private static readonly Color Stone = new Color(0.37f, 0.43f, 0.43f);
    private static readonly Color Teal = new Color(0.11f, 0.68f, 0.65f);
    private static readonly Color Deep = new Color(0.06f, 0.33f, 0.44f);
    private static readonly Color Wood = new Color(0.49f, 0.28f, 0.15f);
    private static readonly Color Leaf = new Color(0.23f, 0.49f, 0.27f);
    private static readonly Color Foam = new Color(0.89f, 0.97f, 0.85f);

    private readonly Dictionary<Color, Material> materials = new Dictionary<Color, Material>();
    private readonly List<Collider> obstacles = new List<Collider>();
    private readonly Renderer[] markers = new Renderer[3];
    private readonly Transform root;
    private readonly Transform start;
    private readonly Collider goal;
    private readonly Collider[] checkpoints = new Collider[3];

    internal TurtleAdventureCourse()
    {
        root = new GameObject("Coral Cove").transform;
        root.position = Center;
        Shape(root, "Open ocean", PrimitiveType.Cube, new Vector3(0, -0.75f, 0), new Vector3(42, 0.2f, 38), Deep);
        Shape(root, "Turquoise shallows", PrimitiveType.Cylinder, new Vector3(0, -0.59f, 0),
            new Vector3(34, 0.04f, 31), Teal);
        Shape(root, "Island shelf", PrimitiveType.Cube, new Vector3(0, -0.47f, 0),
            new Vector3(22.8f, 0.5f, 20.8f), new Color(0.70f, 0.52f, 0.32f));
        Shape(root, "Beach floor", PrimitiveType.Cube, new Vector3(0, -0.18f, 0), new Vector3(22, 0.36f, 20), Sand, true);

        start = new GameObject("Southwest hatchery").transform;
        start.SetParent(root, false);
        start.localPosition = new Vector3(-8.8f, 0.35f, -8f);
        start.localRotation = Quaternion.Euler(0, 65, 0);
        Shape(root, "Hatchery sand", PrimitiveType.Cylinder, new Vector3(-8.8f, 0.008f, -8),
            new Vector3(2f, 0.009f, 1.5f), new Color(0.79f, 0.59f, 0.36f));

        // Alternate openings across three rows of rocks, from the hatchery to the cove.
        AddRow(-4.3f, -10.6f, 4.1f);
        AddRow(0f, -4.1f, 10.6f);
        AddRow(4.35f, -10.6f, 4.3f);
        AddCheckpoint(0, new Vector3(7.1f, 0, -4.3f));
        AddCheckpoint(1, new Vector3(-7.1f, 0, 0));
        AddCheckpoint(2, new Vector3(7.1f, 0, 4.35f));

        AddRail(-10.8f, -10f, 10f, false);
        AddRail(10.8f, -10f, 10f, false);
        AddRail(-9.8f, -11f, 11f, true);
        AddRail(9.8f, -11f, 5.2f, true);
        AddRail(9.8f, 8.8f, 11f, true);

        goal = Shape(root, "Sea exit", PrimitiveType.Cube, new Vector3(7, 0.43f, 10.25f),
            new Vector3(3.55f, 1.1f, 1.1f), Teal, true);
        goal.isTrigger = true;
        goal.GetComponent<Renderer>().enabled = false;
        Shape(root, "Water at the exit", PrimitiveType.Cube, new Vector3(7, -0.06f, 10.28f),
            new Vector3(3.55f, 0.1f, 2.8f), Teal);
        foreach (float x in new[] { 5.15f, 8.85f })
        {
            Shape(root, "Cove beacon", PrimitiveType.Cylinder, new Vector3(x, 0.55f, 9.46f),
                new Vector3(0.23f, 0.55f, 0.23f), Wood);
            Shape(root, "Beacon light", PrimitiveType.Sphere, new Vector3(x, 1.22f, 9.46f),
                new Vector3(0.35f, 0.35f, 0.35f), Foam);
        }

        AddScenery();
        root.gameObject.SetActive(false);
    }

    internal void SetActive(bool active) => root.gameObject.SetActive(active);

    internal void Assign(TurtleAgent agent)
    {
        agent.SetAdventure(start, goal, obstacles.ToArray(), checkpoints,
            new Bounds(Center, new Vector3(22.7f, 8f, 23f)));
    }

    internal void DisplayCheckpoints(int passed)
    {
        for (int i = 0; i < markers.Length; i++)
            markers[i].sharedMaterial = MaterialFor(i < passed ? Leaf : i == passed ? Foam : Teal);
    }

    private void AddRow(float z, float from, float to)
    {
        float width = to - from;
        var hit = Shape(root, "Rock reef collision", PrimitiveType.Cube,
            new Vector3((from + to) * 0.5f, 0.42f, z), new Vector3(width, 0.84f, 1.28f), Stone, true);
        obstacles.Add(hit);
        hit.GetComponent<Renderer>().enabled = false;
        int rocks = Mathf.CeilToInt(width / 1.25f);
        for (int i = 0; i < rocks; i++)
        {
            float x = Mathf.Lerp(from, to, (i + 0.5f) / rocks);
            Color tint = Color.Lerp(Stone, Teal, (i % 3) * 0.09f);
            var rock = Shape(root, "Weathered basalt", PrimitiveType.Sphere,
                new Vector3(x, 0.34f, z + 0.11f * Mathf.Sin(i * 2.2f)),
                new Vector3(1.47f, 0.82f + (i % 3) * 0.16f, 1.47f), tint);
            rock.transform.localRotation = Quaternion.Euler(0, i * 31, 12);
        }
    }

    private void AddRail(float axis, float from, float to, bool across)
    {
        float middle = (from + to) * 0.5f;
        Vector3 position = across ? new Vector3(middle, 0.28f, axis) : new Vector3(axis, 0.28f, middle);
        Vector3 scale = across ? new Vector3(to - from, 0.56f, 0.23f) : new Vector3(0.23f, 0.56f, to - from);
        obstacles.Add(Shape(root, "Driftwood rail", PrimitiveType.Cube, position, scale, Wood, true));
        for (float p = from + 0.22f; p < to; p += 1.55f)
        {
            Vector3 post = across ? new Vector3(p, 0.34f, axis) : new Vector3(axis, 0.34f, p);
            Shape(root, "Rail post", PrimitiveType.Cylinder, post, new Vector3(0.31f, 0.34f, 0.31f), Wood);
        }
    }

    private void AddCheckpoint(int index, Vector3 position)
    {
        var pad = Shape(root, $"Route marker {index + 1}", PrimitiveType.Cylinder, position + Vector3.up * 0.02f,
            new Vector3(2.65f, 0.017f, 2.65f), Teal);
        markers[index] = pad.GetComponent<Renderer>();
        var trigger = Shape(root, $"Checkpoint {index + 1}", PrimitiveType.Cube, position + Vector3.up * 0.4f,
            new Vector3(2.5f, 0.8f, 1.8f), Teal, true);
        trigger.isTrigger = true;
        trigger.GetComponent<Renderer>().enabled = false;
        checkpoints[index] = trigger;
    }

    private void AddScenery()
    {
        Color coral = new Color(0.88f, 0.39f, 0.30f);
        for (int i = 0; i < 10; i++)
        {
            float side = i % 2 == 0 ? -1 : 1;
            float z = -8.3f + i * 1.8f;
            var palm = Shape(root, "Palm trunk", PrimitiveType.Cylinder,
                new Vector3(side * 11.6f, 0.65f, z), new Vector3(0.27f, 1.03f, 0.27f), Wood);
            palm.transform.localRotation = Quaternion.Euler(0, 0, side * 13f);
            for (int frond = 0; frond < 5; frond++)
            {
                float angle = frond * Mathf.PI * 0.4f;
                var leaf = Shape(root, "Palm frond", PrimitiveType.Sphere,
                    new Vector3(side * 11.6f + Mathf.Cos(angle) * 0.53f, 1.66f, z + Mathf.Sin(angle) * 0.53f),
                    new Vector3(1.33f, 0.19f, 0.47f), Color.Lerp(Leaf, Teal, frond * 0.07f));
                leaf.transform.localRotation = Quaternion.Euler(0, -angle * Mathf.Rad2Deg, -9);
            }
            Vector3 reef = new Vector3(side * (13.5f + i % 3), -0.39f, z + 0.7f);
            Shape(root, "Coral mound", PrimitiveType.Sphere, reef, new Vector3(0.98f, 0.4f, 0.77f), coral);
            Shape(root, "Reef fish", PrimitiveType.Sphere, reef + new Vector3(0.55f, 0.16f, 0.35f),
                new Vector3(0.58f, 0.15f, 0.22f), new Color(0.93f, 0.65f, 0.24f));
            Shape(root, "Foam on the shelf", PrimitiveType.Sphere, new Vector3(side * 11.23f, -0.32f, z),
                new Vector3(0.25f, 0.07f, 1.45f), Foam);
        }

        for (int i = 0; i < 22; i++)
        {
            float x = -10.2f + i * 0.93f;
            float z = i % 2 == 0 ? -8.95f : 8.95f;
            Shape(root, "Shell", PrimitiveType.Sphere, new Vector3(x, 0.045f, z),
                new Vector3(0.21f, 0.095f, 0.17f), i % 3 == 0 ? coral : Foam);
        }
    }

    private Collider Shape(Transform parent, string name, PrimitiveType type,
        Vector3 position, Vector3 scale, Color color, bool solid = false)
    {
        var part = GameObject.CreatePrimitive(type);
        part.name = name;
        part.transform.SetParent(parent, false);
        part.transform.localPosition = position;
        part.transform.localScale = scale;
        part.GetComponent<Renderer>().sharedMaterial = MaterialFor(color);
        var collider = part.GetComponent<Collider>();
        collider.enabled = solid;
        return collider;
    }

    private Material MaterialFor(Color color)
    {
        if (!materials.TryGetValue(color, out var material))
        {
            material = new Material(Shader.Find("Universal Render Pipeline/Lit"));
            material.color = color;
            material.SetFloat("_Smoothness", 0.22f);
            materials.Add(color, material);
        }
        return material;
    }
}
