using UnityEngine;

namespace GravityShift
{
    public class GravityCore : Interactable
    {
        public GravityDoor door;
        public static int Activated;
        public static int Total = 3;
        bool used;

        public static void ResetStatics() { Activated = 0; }

        void Update() { transform.Rotate(0f, 60f * Time.deltaTime, 0f, Space.World); }

        public override void Interact()
        {
            if (used) return;
            used = true;
            Available = false;
            Activated++;
            GetComponent<Renderer>().sharedMaterial = MaterialLibrary.Get("Exit");
            AudioManager.Play(Sfx.Button);
            FX.Burst(transform.position, new Color(0.3f, 1f, 0.5f), 80, 6f, 0.3f, 1.2f);
            if (door != null) door.AddSwitch();
            if (HudController.Instance != null)
                HudController.Instance.ShowMessage("GRAVITY CORE " + Activated + " / " + Total, 2.5f);
            if (Activated >= Total && EscapeSequence.Instance != null) EscapeSequence.Instance.Begin();
        }
    }
}
