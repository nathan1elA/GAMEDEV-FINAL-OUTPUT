using System;
using UnityEngine;

namespace GravityShift
{
    public class PlayerHealth : MonoBehaviour
    {
        public float maxHealth = 100f;
        public float Health { get; private set; }
        public bool IsDead { get; private set; }

        float invulnerableUntil;
        PlayerController controller;

        void Awake()
        {
            controller = GetComponent<PlayerController>();
            Health = maxHealth;
        }

        void Update()
        {
            if (IsDead) return;
            Vector3 p = transform.position;
            if (p.y < -3f || p.y > 13f || Mathf.Abs(p.x) > 8f || p.z < -3f || p.z > LevelBuilder.Length + 3f)
                Kill("Fell out of the facility");
        }

        public void Damage(float amount, string source, Sfx sound = Sfx.Damage, Color burstColor = default(Color))
        {
            if (IsDead || Time.time < invulnerableUntil) return;
            Health = Mathf.Max(0f, Health - amount);
            invulnerableUntil = Time.time + 0.4f;
            if (burstColor.a <= 0f) burstColor = new Color(1f, 0.3f, 0.2f);
            AudioManager.Play(sound);
            FX.Burst(transform.position, burstColor, 20, 3f);
            if (CameraController.Instance != null) CameraController.Instance.Shake(0.3f, 0.25f);
            if (HudController.Instance != null)
            {
                HudController.Instance.Flash(new Color(1f, 0f, 0f, 0.45f));
                HudController.Instance.ShowMessage("-" + amount.ToString("0") + " HP  (" + source + ")", 1.5f);
            }
            if (Health <= 0f) Die();
        }

        public void Kill(string source) { Damage(maxHealth * 10f, source); }

        public void Heal(float amount) { Health = Mathf.Min(maxHealth, Health + amount); }

        void Die()
        {
            IsDead = true;
            controller.Frozen = true;
            GameSession.Deaths++;
            AudioManager.Play(Sfx.Death);
            FX.Burst(transform.position, new Color(1f, 0.5f, 0.2f), 60, 6f, 0.3f, 1.2f);
            if (GameManager.Instance != null) GameManager.Instance.OnPlayerDied();
        }

        public void Respawn(Vector3 position, GravityDirection gravity)
        {
            Health = maxHealth;
            IsDead = false;
            invulnerableUntil = Time.time + 1.5f;
            GravityController.Instance.SetImmediate(gravity);
            controller.Frozen = false;
            controller.TeleportTo(position);
        }
    }
}
