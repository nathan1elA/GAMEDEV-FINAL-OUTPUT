using UnityEngine;

namespace GravityShift
{
    public class Checkpoint : MonoBehaviour
    {
        public Renderer[] frames;
        bool activated;

        void OnTriggerEnter(Collider other)
        {
            if (activated || other.GetComponent<PlayerController>() == null) return;
            activated = true;
            var gc = GravityController.Instance;
            GameManager.Instance.SetCheckpoint(other.transform.position, gc.Current);
            foreach (var r in frames) if (r != null) r.sharedMaterial = MaterialLibrary.Get("Exit");
            AudioManager.Play(Sfx.Checkpoint);
            FX.Burst(other.transform.position, new Color(0.3f, 1f, 0.5f), 40, 4f);
            if (HudController.Instance != null) HudController.Instance.ShowMessage("CHECKPOINT ACTIVATED", 2f);
        }
    }
}
