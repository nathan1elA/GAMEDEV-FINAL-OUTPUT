using UnityEngine;
using UnityEngine.UI;

namespace GravityShift
{
    // Put on any Button to play the click sound. Lives on the button itself so baked UI prefabs keep it.
    [RequireComponent(typeof(Button))]
    public class UIButtonSfx : MonoBehaviour
    {
        void Awake()
        {
            GetComponent<Button>().onClick.AddListener(() => AudioManager.Play(Sfx.Click));
        }
    }
}
