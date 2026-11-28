using UnityEngine;

namespace GravityShift
{
    public class GravityCell : MonoBehaviour
    {
        public float energy = 25f;
        Vector3 basePos;
        float phase;

        void Start()
        {
            basePos = transform.position;
            phase = Random.value * 6f;
            FX.Ambient(transform, new Color(0.3f, 0.6f, 1f), 6f, 0.5f);
        }

        void Update()
        {
            transform.Rotate(40f * Time.deltaTime, 70f * Time.deltaTime, 0f);
            transform.position = basePos + Vector3.up * Mathf.Sin(Time.time * 2f + phase) * 0.12f;
        }

        void OnTriggerEnter(Collider other)
        {
            if (other.GetComponent<PlayerController>() == null) return;
            GravityController.Instance.AddEnergy(energy);
            GameSession.CellsCollected++;
            AudioManager.Play(Sfx.Collect);
            FX.Burst(transform.position, new Color(0.3f, 0.7f, 1f), 30, 4f);
            if (HudController.Instance != null) HudController.Instance.ShowMessage("GRAVITY CELL  +" + energy.ToString("0") + " ENERGY", 1.5f);
            Destroy(gameObject);
        }
    }
}
