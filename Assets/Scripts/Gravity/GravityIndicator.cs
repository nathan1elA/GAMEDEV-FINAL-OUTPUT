using UnityEngine;

namespace GravityShift
{
    // floating arrow showing which side should become the floor
    public class GravityIndicator : MonoBehaviour
    {
        public GravityDirection direction;
        public float bobDistance = 0.3f;
        Vector3 basePosition, dirVector;

        void Start()
        {
            basePosition = transform.position;
            dirVector = GravityController.ToVector(direction);
        }

        void Update()
        {
            transform.position = basePosition + dirVector * (Mathf.Sin(Time.time * 3f) * bobDistance);
        }

        public static GameObject BuildArrow(Transform parent, GravityDirection dir, float scale, Material material)
        {
            var root = new GameObject("Arrow_" + dir);
            root.transform.SetParent(parent, false);
            float angle = Vector3.SignedAngle(Vector3.up, GravityController.ToVector(dir), Vector3.forward);
            root.transform.localRotation = Quaternion.AngleAxis(angle, Vector3.forward);

            Bar(root.transform, new Vector3(0f, 0f, 0f), new Vector3(0.1f, 0.6f, 0.1f), 0f, scale, material);       // shaft
            Bar(root.transform, new Vector3(-0.13f, 0.17f, 0f), new Vector3(0.42f, 0.1f, 0.1f), 45f, scale, material);  // head, left half
            Bar(root.transform, new Vector3(0.13f, 0.17f, 0f), new Vector3(0.42f, 0.1f, 0.1f), -45f, scale, material);  // head, right half
            return root;
        }

        static void Bar(Transform parent, Vector3 pos, Vector3 size, float zRotation, float scale, Material material)
        {
            var g = GameObject.CreatePrimitive(PrimitiveType.Cube);
            g.name = "ArrowPart";
            Object.DestroyImmediate(g.GetComponent<Collider>());
            g.transform.SetParent(parent, false);
            g.transform.localPosition = pos * scale;
            g.transform.localRotation = Quaternion.Euler(0f, 0f, zRotation);
            g.transform.localScale = size * scale;
            g.GetComponent<Renderer>().sharedMaterial = material;
        }
    }
}
