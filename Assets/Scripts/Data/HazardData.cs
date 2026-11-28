using UnityEngine;

namespace GravityShift
{
    [CreateAssetMenu(fileName = "HazardData", menuName = "Gravity Shift/Hazard Data")]
    public class HazardData : ScriptableObject
    {
        public string hazardName = "Hazard";
        public float damage = 15f;
        public float cooldown = 0.8f;
        [Tooltip("Sound played when this hazard hurts the player")]
        public Sfx soundEffect = Sfx.Damage;
        [Tooltip("Colour of the particle burst when this hazard hurts the player")]
        public Color particleColor = new Color(1f, 0.3f, 0.2f);

        // falls back to an in-memory copy without a catalog
        public static HazardData Get(string key, string displayName, float damage, float cooldown, Sfx sound, Color color)
        {
            HazardData d = null;
            var cat = GameCatalog.Instance;
            if (cat != null) d = cat.FindHazard(key);
            if (d == null)
            {
                d = CreateInstance<HazardData>();
                d.name = key;
                d.hazardName = displayName; d.damage = damage; d.cooldown = cooldown;
                d.soundEffect = sound; d.particleColor = color;
            }
            return d;
        }
    }
}
