using UnityEngine;

namespace GravityShift
{
    // Scene setup for the ending (camera, music, cursor). The results screen itself is the EndingUI prefab.
    public class EndingManager : MonoBehaviour
    {
        void Awake()
        {
            Time.timeScale = 1f;
            Cursor.lockState = CursorLockMode.None;
            Cursor.visible = true;
            SceneUtil.CreateCamera(new Color(0.02f, 0.03f, 0.06f));
            AudioManager.Ensure().PlayMusic("Ending");
            SettingsManager.Apply();
            EndingView.Load();
        }
    }
}
