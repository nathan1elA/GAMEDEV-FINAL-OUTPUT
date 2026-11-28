using UnityEngine;
using UnityEngine.UI;

namespace GravityShift
{
    // The results screen. Layout lives in Resources/UI/EndingUI.prefab; Populate fills in the run's numbers.
    public class EndingView : MonoBehaviour
    {
        public Text statsText, rankText, scoreText;
        public Text[] levelLabels;          // one per level
        public Image[] starImages;          // 3 stars per level, 2 squares per star, in level order
        public Button playAgainButton, mainMenuButton;

        bool bound;

        void Awake() { Bind(); }

        public void Bind()
        {
            if (bound || playAgainButton == null || statsText == null) return;
            bound = true;
            playAgainButton.onClick.AddListener(() => { GameSession.Reset(); SceneUtil.LoadLevel(1); });
            mainMenuButton.onClick.AddListener(() => SceneUtil.Load(SceneUtil.MainMenu));
            Populate();
        }

        void Populate()
        {
            statsText.text =
                "TIME             " + GameSession.TimeText() + "\n" +
                "GRAVITY SHIFTS   " + GameSession.GravityShifts + "\n" +
                "GRAVITY SURFS    " + GameSession.Surfs + "\n" +
                "COLLECTIBLES     " + GameSession.CellsCollected + " / " + GameSession.TotalCells + "\n" +
                "DEATHS           " + GameSession.Deaths + "\n\n" +
                "TIME BONUS       +" + GameSession.TimeBonus + "\n" +
                "CELL BONUS       +" + GameSession.CellBonus + "\n" +
                "SURF BONUS       +" + GameSession.SurfBonus + "\n" +
                "HEALTH BONUS     +" + GameSession.HealthBonus + "\n" +
                "DEATH PENALTY    -" + GameSession.DeathPenalty + "\n" +
                "SHIFT PENALTY    -" + GameSession.ShiftPenalty;
            rankText.text = GameSession.Rank;
            scoreText.text = "SCORE  " + GameSession.Score + (GameSession.NewHighScore ? "   NEW HIGH SCORE!" : "   (BEST " + GameSession.HighScore + ")")
                + "     STARS  " + GameSession.TotalStars + " / " + (GameSession.LevelCount * 3);

            for (int level = 1; level <= GameSession.LevelCount; level++)
            {
                levelLabels[level - 1].text = "LEVEL " + level + "   " + GameSession.FormatTime(GameSession.LevelTimes[level]);
                for (int k = 0; k < 3; k++)
                {
                    Color col = k < GameSession.LevelStars[level] ? UIFactory.StarOn : UIFactory.StarOff;
                    int first = ((level - 1) * 3 + k) * 2;
                    starImages[first].color = col;
                    starImages[first + 1].color = col;
                }
            }
        }

        public static EndingView Load()
        {
            var view = UIPrefabs.Load<EndingView>("EndingUI", null);
            return view != null ? view : Build(true);
        }

        // code-built version, used by the baker and as the fallback when no prefab exists
        public static EndingView Build(bool runtime)
        {
            Canvas canvas = UIFactory.CreateCanvas("EndingUI", 0, runtime);
            Transform c = canvas.transform;
            var view = canvas.gameObject.AddComponent<EndingView>();

            UIFactory.FullScreen(c, "Background", new Color(0.03f, 0.06f, 0.09f, 1f)).raycastTarget = false;
            UIFactory.Label(c, "MISSION COMPLETE", 90, new Vector2(0.5f, 1), new Vector2(0, -60), new Vector2(1500, 120), TextAnchor.MiddleCenter, UIFactory.Gold, FontStyle.Bold);

            view.statsText = UIFactory.Label(c, "", 28, new Vector2(0.5f, 0.5f), new Vector2(-250, 90), new Vector2(700, 440), TextAnchor.MiddleLeft, Color.white);
            UIFactory.Label(c, "RANK", 36, new Vector2(0.5f, 0.5f), new Vector2(380, 230), new Vector2(300, 50), TextAnchor.MiddleCenter, UIFactory.Cyan, FontStyle.Bold);
            view.rankText = UIFactory.Label(c, "-", 200, new Vector2(0.5f, 0.5f), new Vector2(380, 90), new Vector2(300, 240), TextAnchor.MiddleCenter, new Color(1f, 0.85f, 0.2f), FontStyle.Bold);

            // three-star rating of every level
            view.levelLabels = new Text[GameSession.LevelCount];
            view.starImages = new Image[GameSession.LevelCount * 6];
            for (int level = 1; level <= GameSession.LevelCount; level++)
            {
                float x = (level - 3) * 340f;
                view.levelLabels[level - 1] = UIFactory.Label(c, "LEVEL " + level, 22,
                    new Vector2(0.5f, 0f), new Vector2(x, 372), new Vector2(330, 30), TextAnchor.MiddleCenter, new Color(1, 1, 1, 0.8f));
                for (int k = 0; k < 3; k++)
                {
                    Image[] squares = UIFactory.Star(c, new Vector2(0.5f, 0f), new Vector2(x + (k - 1) * 48f, 340f), 40f, false);
                    int first = ((level - 1) * 3 + k) * 2;
                    view.starImages[first] = squares[0];
                    view.starImages[first + 1] = squares[1];
                }
            }

            view.scoreText = UIFactory.Label(c, "", 44, new Vector2(0.5f, 0), new Vector2(0, 240), new Vector2(1600, 70), TextAnchor.MiddleCenter, new Color(1f, 0.85f, 0.2f), FontStyle.Bold);
            view.playAgainButton = UIFactory.MakeButton(c, "PLAY AGAIN", new Vector2(0.5f, 0), new Vector2(-230, 100), new Vector2(400, 90), null);
            view.mainMenuButton = UIFactory.MakeButton(c, "MAIN MENU", new Vector2(0.5f, 0), new Vector2(230, 100), new Vector2(400, 90), null);
            if (runtime) view.Bind();
            return view;
        }
    }
}
