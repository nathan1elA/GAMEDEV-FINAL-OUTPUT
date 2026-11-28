using UnityEngine;

namespace GravityShift
{
    // Scene setup for the main menu (camera, music, cursor). The menu itself is the MainMenuUI prefab.
    public class MainMenuManager : MonoBehaviour
    {
        void Awake()
        {
            Time.timeScale = 1f;
            Cursor.lockState = CursorLockMode.None;
            Cursor.visible = true;
            SceneUtil.CreateCamera(new Color(0.02f, 0.03f, 0.06f));
            AudioManager.Ensure().PlayMusic("MainMenu");
            SettingsManager.Apply();
            MainMenuView.Load();
        }
    }
}
