using UnityEngine;

namespace GravityShift
{
    public class PressurePlate : MonoBehaviour
    {
        public GravityDoor door;
        public Renderer plateRenderer;
        bool used;

        void OnTriggerEnter(Collider other)
        {
            if (used || other.GetComponent<PlayerController>() == null) return;
            used = true;
            if (plateRenderer != null) plateRenderer.sharedMaterial = MaterialLibrary.Get("Exit");
            AudioManager.Play(Sfx.Button);
            FX.Burst(transform.position, new Color(0.2f, 1f, 0.4f), 25, 3f);
            if (door != null) door.AddSwitch();
            if (HudController.Instance != null) HudController.Instance.ShowMessage("PRESSURE PLATE ACTIVATED", 2f);
        }
    }
}
