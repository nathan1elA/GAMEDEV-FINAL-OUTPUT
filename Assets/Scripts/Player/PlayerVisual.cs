using UnityEngine;

namespace GravityShift
{
    // Swaps the capsule for the robot model and animates it in code: run bob, forward lean,
    // jump stretch, landing squash and a thruster that flares while gravity shifts.
    [DisallowMultipleComponent]
    public class PlayerVisual : MonoBehaviour
    {
        Transform model;
        Animator animator;      // drives the idle / run / air / land clips when the controller asset exists
        Renderer thruster;
        PlayerController controller;
        GravityController gravity;
        Vector3 lastPosition;
        float speed, bobPhase, lean, squash;
        bool wasGrounded = true;

        public static PlayerVisual Attach(GameObject player)
        {
            var pv = player.GetComponent<PlayerVisual>();
            return pv != null ? pv : player.AddComponent<PlayerVisual>();
        }

        void Start()
        {
            controller = GetComponent<PlayerController>();
            gravity = GetComponent<GravityController>();

            var holder = new GameObject("Model").transform;
            holder.SetParent(transform, false);
            var robot = ModelLibrary.Spawn("Robot", holder);
            if (robot == null) { Destroy(holder.gameObject); enabled = false; return; }

            foreach (var mr in GetComponentsInChildren<MeshRenderer>())
                if (!mr.transform.IsChildOf(holder)) mr.enabled = false;   // hide the capsule and its visor

            var animController = Resources.Load<RuntimeAnimatorController>("Animations/RobotController");
            if (animController != null)
            {
                animator = holder.gameObject.AddComponent<Animator>();
                animator.runtimeAnimatorController = animController;
                animator.applyRootMotion = false;
            }

            model = holder;
            var t = robot.transform.Find("Glow_thruster");
            if (t != null) thruster = t.GetComponent<Renderer>();
            lastPosition = transform.position;
        }

        void Update()
        {
            if (model == null || controller == null) return;

            bool first = CameraController.IsFirstPerson;      // no body in front of the camera
            if (model.gameObject.activeSelf == first) model.gameObject.SetActive(!first);
            if (first) { lastPosition = transform.position; return; }

            Vector3 delta = transform.position - lastPosition;
            lastPosition = transform.position;
            Vector3 planar = Vector3.ProjectOnPlane(delta, gravity.UpVector);
            float measured = Time.deltaTime > 0.0001f ? planar.magnitude / Time.deltaTime : 0f;
            speed = Mathf.Lerp(speed, measured, 1f - Mathf.Exp(-10f * Time.deltaTime));

            bool grounded = controller.IsGrounded;
            if (animator != null)
            {
                animator.SetFloat("Speed", speed);
                animator.SetBool("Grounded", grounded);
                PulseThruster();
                return;
            }

            // fallback when the Animator assets have not been generated: the same motion, driven from code
            if (grounded && !wasGrounded) squash = 1f;          // landing
            else if (!grounded && wasGrounded) squash = -0.6f;  // take-off stretch
            wasGrounded = grounded;
            squash = Mathf.MoveTowards(squash, 0f, Time.deltaTime * 4f);

            float run = Mathf.Clamp01(speed / 5f);
            bobPhase += Time.deltaTime * (7f + speed);
            float bob = grounded ? Mathf.Abs(Mathf.Sin(bobPhase)) * 0.07f * run : 0f;
            lean = Mathf.Lerp(lean, Mathf.Clamp01(speed / 6.5f) * 14f, 1f - Mathf.Exp(-8f * Time.deltaTime));

            float sy = 1f - squash * 0.2f;
            float sxz = 1f + squash * 0.12f;
            model.localScale = new Vector3(sxz, sy, sxz);
            model.localPosition = new Vector3(0f, bob - (1f - sy), 0f);   // keeps the feet planted while squashing
            model.localRotation = Quaternion.Euler(lean + (grounded ? 0f : -6f), 0f, Mathf.Sin(bobPhase * 0.5f) * 3f * run);

            PulseThruster();
        }

        void PulseThruster()
        {
            if (thruster == null) return;
            float flare = 1f + (gravity.IsShifting ? 0.7f : 0f) + 0.12f * Mathf.Sin(Time.time * 22f);
            Color c = new Color(0.1f, 0.8f, 1f) * flare;
            c.a = 1f;
            ThemeController.SetColor(thruster, c, true);
        }
    }
}
