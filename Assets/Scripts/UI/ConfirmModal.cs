using System;
using UnityEngine;
using UnityEngine.UI;

namespace GravityShift
{
    // Yes / No dialog. Hidden by default; Show() puts it on top, Confirmed fires when the player presses YES.
    public class ConfirmModal : MonoBehaviour
    {
        public Text message;
        public Button yesButton, noButton;
        public event Action Confirmed;

        bool bound;

        void Awake() { Bind(); }

        public void Bind()
        {
            if (bound || yesButton == null || noButton == null) return;
            bound = true;
            yesButton.onClick.AddListener(() => { if (Confirmed != null) Confirmed(); });
            noButton.onClick.AddListener(Hide);
        }

        public void Show() { gameObject.SetActive(true); transform.SetAsLastSibling(); }
        public void Hide() { gameObject.SetActive(false); }

        // code-built version, used by the baker and as the fallback when no prefab exists
        public static ConfirmModal Build(Transform canvas, string question, bool bind = true)
        {
            var dim = UIFactory.FullScreen(canvas, "ConfirmModal", new Color(0f, 0f, 0f, 0.7f));
            var box = UIFactory.Panel(dim.transform, "Box", new Vector2(0.5f, 0.5f), Vector2.zero, new Vector2(700, 320), UIFactory.Dark);
            var modal = dim.gameObject.AddComponent<ConfirmModal>();
            modal.message = UIFactory.Label(box.transform, question, 36, new Vector2(0.5f, 1f), new Vector2(0, -50), new Vector2(620, 120), TextAnchor.MiddleCenter, Color.white, FontStyle.Bold);
            modal.yesButton = UIFactory.MakeButton(box.transform, "YES", new Vector2(0.5f, 0f), new Vector2(-120, 50), new Vector2(200, 70), null);
            modal.noButton = UIFactory.MakeButton(box.transform, "NO", new Vector2(0.5f, 0f), new Vector2(120, 50), new Vector2(200, 70), null);
            if (bind) modal.Bind();
            dim.gameObject.SetActive(false);
            return modal;
        }
    }
}
