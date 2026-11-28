using System.Collections.Generic;
using UnityEngine;

namespace GravityShift
{
    // colour code: Metal normal, Glow gravity surface, Hazard red, Energy blue, Interactive yellow, Exit green
    public static class MaterialLibrary
    {
        public struct Entry
        {
            public string name; public Color color; public bool emissive;
            public Entry(string n, Color c, bool e) { name = n; color = c; emissive = e; }
        }

        public static readonly Entry[] Palette =
        {
            new Entry("Metal",       new Color(0.34f, 0.37f, 0.42f), false),
            new Entry("Wall",        new Color(0.20f, 0.23f, 0.29f), false),
            new Entry("Glow",        new Color(0.10f, 0.80f, 1.00f), true),
            new Entry("Hazard",      new Color(1.00f, 0.12f, 0.10f), true),
            new Entry("Energy",      new Color(0.20f, 0.45f, 1.00f), true),
            new Entry("Interactive", new Color(1.00f, 0.85f, 0.10f), true),
            new Entry("Exit",        new Color(0.10f, 1.00f, 0.30f), true),
            new Entry("Door",        new Color(0.60f, 0.25f, 0.90f), true),
            new Entry("Player",      new Color(0.92f, 0.93f, 0.97f), false),
            new Entry("Platform",    new Color(0.75f, 0.50f, 0.20f), false),
            new Entry("Laser",       new Color(1.00f, 0.05f, 0.05f), true),
        };

        static readonly Dictionary<string, Material> cache = new Dictionary<string, Material>();

        public static Material Get(string name)
        {
            Material m;
            if (cache.TryGetValue(name, out m) && m != null) return m;
            var cat = GameCatalog.Instance;
            if (cat != null) m = cat.FindMaterial(name);
            if (m == null)
            {
                foreach (var e in Palette)
                    if (e.name == name) { m = Create(e.name, e.color, e.emissive); break; }
            }
            if (m == null) m = Create(name, Color.magenta, false);
            cache[name] = m;
            return m;
        }

        public static void ClearCache() { cache.Clear(); }

        public static Material Particle()
        {
            Material m;
            if (cache.TryGetValue("Particle", out m) && m != null) return m;
            var cat = GameCatalog.Instance;
            if (cat != null) m = cat.particleMaterial;
            if (m == null) m = CreateParticle();
            cache["Particle"] = m;
            return m;
        }

        public static Material Create(string name, Color color, bool emissive)
        {
            Shader s = Shader.Find("Universal Render Pipeline/Lit");
            if (s == null) s = Shader.Find("Standard");
            if (s == null) s = Shader.Find("Sprites/Default");
            var m = new Material(s);
            m.name = name;
            if (m.HasProperty("_BaseColor")) m.SetColor("_BaseColor", color);
            if (m.HasProperty("_Color")) m.SetColor("_Color", color);
            if (m.HasProperty("_Smoothness")) m.SetFloat("_Smoothness", 0.35f);
            if (m.HasProperty("_Glossiness")) m.SetFloat("_Glossiness", 0.35f);
            if (emissive && m.HasProperty("_EmissionColor"))
            {
                m.EnableKeyword("_EMISSION");
                m.SetColor("_EmissionColor", color * 1.6f);
                m.globalIlluminationFlags = MaterialGlobalIlluminationFlags.RealtimeEmissive;
            }
            return m;
        }

        public static Material CreateParticle()
        {
            Shader s = Shader.Find("Universal Render Pipeline/Particles/Unlit");
            if (s == null) s = Shader.Find("Particles/Standard Unlit");
            if (s == null) s = Shader.Find("Sprites/Default");
            var m = new Material(s);
            m.name = "Particle";
            return m;
        }
    }
}
