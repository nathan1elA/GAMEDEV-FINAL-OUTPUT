using UnityEngine;

namespace GravityShift
{
    public class PlayerInteraction : MonoBehaviour
    {
        public float range = 3.5f;
        Interactable current;

        void Update()
        {
            current = FindTarget();
            if (HudController.Instance != null)
                HudController.Instance.SetPrompt(current != null && GameManager.InputEnabled ? "[F]  " + current.prompt : "");
            if (current != null && GameManager.InputEnabled && GameInput.Pressed(GameKey.Interact))
                current.Interact();
        }

        Interactable FindTarget()
        {
            Vector3 origin = transform.position;
            Collider[] hits = Physics.OverlapSphere(origin, range, ~0, QueryTriggerInteraction.Collide);
            Interactable best = null;
            float bestDist = float.MaxValue;
            for (int i = 0; i < hits.Length; i++)
            {
                var it = hits[i].GetComponentInParent<Interactable>();
                if (it == null || !it.Available) continue;
                Vector3 to = it.transform.position - origin;
                float dist = to.magnitude;
                RaycastHit rh;
                if (Physics.Raycast(origin, to.normalized, out rh, dist, ~0, QueryTriggerInteraction.Ignore)
                    && rh.distance < dist - 0.7f) continue;   // something solid is in the way
                if (dist < bestDist) { bestDist = dist; best = it; }
            }
            return best;
        }
    }
}
