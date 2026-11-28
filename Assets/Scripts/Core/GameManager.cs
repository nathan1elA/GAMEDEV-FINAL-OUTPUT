using System.Collections;
using UnityEngine;

namespace GravityShift
{
    public class GameManager : MonoBehaviour
    {
        public static GameManager Instance { get; private set; }

        public static bool InputEnabled
        {
            get { return Instance == null || (!Instance.IsPaused && !Instance.IsGameOver && !Instance.IsCompleted); }
        }

        public PlayerController player;
        public PlayerHealth health;
        public PauseManager pause;
        public int level = 1;

        public bool IsPaused { get; private set; }
        public bool IsGameOver { get; private set; }
        public bool IsCompleted { get; private set; }

        Vector3 checkpointPosition;
        GravityDirection checkpointGravity = GravityDirection.Down;

        void Awake() { Instance = this; }

        void Start()
        {
            if (player != null) checkpointPosition = player.transform.position;
            ApplyCursor();
            LevelData data = LevelData.Get(level);
            if (HudController.Instance != null)
                HudController.Instance.ShowBanner("LEVEL " + level + "\n" + data.levelName.ToUpper(), 3.5f, UIFactory.Cyan);
        }

        void Update()
        {
            if (!IsPaused && !IsGameOver && !IsCompleted) GameSession.ElapsedTime += Time.deltaTime;
            if (!IsGameOver && !IsCompleted && GameInput.Pressed(GameKey.Pause)) SetPaused(!IsPaused);
            ApplyCursor();
        }

        void ApplyCursor()
        {
            bool locked = InputEnabled;
            Cursor.lockState = locked ? CursorLockMode.Locked : CursorLockMode.None;
            Cursor.visible = !locked;
        }

        public void SetPaused(bool value)
        {
            IsPaused = value;
            Time.timeScale = value ? 0f : 1f;
            if (pause != null) pause.SetPaused(value);
        }

        public void SetCheckpoint(Vector3 position, GravityDirection gravity)
        {
            checkpointPosition = position;
            checkpointGravity = gravity;
        }

        public void OnPlayerDied()
        {
            IsGameOver = true;
            if (pause != null) pause.ShowGameOver(true);
        }

        public void RespawnFromCheckpoint()
        {
            IsGameOver = false;
            if (pause != null) pause.ShowGameOver(false);
            health.Respawn(checkpointPosition, checkpointGravity);
        }

        public void CompleteLevel()
        {
            if (IsCompleted) return;
            IsCompleted = true;
            AudioManager.Play(Sfx.Complete);
            AudioManager.SetAlarm(false);

            LevelData data = LevelData.Get(level);
            float levelTime = GameSession.LevelTime;
            int stars = GameSession.FinishLevel(level, data.parTime);
            bool last = level >= GameSession.LevelCount;

            if (last)
            {
                float pct = health != null ? health.Health / health.maxHealth : 1f;
                GameSession.CalculateResults(pct);
                if (HudController.Instance != null) HudController.Instance.ShowBanner("MISSION COMPLETE", 3f, UIFactory.Gold);
            }
            else if (HudController.Instance != null)
            {
                HudController.Instance.ShowBanner("LEVEL " + level + " COMPLETE\nSTARS " + stars + " / 3     TIME " + GameSession.FormatTime(levelTime),
                    3f, UIFactory.Gold);
            }
            StartCoroutine(LoadNext(last));
        }

        IEnumerator LoadNext(bool last)
        {
            yield return new WaitForSecondsRealtime(2.5f);
            if (last) SceneUtil.Load(SceneUtil.Ending);
            else SceneUtil.LoadLevel(level + 1);
        }
    }
}
