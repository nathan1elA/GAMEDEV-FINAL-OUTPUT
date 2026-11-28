using UnityEngine;
using UnityEngine.UI;

namespace GravityShift
{
    public class HudController : MonoBehaviour
    {
        public static HudController Instance { get; private set; }

        // references to the HUD elements; filled in by the HudUI prefab (or by Build)
        public RectTransform healthFill, energyFill, cooldownFill;
        public Text energyLabel, levelText, cooldownText, timerText, cellsText, gravityLabel, messageText, promptText, doorText, bannerText;
        public Image flashImage;

        float messageT, gravityT, bannerT, flashT;
        Color flashColor;
        GravityDoor doorOwner;

        void Awake() { Instance = this; }

        public static HudController Create(Transform parent)
        {
            var hud = UIPrefabs.Load<HudController>("HudUI", parent);
            return hud != null ? hud : Build(parent, true);
        }

        // code-built version, used by the baker and as the fallback when no prefab exists
        public static HudController Build(Transform parent, bool runtime)
        {
            Canvas canvas = UIFactory.CreateCanvas("HudUI", 0, runtime);
            if (parent != null) canvas.transform.SetParent(parent, false);
            Transform c = canvas.transform;
            var hud = canvas.gameObject.AddComponent<HudController>();

            hud.flashImage = UIFactory.FullScreen(c, "Flash", new Color(1, 1, 1, 0));
            hud.flashImage.raycastTarget = false;

            // top-left: health + energy + cooldown
            UIFactory.Label(c, "HEALTH", 22, new Vector2(0, 1), new Vector2(30, -20), new Vector2(300, 30), TextAnchor.MiddleLeft, Color.white, FontStyle.Bold);
            hud.healthFill = UIFactory.Bar(c, new Vector2(0, 1), new Vector2(30, -55), new Vector2(420, 28), new Color(0.2f, 0.9f, 0.3f));
            hud.energyLabel = UIFactory.Label(c, "GRAVITY ENERGY", 22, new Vector2(0, 1), new Vector2(30, -100), new Vector2(420, 30), TextAnchor.MiddleLeft, Color.white, FontStyle.Bold);
            hud.energyFill = UIFactory.Bar(c, new Vector2(0, 1), new Vector2(30, -135), new Vector2(420, 28), new Color(0.2f, 0.6f, 1f));
            hud.cooldownText = UIFactory.Label(c, "", 22, new Vector2(0, 1), new Vector2(30, -178), new Vector2(500, 30), TextAnchor.MiddleLeft, UIFactory.Cyan);
            hud.cooldownFill = UIFactory.Bar(c, new Vector2(0, 1), new Vector2(30, -210), new Vector2(420, 14), UIFactory.Cyan);

            // top-right: timer + cells
            hud.timerText = UIFactory.Label(c, "00:00", 40, new Vector2(1, 1), new Vector2(-30, -20), new Vector2(300, 50), TextAnchor.MiddleRight, Color.white, FontStyle.Bold);
            hud.cellsText = UIFactory.Label(c, "", 26, new Vector2(1, 1), new Vector2(-30, -75), new Vector2(400, 40), TextAnchor.MiddleRight, new Color(0.4f, 0.7f, 1f));
            hud.levelText = UIFactory.Label(c, "", 24, new Vector2(1, 1), new Vector2(-30, -115), new Vector2(700, 30), TextAnchor.MiddleRight, new Color(1, 1, 1, 0.8f));
            // anchors with pivot==anchor: right aligned text boxes extend left, so negative x offset is right

            hud.gravityLabel = UIFactory.Label(c, "", 64, new Vector2(0.5f, 1), new Vector2(0, -120), new Vector2(900, 90), TextAnchor.MiddleCenter, UIFactory.Cyan, FontStyle.Bold);
            hud.bannerText = UIFactory.Label(c, "", 44, new Vector2(0.5f, 1), new Vector2(0, -230), new Vector2(1400, 160), TextAnchor.UpperCenter, Color.red, FontStyle.Bold);
            var bannerOutline = hud.bannerText.gameObject.AddComponent<Outline>();
            bannerOutline.effectColor = new Color(0f, 0f, 0f, 0.9f);
            bannerOutline.effectDistance = new Vector2(3f, -3f);
            hud.messageText = UIFactory.Label(c, "", 32, new Vector2(0.5f, 0), new Vector2(0, 230), new Vector2(1200, 120), TextAnchor.LowerCenter, Color.white);
            hud.doorText = UIFactory.Label(c, "", 30, new Vector2(0.5f, 0), new Vector2(0, 360), new Vector2(1200, 100), TextAnchor.LowerCenter, new Color(1f, 0.85f, 0.2f), FontStyle.Bold);
            hud.promptText = UIFactory.Label(c, "", 40, new Vector2(0.5f, 0), new Vector2(0, 150), new Vector2(900, 60), TextAnchor.MiddleCenter, new Color(1f, 0.95f, 0.4f), FontStyle.Bold);

            UIFactory.Label(c, "WASD Move   Mouse Look   Space Jump   Q / E Shift Gravity   1-4 Pick Direction   R Reset   F Interact   V Camera   Esc Pause",
                18, new Vector2(0, 0), new Vector2(30, 20), new Vector2(1500, 30), TextAnchor.MiddleLeft, new Color(1, 1, 1, 0.55f));
            return hud;
        }

