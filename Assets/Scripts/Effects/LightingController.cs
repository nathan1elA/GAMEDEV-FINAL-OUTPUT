using System.Collections.Generic;
using UnityEngine;

namespace GravityShift
{
    // pulse on every shift, red flashing during the escape
    public class LightingController : MonoBehaviour
    {
        public static LightingController Instance { get; private set; }

        List<Light> lights = new List<Light>();
        List<float> baseIntensity = new List<float>();
        List<Color> baseColor = new List<Color>();
        float pulse, clock;
        bool emergency;

        void Awake() { Instance = this; }

        public void Init(List<Light> list)
        {
            lights = list;
            foreach (var l in lights) { baseIntensity.Add(l.intensity); baseColor.Add(l.color); }
        }

        public void Pulse() { pulse = 1f; }
        public void SetEmergency(bool on) { emergency = on; }
        public bool Emergency { get { return emergency; } }

        void Update()
        {
            clock += Time.deltaTime;
            pulse = Mathf.MoveTowards(pulse, 0f, Time.deltaTime * 2.5f);
            for (int i = 0; i < lights.Count; i++)
            {
                if (lights[i] == null) continue;
                float mult = 1f + pulse * 1.5f;
                Color c = baseColor[i];
                if (emergency)
                {
                    float f = 0.5f + 0.5f * Mathf.Sin(clock * 6f);
                    c = Color.Lerp(baseColor[i], new Color(1f, 0.1f, 0.1f), 0.85f);
                    mult *= 0.4f + 0.9f * f;
                }
                lights[i].color = c;
                lights[i].intensity = baseIntensity[i] * mult;
            }
        }
    }
}
