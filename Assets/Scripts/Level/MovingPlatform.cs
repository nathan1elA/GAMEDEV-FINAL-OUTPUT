using UnityEngine;

namespace GravityShift
{
    // Velocity is exposed so the player can ride it
    [RequireComponent(typeof(Rigidbody))]
    public class MovingPlatform : MonoBehaviour
    {
        public static float SpeedMultiplier = 1f;

        public Vector3 pointA, pointB;
        public float speed = 2f;
        public float waitTime = 0.4f;
        public Vector3 Velocity { get; private set; }

        Rigidbody rb;
        Vector3 target;
        float waitLeft;

        void Awake() { rb = GetComponent<Rigidbody>(); target = pointB; }   // pointB is serialized, so a platform baked into a scene works without Init()

        public void Init(Vector3 a, Vector3 b, float moveSpeed, float wait)
        {
            if (rb == null) rb = GetComponent<Rigidbody>();
            pointA = a; pointB = b; speed = moveSpeed; waitTime = wait;
            transform.position = a;
            rb.position = a;
            target = b;
        }

        void FixedUpdate()
        {
            if (waitLeft > 0f) { waitLeft -= Time.fixedDeltaTime; Velocity = Vector3.zero; return; }
            Vector3 cur = rb.position;
            Vector3 next = Vector3.MoveTowards(cur, target, speed * SpeedMultiplier * Time.fixedDeltaTime);
            Velocity = (next - cur) / Time.fixedDeltaTime;
            rb.MovePosition(next);
            if ((next - target).sqrMagnitude < 0.0001f)
            {
                target = (target == pointB) ? pointA : pointB;
                waitLeft = waitTime;
            }
        }
    }
}
