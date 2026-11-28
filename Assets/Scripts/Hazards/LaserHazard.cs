using UnityEngine;

namespace GravityShift
{
    // blinks on and off, flickers shortly before turning on
    // The beam is a solid slab across the whole corridor, so when the camera ends up on the far side of it
    // (you just walked past it) it would block the whole screen. While the slab sits between the camera and
    // the player, only the visual is hidden. The collider and the damage stay exactly the same.
    [RequireComponent(typeof(Hazard))]
    public class LaserHazard : MonoBehaviour
    {
        public static float TimeScale = 1f;

        public float onTime = 1.5f, offTime = 2f, offset;
        public bool alwaysOn;

        Hazard hazard;
        Collider col;
        Renderer rend;
        float clock;

        void Awake()
        {
            hazard = GetComponent<Hazard>();
            col = GetComponent<Collider>();
            rend = GetComponent<Renderer>();
        }

        void Start() { clock = offset; }

        void Update()
        {
            bool on = true, warn = false;
            if (!alwaysOn)
            {
                clock += Time.deltaTime * TimeScale;
                float cycle = onTime + offTime;
                float t = clock % cycle;
                on = t < onTime;
                warn = !on && (cycle - t) < 0.5f;
            }
            col.enabled = on;
            hazard.active = on;
            bool visible = on || (warn && ((int)(clock * 20f)) % 2 == 0);
            rend.enabled = visible && !BlocksCamera();
        }

        // true when the beam is between the camera and the player (or the camera is touching it)
        bool BlocksCamera()
        {
            var camCtrl = CameraController.Instance;
            var gravity = GravityController.Instance;
            if (camCtrl == null || gravity == null) return false;

            // the thin side of the slab is the one with the smallest scale
            Vector3 s = transform.lossyScale;
            int axis = (s.x <= s.y && s.x <= s.z) ? 0 : (s.y <= s.z ? 1 : 2);

            Vector3 cam = transform.InverseTransformPoint(camCtrl.transform.position);
            Vector3 ply = transform.InverseTransformPoint(gravity.transform.position);

            // camera must be inside the slab's footprint (otherwise it sees around it)
            int a = (axis + 1) % 3, b = (axis + 2) % 3;
            if (Mathf.Abs(cam[a]) > 0.6f || Mathf.Abs(cam[b]) > 0.6f) return false;

            // camera and player on opposite sides of the slab, or the camera is right up against it
            float margin = 0.15f / Mathf.Max(0.01f, s[axis]);       // ~0.15 world units, in local units
            bool opposite = cam[axis] * ply[axis] < 0f;
            bool touching = Mathf.Abs(cam[axis]) < 0.5f + margin;
            return opposite || touching;
        }
    }
}