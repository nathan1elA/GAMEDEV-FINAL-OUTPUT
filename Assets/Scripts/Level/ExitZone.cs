using UnityEngine;

namespace GravityShift
{
    public class ExitZone : MonoBehaviour
    {
        void OnTriggerEnter(Collider other)
        {
            if (other.GetComponent<PlayerController>() == null) return;
            if (GameManager.Instance != null) GameManager.Instance.CompleteLevel();
        }
    }
}
