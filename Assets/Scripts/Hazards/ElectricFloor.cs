using UnityEngine;

namespace GravityShift
{
    // same as Hazard but flickers
    public class ElectricFloor : Hazard
    {
        Renderer rend;
        MaterialPropertyBlock block;

        void Start()
        {
            rend = GetComponent<Renderer>();
            block = new MaterialPropertyBlock();
        }

        void Update()
        {
            if (rend == null) return;
            float flicker = 0.55f + 0.45f * Mathf.Sin(Time.time * 9f + transform.position.z * 0.7f) * Mathf.Sin(Time.time * 4.3f);
            rend.GetPropertyBlock(block);
            block.SetColor("_EmissionColor", new Color(1f, 0.12f, 0.1f) * (1.6f * flicker));
            rend.SetPropertyBlock(block);
        }
    }
}
