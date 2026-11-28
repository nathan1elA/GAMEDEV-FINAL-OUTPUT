using System.Collections;
using UnityEngine;

namespace GravityShift
{
    // opens once enough switches are pressed (and gravity points the right way). Stays open.
    public class GravityDoor : MonoBehaviour
    {
        public string doorName = "DOOR";
        public int switchesRequired;
        public bool requireGravity;
        public GravityDirection requiredGravity;

        public bool IsOpen { get; private set; }

        int switchCount;
        bool opening;
        Collider col;
        Renderer rend;

        void Awake() { col = GetComponent<Collider>(); rend = GetComponent<Renderer>(); }

        public void AddSwitch() { switchCount++; }

        bool Satisfied
        {
            get
            {
                if (switchCount < switchesRequired) return false;
                if (requireGravity && GravityController.Instance != null && GravityController.Instance.Current != requiredGravity) return false;
                return true;
            }
        }

        void Update()
        {
            if (IsOpen || opening) { ClearStatus(); return; }

            if (Satisfied) { Open(); return; }

            if (GravityController.Instance == null || HudController.Instance == null) return;
            float dz = Mathf.Abs(GravityController.Instance.transform.position.z - transform.position.z);
            if (dz > 10f) { ClearStatus(); return; }

            string s = "DOOR LOCKED";
            if (switchesRequired > 0) s += "   SWITCHES " + Mathf.Min(switchCount, switchesRequired) + "/" + switchesRequired;
            if (requireGravity)
                s += "\nREQUIRES GRAVITY: " + requiredGravity.ToString().ToUpper()
                   + "  (NOW: " + GravityController.Instance.Current.ToString().ToUpper() + ")";
            HudController.Instance.ShowDoorStatus(this, s);
        }

        void ClearStatus() { if (HudController.Instance != null) HudController.Instance.ClearDoorStatus(this); }

        void Open()
        {
            opening = true;
            AudioManager.Play(Sfx.Door);
            FX.Burst(transform.position, new Color(0.7f, 0.4f, 1f), 60, 6f, 0.3f, 1f);
            if (HudController.Instance != null) HudController.Instance.ShowMessage("DOOR OPEN", 2f);
            StartCoroutine(OpenRoutine());
        }

        // scale the slab down to nothing
        IEnumerator OpenRoutine()
        {
            const float duration = 0.9f;
            ProceduralAnimation.Play(gameObject, ProceduralAnimation.DoorOpen(transform.localScale, duration));
            yield return new WaitForSeconds(duration * 0.5f);
            if (col != null) col.enabled = false;
            yield return new WaitForSeconds(duration * 0.5f);
            if (rend != null) rend.enabled = false;
            IsOpen = true;
        }
    }
}
