using System.Collections.Generic;
using UnityEngine;

namespace GravityShift
{
    public static class FX
    {
        // bursts are fired constantly (landings, shifts, pickups), so they are pooled instead of created and destroyed
        static readonly Queue<ParticleSystem> pool = new Queue<ParticleSystem>();

        static ParticleSystem RentBurst(Vector3 position)
        {
            while (pool.Count > 0)
            {
                var pooled = pool.Dequeue();
                if (pooled == null) continue;                 // destroyed with its scene
                pooled.gameObject.SetActive(true);
                pooled.Stop(true, ParticleSystemStopBehavior.StopEmittingAndClear);
                pooled.transform.position = position;
                return pooled;
            }
            var created = Create("FX_Burst", null, position);
            created.gameObject.AddComponent<PooledBurst>();
            return created;
        }

        internal static void ReturnBurst(ParticleSystem ps)
        {
            ps.Stop(true, ParticleSystemStopBehavior.StopEmittingAndClear);
            ps.gameObject.SetActive(false);
            pool.Enqueue(ps);
        }

        static ParticleSystem Create(string name, Transform parent, Vector3 position)
        {
            var go = new GameObject(name);
            if (parent != null) go.transform.SetParent(parent, false);
            go.transform.position = position;
            var ps = go.AddComponent<ParticleSystem>();
            ps.Stop(true, ParticleSystemStopBehavior.StopEmittingAndClear); // can't edit while playing
            var creation = ps.main;
            creation.playOnAwake = false;     // pooled systems must not start by themselves when re-activated
            var r = go.GetComponent<ParticleSystemRenderer>();
            r.sharedMaterial = MaterialLibrary.Particle();
            return ps;
        }

        // uses Resources/Particles/{name} if it exists
        static GameObject SpawnAuthored(string prefabName, Vector3 position, Transform parent, Color color)
        {
            var prefab = Resources.Load<GameObject>("Particles/" + prefabName);
            if (prefab == null) return null;
            var go = Object.Instantiate(prefab, position, Quaternion.identity);
            if (parent != null) go.transform.SetParent(parent, true);
            foreach (var system in go.GetComponentsInChildren<ParticleSystem>())
            {
                var m = system.main;
                m.startColor = color;
                system.Play();
            }
            return go;
        }

        public static void Burst(Vector3 position, Color color, int count = 30, float speed = 4f, float size = 0.2f, float life = 0.8f)
        {
            var authored = SpawnAuthored("Burst", position, null, color);
            if (authored != null) { Object.Destroy(authored, life + 2f); return; }

            var ps = RentBurst(position);
            var main = ps.main;
            main.loop = false;
            main.duration = 0.5f;
            main.startLifetime = life;
            main.startSpeed = speed;
            main.startSize = size;
            main.startColor = color;
            main.simulationSpace = ParticleSystemSimulationSpace.World;
            var em = ps.emission;
            em.rateOverTime = 0f;
            em.SetBursts(new[] { new ParticleSystem.Burst(0f, (short)count) });
            var shape = ps.shape;
            shape.shapeType = ParticleSystemShapeType.Sphere;
            shape.radius = 0.25f;
            ps.Play();
            ps.GetComponent<PooledBurst>().releaseAt = Time.time + life + 1f;
        }

        public static ParticleSystem Ambient(Transform parent, Color color, float rate = 8f, float radius = 0.6f)
        {
            var authored = SpawnAuthored("Ambient", parent.position, parent, color);
            if (authored != null) return authored.GetComponentInChildren<ParticleSystem>();

            var ps = Create("FX_Ambient", parent, parent.position);
            var main = ps.main;
            main.loop = true;
            main.startLifetime = 1.6f;
            main.startSpeed = 0.25f;
            main.startSize = 0.07f;
            main.startColor = color;
            main.simulationSpace = ParticleSystemSimulationSpace.World;
            var em = ps.emission;
            em.rateOverTime = rate;
            var shape = ps.shape;
            shape.shapeType = ParticleSystemShapeType.Sphere;
            shape.radius = radius;
            ps.Play();
            return ps;
        }
    }
}
