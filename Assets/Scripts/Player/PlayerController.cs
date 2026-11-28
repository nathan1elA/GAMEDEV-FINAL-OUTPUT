using UnityEngine;

namespace GravityShift
{
    // gravity is applied by hand in FixedUpdate, Physics.gravity is not used
    [RequireComponent(typeof(Rigidbody))]
    [RequireComponent(typeof(CapsuleCollider))]
    public class PlayerController : MonoBehaviour
    {
        [Header("Movement")]
        public float moveSpeed = 6.5f;
        public float acceleration = 45f;
        public float airControl = 0.6f;
        public float jumpSpeed = 8.5f;
        public float gravityStrength = 26f;
        public float terminalSpeed = 40f;

        [Header("Gravity Surf")]
        [Tooltip("Landing faster than this (a long fall after a gravity shift) starts a speed boost")]
        public float surfFallSpeed = 15f;
        public float surfBoost = 0.5f;
        public float surfDuration = 1.4f;

        public bool Frozen;
        public bool IsGrounded { get; private set; }
        // 1 right after a surf-landing, fading to 0
        public float SurfAmount { get { return surfDuration > 0f ? Mathf.Clamp01(surfTimer / surfDuration) : 0f; } }

        Rigidbody rb;
        CapsuleCollider col;
        GravityController gravity;
        Vector3 facing = Vector3.forward;
        Vector3 desiredDir;
        Vector2 moveInput;
        float jumpBuffer, coyote;
        float surfTimer, lastFallSpeed;
        bool wasGrounded = true;
        Quaternion targetRotation = Quaternion.identity;

        Vector3 Vel
        {
            get
            {
#if UNITY_6000_0_OR_NEWER
                return rb.linearVelocity;
#else
                return rb.velocity;
#endif
            }
            set
            {
#if UNITY_6000_0_OR_NEWER
                rb.linearVelocity = value;
#else
                rb.velocity = value;
#endif
            }
        }

        void Awake()
        {
            rb = GetComponent<Rigidbody>();
            col = GetComponent<CapsuleCollider>();
            gravity = GetComponent<GravityController>();

            rb.useGravity = false;                     // own gravity, see below
            rb.freezeRotation = true;
            rb.interpolation = RigidbodyInterpolation.Interpolate;
            rb.collisionDetectionMode = CollisionDetectionMode.Continuous;
            rb.sleepThreshold = 0f;

#if UNITY_6000_0_OR_NEWER
            var pm = new PhysicsMaterial("NoFriction");
            pm.frictionCombine = PhysicsMaterialCombine.Minimum;
#else
            var pm = new PhysicMaterial("NoFriction");
            pm.frictionCombine = PhysicMaterialCombine.Minimum;
#endif
            pm.dynamicFriction = 0f; pm.staticFriction = 0f; pm.bounciness = 0f;
            col.material = pm;
        }

        void Update()
        {
            bool input = GameManager.InputEnabled && !Frozen;
            moveInput = input ? GameInput.Move : Vector2.zero;
            if (input && GameInput.Pressed(GameKey.Jump)) jumpBuffer = 0.15f;
            if (jumpBuffer > 0f) jumpBuffer -= Time.deltaTime;

            // move relative to the camera, flattened onto the current floor
            Vector3 up = gravity.UpVector;
            Vector3 camFwd = CameraController.Instance != null ? CameraController.Instance.transform.forward : gravity.Frame * Vector3.forward;
            Vector3 f = Vector3.ProjectOnPlane(camFwd, up);
            if (f.sqrMagnitude < 0.001f) f = Vector3.ProjectOnPlane(gravity.Frame * Vector3.forward, up);
            f.Normalize();
            Vector3 r = Vector3.Cross(up, f);
            desiredDir = f * moveInput.y + r * moveInput.x;
            if (desiredDir.sqrMagnitude > 1f) desiredDir.Normalize();

            // keep feet pointing at the floor
            Vector3 frameUp = gravity.Frame * Vector3.up;
            if (desiredDir.sqrMagnitude > 0.01f)
                facing = Vector3.Slerp(facing, desiredDir.normalized, 1f - Mathf.Exp(-14f * Time.deltaTime));
            facing = Vector3.ProjectOnPlane(facing, frameUp);
            if (facing.sqrMagnitude < 0.001f) facing = gravity.Frame * Vector3.forward;
            facing.Normalize();
            targetRotation = Quaternion.LookRotation(facing, frameUp);
        }

