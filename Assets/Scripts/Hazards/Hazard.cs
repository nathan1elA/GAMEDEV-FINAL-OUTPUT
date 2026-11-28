using UnityEngine;

namespace GravityShift
{
    public class Hazard : MonoBehaviour
    {
        public HazardData data;
        public bool active = true;
        float nextHit;

        void OnCollisionStay(Collision c) { TryHit(c.collider); }
        void OnTriggerStay(Collider o) { TryHit(o); }

        void TryHit(Collider other)
        {
            if (!active || data == null || Time.time < nextHit) return;
            var hp = other.GetComponent<PlayerHealth>();
            if (hp == null || hp.IsDead) return;
            nextHit = Time.time + data.cooldown;
            hp.Damage(data.damage * SettingsManager.DamageScale, data.hazardName, data.soundEffect, data.particleColor);
        }
    }
}
