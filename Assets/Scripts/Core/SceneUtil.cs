using UnityEngine;
using UnityEngine.SceneManagement;

namespace GravityShift
{
    public static class SceneUtil
    {
        public const string MainMenu = "MainMenu";
        public const string Ending = "Ending";

        public static string LevelScene(int level) { return "Level0" + level; }

        public static Camera CreateCamera(Color background)
        {
            var go = new GameObject("Main Camera");
            go.tag = "MainCamera";
            var cam = go.AddComponent<Camera>();
            cam.clearFlags = CameraClearFlags.SolidColor;
            cam.backgroundColor = background;
            go.AddComponent<AudioListener>();

            // optional skybox art: Assets/Resources/Skybox/GameSkybox (a Skybox material)
            var sky = Resources.Load<Material>("Skybox/GameSkybox");
            if (sky != null)
            {
                RenderSettings.skybox = sky;
                cam.clearFlags = CameraClearFlags.Skybox;
            }
            return cam;
        }

        public static void Load(string sceneName)
        {
            Time.timeScale = 1f;
            ScreenFader.Ensure().FadeAndLoad(sceneName);
        }

        public static void LoadLevel(int level) { Load(LevelScene(level)); }

        public static void Quit()
        {
#if UNITY_EDITOR
            UnityEditor.EditorApplication.isPlaying = false;
#else
            Application.Quit();
#endif
        }
    }
}
