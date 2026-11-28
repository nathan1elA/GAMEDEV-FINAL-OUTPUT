using System;
using System.Collections;
using UnityEngine;

namespace GravityShift
{
    public enum GravityDirection { Down, Up, Left, Right }

    // current gravity direction, energy and cooldown. PlayerController reads Direction and applies it.
    // Q/E rotate around the tube, 1-4 pick a side, R goes back to Down
    public class GravityController : MonoBehaviour
    {
        public static GravityController Instance { get; private set; }

        [Header("Shifting")]
        public float rotateTime = 0.45f;
        public float cooldown = 1.5f;
        public float shiftCost = 20f;

        [Header("Energy")]
        public float maxEnergy = 100f;
        public float energyRegenPerSecond = 8f;

        public GravityDirection Current { get; private set; }
        // eased rotation of player + camera
        public Quaternion Frame { get; private set; }
        public bool IsShifting { get; private set; }
        public float Energy { get; private set; }
        public float CooldownLeft { get; private set; }
        public event Action<GravityDirection> Shifted;

        static readonly GravityDirection[] Ring =
            { GravityDirection.Down, GravityDirection.Left, GravityDirection.Up, GravityDirection.Right };

        public static Vector3 ToVector(GravityDirection d)
        {
            switch (d)
            {
                case GravityDirection.Up: return Vector3.up;
                case GravityDirection.Left: return Vector3.left;
                case GravityDirection.Right: return Vector3.right;
                default: return Vector3.down;
            }
        }

        public Vector3 Direction { get { return ToVector(Current); } }
        public Vector3 UpVector { get { return -ToVector(Current); } }

        void Awake()
        {
            Instance = this;
            Current = GravityDirection.Down;
            Frame = Quaternion.identity;
            Energy = maxEnergy;
        }

        void Update()
        {
            if (CooldownLeft > 0f) CooldownLeft = Mathf.Max(0f, CooldownLeft - Time.deltaTime);
            Energy = Mathf.Min(maxEnergy, Energy + energyRegenPerSecond * Time.deltaTime);
            if (!GameManager.InputEnabled) return;

            if (GameInput.Pressed(GameKey.ShiftLeft)) TryShift(Rotate(1));
            else if (GameInput.Pressed(GameKey.ShiftRight)) TryShift(Rotate(-1));
            else if (GameInput.Pressed(GameKey.GravityDown)) TryShift(GravityDirection.Down);
            else if (GameInput.Pressed(GameKey.GravityUp)) TryShift(GravityDirection.Up);
            else if (GameInput.Pressed(GameKey.GravityLeft)) TryShift(GravityDirection.Left);
            else if (GameInput.Pressed(GameKey.GravityRight)) TryShift(GravityDirection.Right);
            else if (GameInput.Pressed(GameKey.ResetGravity)) TryShift(GravityDirection.Down);
        }

        GravityDirection Rotate(int step)
        {
            int i = Array.IndexOf(Ring, Current);
            return Ring[(i + step + 4) % 4];
        }

        public void AddEnergy(float amount) { Energy = Mathf.Min(maxEnergy, Energy + amount); }

        // force skips cooldown and energy (escape sequence uses it)
        public bool TryShift(GravityDirection target, bool force = false)
        {
            if (target == Current) return false;
            if (!force)
            {
                if (IsShifting) return false;
                if (CooldownLeft > 0f || Energy < shiftCost)
                {
                    AudioManager.Play(Sfx.Denied);
                    if (HudController.Instance != null)
                        HudController.Instance.ShowMessage(Energy < shiftCost ? "NOT ENOUGH GRAVITY ENERGY" : "GRAVITY SHIFT RECHARGING", 1.2f);
                    return false;
                }
                Energy -= shiftCost;
                CooldownLeft = cooldown;
                GameSession.GravityShifts++;
            }
            StopAllCoroutines();
            StartCoroutine(ShiftRoutine(target));
            return true;
        }

        IEnumerator ShiftRoutine(GravityDirection target)
        {
            IsShifting = true;
            Vector3 oldUp = UpVector;
            Current = target;                       // gravity flips right away, rotation catches up
            Vector3 newUp = UpVector;
            float angle = Vector3.SignedAngle(oldUp, newUp, Vector3.forward);
            Quaternion start = Frame;

            AudioManager.Play(Sfx.Charge);
            AudioManager.Play(Sfx.Shift);
            FX.Burst(transform.position, new Color(0.2f, 0.9f, 1f), 40, 5f);
            if (LightingController.Instance != null) LightingController.Instance.Pulse();
            if (CameraController.Instance != null) CameraController.Instance.Shake(0.15f, 0.3f);
            if (HudController.Instance != null)
            {
                HudController.Instance.ShowGravityLabel(target);
                HudController.Instance.Flash(new Color(0.4f, 0.9f, 1f, 0.35f));
            }
            if (Shifted != null) Shifted(target);

            float t = 0f;
            while (t < rotateTime)
            {
                t += Time.deltaTime;
                float s = Mathf.SmoothStep(0f, 1f, Mathf.Clamp01(t / rotateTime));
                Frame = Quaternion.AngleAxis(angle * s, Vector3.forward) * start;
                yield return null;
            }
            Frame = Quaternion.AngleAxis(angle, Vector3.forward) * start;
            IsShifting = false;
        }

        // no animation, used on respawn
        public void SetImmediate(GravityDirection d)
        {
            StopAllCoroutines();
            Current = d;
            IsShifting = false;
            float angle = Vector3.SignedAngle(Vector3.up, UpVector, Vector3.forward);
            Frame = Quaternion.AngleAxis(angle, Vector3.forward);
            CooldownLeft = 0f;
        }
    }
}
