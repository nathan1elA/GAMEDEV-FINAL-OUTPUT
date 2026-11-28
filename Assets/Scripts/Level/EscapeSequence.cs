using System.Collections;
using UnityEngine;

namespace GravityShift
{
    // after the third core: alarm, red lights, faster hazards, gravity flips on its own
    public class EscapeSequence : MonoBehaviour
    {
        public static EscapeSequence Instance { get; private set; }
        public bool Active { get; private set; }

        void Awake() { Instance = this; }

        public void Begin()
        {
            if (Active) return;
            Active = true;
            AudioManager.SetAlarm(true);
            MovingPlatform.SpeedMultiplier = 1.8f;
            LaserHazard.TimeScale = 1.7f;
            if (LightingController.Instance != null) LightingController.Instance.SetEmergency(true);
            if (HudController.Instance != null)
                HudController.Instance.ShowBanner("GRAVITY CORE STABILIZED\nFACILITY COLLAPSING - REACH THE EXIT!", 5f, new Color(1f, 0.3f, 0.2f));
            StartCoroutine(AutoShift());
        }

        public void End()
        {
            Active = false;
            StopAllCoroutines();
            AudioManager.SetAlarm(false);
            if (LightingController.Instance != null) LightingController.Instance.SetEmergency(false);
        }

        IEnumerator AutoShift()
        {
            yield return new WaitForSeconds(4f);
            while (Active)
            {
                if (GameManager.Instance != null && GameManager.InputEnabled)
                {
                    if (HudController.Instance != null)
                        HudController.Instance.ShowBanner("WARNING: GRAVITY SYSTEM FAILURE", 1.4f, new Color(1f, 0.8f, 0.1f));
                    if (CameraController.Instance != null) CameraController.Instance.Shake(0.25f, 1.2f);
                    yield return new WaitForSeconds(1.2f);

                    var gc = GravityController.Instance;
                    GravityDirection next;
                    do { next = (GravityDirection)Random.Range(0, 4); } while (next == gc.Current);
                    gc.TryShift(next, true);
                }
                yield return new WaitForSeconds(4.5f);
            }
        }
    }
}