        void Update()
        {
            var gc = GravityController.Instance;
            var gm = GameManager.Instance;
            if (gc != null)
            {
                UIFactory.SetBar(energyFill, gc.Energy / gc.maxEnergy);
                energyLabel.text = "GRAVITY ENERGY   " + Mathf.RoundToInt(gc.Energy / gc.maxEnergy * 100f) + "%";
                UIFactory.SetBar(cooldownFill, 1f - gc.CooldownLeft / gc.cooldown);
                cooldownText.text = gc.CooldownLeft > 0f ? "GRAVITY SHIFT   READY IN " + gc.CooldownLeft.ToString("0.0") + "s" : "GRAVITY SHIFT   READY";
            }
            if (gm != null && gm.health != null) UIFactory.SetBar(healthFill, gm.health.Health / gm.health.maxHealth);
            timerText.text = GameSession.TimeText();
            cellsText.text = "CELLS  " + GameSession.LevelCells + " / " + GameSession.CellsInLevel[GameSession.CurrentLevel];
            if (LevelManager.Instance != null) levelText.text = LevelManager.Instance.Title;

            Fade(messageText, ref messageT);
            Fade(gravityLabel, ref gravityT);
            Fade(bannerText, ref bannerT);
            if (flashT > 0f)
            {
                flashT = Mathf.Max(0f, flashT - Time.deltaTime * 3f);
                var col = flashColor; col.a = flashColor.a * flashT;
                flashImage.color = col;
            }
        }

        void Fade(Text t, ref float timer)
        {
            if (timer > 0f) timer -= Time.deltaTime;
            var c = t.color; c.a = Mathf.Clamp01(timer * 2f); t.color = c;
        }

        public void ShowMessage(string text, float seconds = 3f) { messageText.text = text; messageT = seconds; }
        public void ShowGravityLabel(GravityDirection d) { gravityLabel.text = "GRAVITY: " + d.ToString().ToUpper(); gravityT = 1.2f; }
        public void ShowBanner(string text, float seconds, Color color) { bannerText.text = text; bannerText.color = color; bannerT = seconds; }
        public void Flash(Color c) { flashColor = c; flashT = 1f; }
        public void SetPrompt(string text) { promptText.text = text; }

        public void ShowDoorStatus(GravityDoor owner, string text) { doorOwner = owner; doorText.text = text; }
        public void ClearDoorStatus(GravityDoor owner) { if (doorOwner == owner) { doorOwner = null; doorText.text = ""; } }
    }
}
