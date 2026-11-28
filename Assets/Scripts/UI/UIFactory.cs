using UnityEngine;
using UnityEngine.Events;
using UnityEngine.EventSystems;
using UnityEngine.UI;
#if ENABLE_INPUT_SYSTEM
using UnityEngine.InputSystem.UI;
#endif

namespace GravityShift
{
    public static class UIFactory
    {
        public static readonly Color Cyan = new Color(0.25f, 0.9f, 1f);
        public static readonly Color Gold = new Color(1f, 0.82f, 0.18f);
        public static readonly Color Dark = new Color(0.04f, 0.07f, 0.11f, 0.92f);

        // Optional UI art (Assets/Resources/UI): GameFont (Font), Panel and Button (9-sliced Sprites). Missing = flat coloured fallback.
        static Sprite panelSprite, buttonSprite;
        static bool uiSkinLoaded;
        static void LoadSkin()
        {
            if (uiSkinLoaded) return;
            uiSkinLoaded = true;
            panelSprite = Resources.Load<Sprite>("UI/Panel");
            buttonSprite = Resources.Load<Sprite>("UI/Button");
        }

        static Font font;
        public static Font DefaultFont
        {
            get
            {
                if (font == null) font = Resources.Load<Font>("UI/GameFont");
                if (font == null)
                {
#if UNITY_2022_2_OR_NEWER
                    font = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");
#else
                    font = Resources.GetBuiltinResource<Font>("Arial.ttf");
#endif
                }
                return font;
            }
        }

        // ensureEventSystem is false while baking prefabs in the editor, so no stray EventSystem lands in the open scene
        public static Canvas CreateCanvas(string name, int sortOrder = 0, bool ensureEventSystem = true)
        {
            var go = new GameObject(name);
            var c = go.AddComponent<Canvas>();
            c.renderMode = RenderMode.ScreenSpaceOverlay;
            c.sortingOrder = sortOrder;
            var s = go.AddComponent<CanvasScaler>();
            s.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
            s.referenceResolution = new Vector2(1920, 1080);
            s.matchWidthOrHeight = 0.5f;
            go.AddComponent<GraphicRaycaster>();
            if (ensureEventSystem) EnsureEventSystem();
            return c;
        }

        public static void EnsureEventSystem()
        {
            if (EventSystem.current != null) return;
            var go = new GameObject("EventSystem");
            go.AddComponent<EventSystem>();
#if ENABLE_INPUT_SYSTEM
            var m = go.AddComponent<InputSystemUIInputModule>();
            m.AssignDefaultActions();
#else
            go.AddComponent<StandaloneInputModule>();
#endif
        }

        // anchor = both anchor and pivot (so (0,1) is top-left and grows to the right/down)
        public static RectTransform Rect(Transform parent, string name, Vector2 anchor, Vector2 pos, Vector2 size)
        {
            var go = new GameObject(name, typeof(RectTransform));
            go.transform.SetParent(parent, false);
            var rt = (RectTransform)go.transform;
            rt.anchorMin = anchor; rt.anchorMax = anchor; rt.pivot = anchor;
            rt.anchoredPosition = pos; rt.sizeDelta = size;
            return rt;
        }

        public static Image Panel(Transform parent, string name, Vector2 anchor, Vector2 pos, Vector2 size, Color color)
        {
            var rt = Rect(parent, name, anchor, pos, size);
            var img = rt.gameObject.AddComponent<Image>();
            img.color = color;
            if (name == "Box")
            {
                LoadSkin();
                if (panelSprite != null) { img.sprite = panelSprite; img.type = Image.Type.Sliced; }
            }
            return img;
        }

        public static Image FullScreen(Transform parent, string name, Color color)
        {
            var go = new GameObject(name, typeof(RectTransform));
            go.transform.SetParent(parent, false);
            var rt = (RectTransform)go.transform;
            rt.anchorMin = Vector2.zero; rt.anchorMax = Vector2.one;
            rt.offsetMin = Vector2.zero; rt.offsetMax = Vector2.zero;
            var img = go.AddComponent<Image>();
            img.color = color;
            return img;
        }

        public static Text Label(Transform parent, string text, int size, Vector2 anchor, Vector2 pos, Vector2 box,
                                 TextAnchor align, Color color, FontStyle style = FontStyle.Normal)
        {
            var rt = Rect(parent, "Label", anchor, pos, box);
            var t = rt.gameObject.AddComponent<Text>();
            t.font = DefaultFont;
            t.text = text; t.fontSize = size; t.alignment = align; t.color = color; t.fontStyle = style;
            t.horizontalOverflow = HorizontalWrapMode.Wrap;
            t.verticalOverflow = VerticalWrapMode.Overflow;
            t.raycastTarget = false;
            return t;
        }

