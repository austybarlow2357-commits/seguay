using UnityEngine;

namespace Seguay
{
    /// <summary>Builds a low-poly Lamborghini from primitives: wedge body, cabin, wheels, spoiler.</summary>
    public static class LamborghiniFactory
    {
        public static Transform Build(string name, int colorIndex)
        {
            var root = new GameObject(name);
            root.AddComponent<Rigidbody>();
            var col = root.AddComponent<BoxCollider>();
            col.center = new Vector3(0, 0.7f, 0);
            col.size = new Vector3(2f, 1.2f, 4.4f);
            root.AddComponent<LamborghiniAI>();

            var visual = new GameObject("Visual");
            visual.transform.SetParent(root.transform, false);

            Color body = ColorFrom(colorIndex);
            Material bodyMat = Mats.Get("lambo_body_" + colorIndex, body, 0.85f, 0.35f);
            Material glassMat = Mats.Get("lambo_glass", new Color(0.08f, 0.09f, 0.12f), 1f, 0.2f);
            Material tireMat = Mats.Get("tire", new Color(0.07f, 0.07f, 0.07f), 0.5f);
            Material trimMat = Mats.Get("lambo_trim", new Color(0.1f, 0.1f, 0.11f), 0.6f);

            // Wedge body — two stacked, angled slabs for that scissor-door silhouette.
            var lower = Part(visual, "Body", PrimitiveType.Cube, new Vector3(0, 0.55f, 0),
                new Vector3(2f, 0.45f, 4.4f), bodyMat);
            var hood = Part(visual, "Hood", PrimitiveType.Cube, new Vector3(0, 0.72f, 1.5f),
                new Vector3(1.9f, 0.22f, 1.4f), bodyMat);
            hood.transform.localRotation = Quaternion.Euler(-6f, 0, 0);

            // Cabin.
            Part(visual, "Cabin", PrimitiveType.Cube, new Vector3(0, 1.0f, -0.35f),
                new Vector3(1.6f, 0.5f, 1.8f), glassMat);

            // Spoiler.
            Part(visual, "SpoilerWing", PrimitiveType.Cube, new Vector3(0, 1.15f, -2.05f),
                new Vector3(2f, 0.08f, 0.45f), trimMat);
            foreach (float x in new[] { -0.8f, 0.8f })
                Part(visual, "SpoilerStand", PrimitiveType.Cube, new Vector3(x, 0.95f, -2.05f),
                    new Vector3(0.1f, 0.35f, 0.1f), trimMat);

            // Headlights.
            foreach (float x in new[] { -0.65f, 0.65f })
                Part(visual, "Headlight", PrimitiveType.Cube, new Vector3(x, 0.62f, 2.2f),
                    new Vector3(0.4f, 0.12f, 0.06f), Mats.Emissive("headlight", new Color(1f, 1f, 0.9f), 2f));

            // Wheels (tagged so the AI can spin them).
            foreach (float x in new[] { -1.05f, 1.05f })
                foreach (float z in new[] { 1.45f, -1.45f })
                {
                    var wheel = Part(visual, "Wheel", PrimitiveType.Cylinder, new Vector3(x, 0.42f, z),
                        new Vector3(0.84f, 0.21f, 0.84f), tireMat);
                    wheel.transform.localRotation = Quaternion.Euler(0, 0, 90f);
                }

            return root.transform;
        }

        static Color ColorFrom(int i) => new LamborghiniAI().ColorFor(i);

        static Transform Part(GameObject parent, string name, PrimitiveType type,
            Vector3 localPos, Vector3 scale, Material mat)
        {
            var go = GameObject.CreatePrimitive(type);
            go.name = name;
            go.transform.SetParent(parent.transform, false);
            go.transform.localPosition = localPos;
            go.transform.localScale = scale;
            go.GetComponent<MeshRenderer>().sharedMaterial = mat;
            Object.Destroy(go.GetComponent<Collider>());
            return go.transform;
        }
    }
}