using UnityEngine;

namespace GravityShift
{
    public class LevelManager : MonoBehaviour
    {
        public static LevelManager Instance { get; private set; }

        public int level = 1;
        public LevelData Data { get; private set; }

        void Awake() { Instance = this; }

        public void Init(int levelNumber)
        {
            level = levelNumber;
            Data = LevelData.Get(levelNumber);
        }

        public string Title
        {
            get { return Data != null ? "LEVEL " + level + " / " + GameSession.LevelCount + "   " + Data.levelName.ToUpper() : ""; }
        }
    }
}
