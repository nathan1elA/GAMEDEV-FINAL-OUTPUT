using UnityEngine;

namespace GravityShift
{
    public abstract class Interactable : MonoBehaviour
    {
        public string prompt = "Interact";
        public bool Available = true;
        public abstract void Interact();
    }
}