        public static Button MakeButton(Transform parent, string label, Vector2 anchor, Vector2 pos, Vector2 size, UnityAction onClick)
        {
            var img = Panel(parent, "Button_" + label, anchor, pos, size, Color.white);
            LoadSkin();
            if (buttonSprite != null) { img.sprite = buttonSprite; img.type = Image.Type.Sliced; }
            var b = img.gameObject.AddComponent<Button>();
            b.targetGraphic = img;
            var cb = b.colors;
            cb.normalColor = new Color(0.08f, 0.25f, 0.35f, 0.95f);
            cb.highlightedColor = new Color(0.15f, 0.5f, 0.65f, 1f);
            cb.pressedColor = new Color(0.3f, 0.8f, 0.9f, 1f);
            cb.selectedColor = cb.normalColor;
            b.colors = cb;
            img.gameObject.AddComponent<UIButtonSfx>();                   // click sound, bound when the button wakes up
            if (onClick != null) b.onClick.AddListener(onClick);          // null when the owning component binds it later
            var t = Label(img.transform, label, 30, new Vector2(0.5f, 0.5f), Vector2.zero, size, TextAnchor.MiddleCenter, Color.white, FontStyle.Bold);
            return b;
        }

        // two squares, one rotated 45 deg
        public static readonly Color StarOn = new Color(1f, 0.85f, 0.2f);
        public static readonly Color StarOff = new Color(0.3f, 0.32f, 0.38f, 0.9f);

        // returns both squares so the owner can recolour the star later
        public static Image[] Star(Transform parent, Vector2 anchor, Vector2 pos, float size, bool filled)
        {
            Color col = filled ? StarOn : StarOff;
            var squares = new Image[2];
            for (int i = 0; i < 2; i++)
            {
                var go = new GameObject("Star", typeof(RectTransform));
                go.transform.SetParent(parent, false);
                var rt = (RectTransform)go.transform;
                rt.anchorMin = anchor; rt.anchorMax = anchor; rt.pivot = new Vector2(0.5f, 0.5f);
                rt.anchoredPosition = pos; rt.sizeDelta = new Vector2(size, size) * 0.8f;
                rt.localRotation = Quaternion.Euler(0f, 0f, i == 0 ? 0f : 45f);
                var img = go.AddComponent<Image>();
                img.color = col; img.raycastTarget = false;
                squares[i] = img;
            }
            return squares;
        }

        public static void SetButtonText(Button b, string text)
        {
            var t = b.GetComponentInChildren<Text>();
            if (t != null) t.text = text;
        }

        // fill is anchorMax.x, 0..1
        public static RectTransform Bar(Transform parent, Vector2 anchor, Vector2 pos, Vector2 size, Color fillColor)
        {
            var bg = Panel(parent, "Bar", anchor, pos, size, new Color(0f, 0f, 0f, 0.55f));
            var go = new GameObject("Fill", typeof(RectTransform));
            go.transform.SetParent(bg.transform, false);
            var rt = (RectTransform)go.transform;
            rt.anchorMin = Vector2.zero; rt.anchorMax = Vector2.one;
            rt.offsetMin = new Vector2(2, 2); rt.offsetMax = new Vector2(-2, -2);
            go.AddComponent<Image>().color = fillColor;
            return rt;
        }

        public static void SetBar(RectTransform fill, float pct)
        {
            fill.anchorMax = new Vector2(Mathf.Clamp01(pct), 1f);
        }

        public static Slider MakeSlider(Transform parent, Vector2 anchor, Vector2 pos, Vector2 size,
                                        float min, float max, float value, UnityAction<float> onChange)
        {
            var root = Rect(parent, "Slider", anchor, pos, size);
            var slider = root.gameObject.AddComponent<Slider>();

            var bg = FullScreen(root, "Background", new Color(0f, 0f, 0f, 0.6f));

            var fillArea = new GameObject("Fill Area", typeof(RectTransform));
            fillArea.transform.SetParent(root, false);
            var fa = (RectTransform)fillArea.transform;
            fa.anchorMin = Vector2.zero; fa.anchorMax = Vector2.one;
            fa.offsetMin = new Vector2(5, 5); fa.offsetMax = new Vector2(-5, -5);
            var fill = new GameObject("Fill", typeof(RectTransform));
            fill.transform.SetParent(fa, false);
            fill.AddComponent<Image>().color = Cyan;
            var fr = (RectTransform)fill.transform;
            fr.anchorMin = Vector2.zero; fr.anchorMax = Vector2.one;
            fr.offsetMin = Vector2.zero; fr.offsetMax = Vector2.zero;

            var handleArea = new GameObject("Handle Slide Area", typeof(RectTransform));
            handleArea.transform.SetParent(root, false);
            var ha = (RectTransform)handleArea.transform;
            ha.anchorMin = Vector2.zero; ha.anchorMax = Vector2.one;
            ha.offsetMin = new Vector2(10, 0); ha.offsetMax = new Vector2(-10, 0);
            var handle = new GameObject("Handle", typeof(RectTransform));
            handle.transform.SetParent(ha, false);
            var himg = handle.AddComponent<Image>();
            himg.color = Color.white;
            var hr = (RectTransform)handle.transform;
            hr.anchorMin = new Vector2(0, 0); hr.anchorMax = new Vector2(0, 1);
            hr.sizeDelta = new Vector2(20, 0);

            slider.fillRect = fr;
            slider.handleRect = hr;
            slider.targetGraphic = himg;
            slider.direction = Slider.Direction.LeftToRight;
            slider.minValue = min; slider.maxValue = max;
            slider.value = value;
            if (onChange != null) slider.onValueChanged.AddListener(onChange);
            return slider;
        }
    }
}
