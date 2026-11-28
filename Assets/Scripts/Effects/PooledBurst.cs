using UnityEngine;

namespace GravityShift
{
    // Hands a burst effect back to the FX pool once it has finished playing.
    public class PooledBurst : MonoBehaviour
    {
        public float releaseAt;

        void Update()
        {
            if (Time.time >= releaseAt) FX.ReturnBurst(GetComponent<ParticleSystem>());
        }
    }
}
