using UnityEngine;

namespace Seguay
{
    /// <summary>Builds the mall cop + his Segway from primitives. Root has the Rigidbody/collider.</summary>
    public static class SegwayFactory
    {
        public static Transform Build(string name)
        {
            var root = new GameObject(name);
            root.AddComponent<Rigidbody>();
            var col = root.AddComponent<CapsuleCollider>();
            col.height = 2.4f;
            col.radius = 0.55f;
            col.center = new Vector3(0, 1.2f, 0);
            root.AddComponent<SegwayPlayer>();

            var visual = new GameObject("Visual");
            visual.transform.SetParent(root.transform, false);

            // Deck (the thing you stand on).
            Part(visual, "Deck", PrimitiveType.Cube, new Vector3(0, 0.25f, 0), new Vector3(0.6f, 0.12f, 1.4f),
                Mats.Get("deck", new Color(0.15f, 0.15f, 0.17f), 0.4f));

            // Two wheels flanking the deck.
            foreach (float z in new[] { 0.75f, -0.75f })
            {
                var wheel = Part(visual, "SegwayWheel", PrimitiveType.Cylinder, new Vector3(0, 0.35f, z),
                    new Vector3(0.7f, 0.35f, 0.7f), Mats.Get("segwheel", new Color(0.08f, 0.08f, 0.08f), 0.6f));
                wheel.transform.localRotation = Quaternion.Euler(0, 0, 90f);
            }

            // Handlebar column + bar.
            Part(visual, "Column", PrimitiveType.Cylinder, new Vector3(0, 1.1f, 0.55f),
                new Vector3(0.1f, 0.85f, 0.1f), Mats.Get("steel", new Color(0.6f, 0.6f, 0.65f), 0.8f, 0.7f));
            var bar = Part(visual, "Handlebar", PrimitiveType.Cylinder, new Vector3(0, 1.95f, 0.55f),
                new Vector3(0.06f, 0.45f, 0.06f), Mats.Get("steel2", new Color(0.55f, 0.55f, 0.6f), 0.8f, 0.7f));
            bar.transform.localRotation = Quaternion.Euler(0, 0, 90f);

            // The cop: torso, head, cap.
            Part(visual, "Torso", PrimitiveType.Capsule, new Vector3(0, 1.55f, 0),
                new Vector3(0.65f, 0.55f, 0.4f), Mats.Get("uniform", new Color(0.16f, 0.22f, 0.42f), 0.2f));
            Part(visual, "Head", PrimitiveType.Sphere, new Vector3(0, 2.35f, 0),
                Vector3.one * 0.5f, Mats.Get("skin", new Color(0.87f, 0.68f, 0.55f), 0.2f));
            Part(visual, "Cap", PrimitiveType.Cylinder, new Vector3(0, 2.62f, 0),
                new Vector3(0.62f, 0.08f, 0.62f), Mats.Get("cap", new Color(0.12f, 0.16f, 0.35f), 0.2f));
            var brim = Part(visual, "Brim", PrimitiveType.Cube, new Vector3(0, 2.58f, 0.3f),
                new Vector3(0.55f, 0.05f, 0.35f), Mats.Get("cap2", new Color(0.12f, 0.16f, 0.35f), 0.2f));

            // Badge glint.
            Part(visual, "Badge", PrimitiveType.Cube, new Vector3(0.2f, 1.85f, 0.21f),
                new Vector3(0.12f, 0.12f, 0.03f), Mats.Emissive("badge", new Color(1f, 0.85f, 0.2f), 1.5f));

            return root.transform;
        }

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