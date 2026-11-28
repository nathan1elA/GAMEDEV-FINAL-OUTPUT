using System.Collections;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

namespace GravityShift
{
    // Black fade between scenes: fades out, loads the next scene asynchronously, then fades back in.
    // Survives scene loads; runs on unscaled time so it also works while the game is paused.
    public class ScreenFader : MonoBehaviour
    {
        const float FadeTime = 0.35f;
        static ScreenFader instance;
        CanvasGroup group;
        bool loading;

        public static ScreenFader Ensure()
        {
            if (instance != null) return instance;
            var go = new GameObject("ScreenFader");
            DontDestroyOnLoad(go);
            instance = go.AddComponent<ScreenFader>();
            instance.Build();
            return instance;
        }

        void Build()
        {
            var canvas = gameObject.AddComponent<Canvas>();
            canvas.renderMode = RenderMode.ScreenSpaceOverlay;
            canvas.sortingOrder = 5000;
            group = gameObject.AddComponent<CanvasGroup>();
            group.alpha = 0f;
            group.blocksRaycasts = false;
            group.interactable = false;

            var black = new GameObject("Black");
            black.transform.SetParent(transform, false);
            var image = black.AddComponent<Image>();
            image.color = Color.black;
            image.raycastTarget = false;
            var rt = image.rectTransform;
            rt.anchorMin = Vector2.zero;
            rt.anchorMax = Vector2.one;
            rt.offsetMin = rt.offsetMax = Vector2.zero;

            SceneManager.sceneLoaded += OnSceneLoaded;
        }

        public void FadeAndLoad(string sceneName)
        {
            if (loading) return;
            loading = true;
            StartCoroutine(LoadRoutine(sceneName));
        }

        IEnumerator LoadRoutine(string sceneName)
        {
            yield return Fade(1f);
            var op = SceneManager.LoadSceneAsync(sceneName);
            while (!op.isDone) yield return null;
        }

        void OnSceneLoaded(Scene scene, LoadSceneMode mode)
        {
            loading = false;
            group.alpha = 1f;
            StartCoroutine(Fade(0f));
        }

        IEnumerator Fade(float target)
        {
            float start = group.alpha;
            for (float t = 0f; t < FadeTime; t += Time.unscaledDeltaTime)
            {
                group.alpha = Mathf.Lerp(start, target, t / FadeTime);
                yield return null;
            }
            group.alpha = target;
        }
    }
}