        void FixedUpdate()
        {
            if (Frozen) { Vel = Vector3.zero; return; }

            float dt = Time.fixedDeltaTime;
            Vector3 g = gravity.Direction;
            Vector3 up = -g;
            Vector3 vel = Vel;
            Vector3 vert = Vector3.Project(vel, g);
            Vector3 planar = vel - vert;

            RaycastHit hit;
            IsGrounded = CheckGround(g, out hit);

            // Gravity Surf: a long fall ends in a burst of speed, so shifting early and landing hard keeps your momentum up
            if (!IsGrounded) lastFallSpeed = Mathf.Max(0f, Vector3.Dot(vel, g));
            if (IsGrounded && !wasGrounded) OnLanded(lastFallSpeed);
            wasGrounded = IsGrounded;
            if (surfTimer > 0f) surfTimer -= dt;
            if (IsGrounded) coyote = 0.12f; else coyote -= dt;

            // platform carry
            Vector3 platformVel = Vector3.zero;
            if (IsGrounded && hit.collider != null)
            {
                var mp = hit.collider.GetComponentInParent<MovingPlatform>();
                if (mp != null) platformVel = Vector3.ProjectOnPlane(mp.Velocity, g);
            }

            float surf = 1f + surfBoost * SurfAmount;
            Vector3 desired = gravity.IsShifting ? Vector3.zero : desiredDir * moveSpeed * surf;
            desired += platformVel;
            float acc = IsGrounded ? acceleration : acceleration * airControl;
            planar = Vector3.MoveTowards(planar, desired, acc * dt);

            // gravity
            if (IsGrounded && Vector3.Dot(vert, g) >= 0f) vert = g * 1f;
            else vert += g * gravityStrength * dt;
            if (Vector3.Dot(vert, g) > terminalSpeed) vert = g * terminalSpeed;

            if (jumpBuffer > 0f && coyote > 0f && !gravity.IsShifting)
            {
                vert = up * jumpSpeed;
                jumpBuffer = 0f; coyote = 0f; IsGrounded = false;
                AudioManager.Play(Sfx.Jump);
            }

            Vel = planar + vert;
            rb.MoveRotation(targetRotation);
        }

        void OnLanded(float impact)
        {
            if (impact >= surfFallSpeed)
            {
                surfTimer = surfDuration;
                GameSession.Surfs++;
                AudioManager.Play(Sfx.Button);
                FX.Burst(transform.position - gravity.UpVector * 0.9f, new Color(0.3f, 0.9f, 1f), 25, 4f);
                if (CameraController.Instance != null) CameraController.Instance.Shake(0.12f, 0.2f);
                if (HudController.Instance != null) HudController.Instance.ShowMessage("GRAVITY SURF", 0.8f);
            }
            else if (impact > 8f && CameraController.Instance != null)
            {
                CameraController.Instance.Shake(0.05f, 0.12f);
            }
        }

        // sphere cast toward the floor
        bool CheckGround(Vector3 g, out RaycastHit hit)
        {
            float r = col.radius * 0.9f;
            float dist = col.height * 0.5f - r + 0.15f;
            return Physics.SphereCast(transform.position, r, g, out hit, dist, ~0, QueryTriggerInteraction.Ignore);
        }

        public void TeleportTo(Vector3 position)
        {
            transform.position = position;
            rb.position = position;
            Vel = Vector3.zero;
            facing = gravity.Frame * Vector3.forward;
        }
    }
}
