using UnityEngine;

namespace GravityShift
{
    public class HintZone : MonoBehaviour
    {
        [TextArea] public string text;
        bool shown;

        void OnTriggerEnter(Collider other)
        {
            if (shown || other.GetComponent<PlayerController>() == null) return;
            shown = true;
            if (HudController.Instance != null) HudController.Instance.ShowMessage(text, 6f);
        }
    }
}
