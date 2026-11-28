using UnityEngine;

namespace GravityShift
{
    public class CameraController : MonoBehaviour
    {
        public static CameraController Instance { get; private set; }

        public Transform target;
        public float distance = 6f;
        public float focusHeight = 0.8f;
        public float eyeHeight = 0.55f;          // first person: eye position above the player centre
        public static bool IsFirstPerson { get { return SettingsManager.FirstPerson; } }

        float yaw, pitch = 20f;
        Camera cam;
        PlayerController player;
        float baseFov, fovKick;
        float shakeTime, shakeDuration = 0.01f, shakeMagnitude;

        void Awake() { Instance = this; }

        void Start()
        {
            cam = GetComponent<Camera>();
            if (cam != null) baseFov = cam.fieldOfView;
            if (target != null) player = target.GetComponent<PlayerController>();
        }

        public void Shake(float magnitude, float duration)
        {
            shakeMagnitude = Mathf.Max(shakeMagnitude, magnitude);
            shakeTime = Mathf.Max(shakeTime, duration);
            shakeDuration = Mathf.Max(0.01f, duration);
        }

        void LateUpdate()
        {
            if (target == null || GravityController.Instance == null) return;

            bool first = IsFirstPerson;
            if (GameManager.InputEnabled)
            {
                if (GameInput.Pressed(GameKey.ToggleView))
                {
                    first = !first;
                    SettingsManager.FirstPerson = first;
                    if (HudController.Instance != null) HudController.Instance.ShowMessage(first ? "FIRST PERSON" : "THIRD PERSON", 1f);
                }
                Vector2 look = GameInput.Look * SettingsManager.Sensitivity;
                yaw += look.x;
                pitch = first ? Mathf.Clamp(pitch - look.y, -80f, 80f) : Mathf.Clamp(pitch - look.y, -25f, 70f);
            }

            Quaternion frame = GravityController.Instance.Frame;
            Quaternion rot = frame * Quaternion.Euler(pitch, yaw, 0f);
            Vector3 pos;
            if (first)
            {
                // eyes of the robot, looking along the camera rotation
                pos = target.position + frame * Vector3.up * eyeHeight + rot * Vector3.forward * 0.15f;
            }
            else
            {
                Vector3 focus = target.position + frame * Vector3.up * focusHeight;
                Vector3 dir = -(rot * Vector3.forward);
                float dist = distance;

                RaycastHit hit;
                if (Physics.SphereCast(focus, 0.25f, dir, out hit, distance, ~0, QueryTriggerInteraction.Ignore)
                    && !hit.collider.transform.IsChildOf(target))
                    dist = Mathf.Max(0.8f, hit.distance);

                pos = focus + dir * dist;
            }
            if (shakeTime > 0f)
            {
                shakeTime -= Time.deltaTime;
                pos += Random.insideUnitSphere * shakeMagnitude * Mathf.Clamp01(shakeTime / shakeDuration);
            }
            else shakeMagnitude = 0f;

            transform.SetPositionAndRotation(pos, rot);

            if (cam != null && player != null)
            {
                fovKick = Mathf.Lerp(fovKick, player.SurfAmount * 9f, 1f - Mathf.Exp(-6f * Time.deltaTime));
                cam.fieldOfView = baseFov + (first ? 12f : 0f) + fovKick;
            }
        }
    }
}
