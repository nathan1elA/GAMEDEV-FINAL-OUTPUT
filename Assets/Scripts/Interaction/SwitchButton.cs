using UnityEngine;

namespace GravityShift
{
    public class SwitchButton : Interactable
    {
        public GravityDoor door;
        bool used;

        public override void Interact()
        {
            if (used) return;
            used = true;
            Available = false;
            GetComponent<Renderer>().sharedMaterial = MaterialLibrary.Get("Exit");
            ProceduralAnimation.Play(gameObject, ProceduralAnimation.ButtonPress(transform.localScale));
            AudioManager.Play(Sfx.Button);
            FX.Burst(transform.position, new Color(0.2f, 1f, 0.4f), 25, 3f);
            if (door != null) door.AddSwitch();
            if (HudController.Instance != null) HudController.Instance.ShowMessage("BUTTON ACTIVATED", 2f);
        }
    }
}
