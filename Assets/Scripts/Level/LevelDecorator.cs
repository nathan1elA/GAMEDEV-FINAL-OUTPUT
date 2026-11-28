using UnityEngine;

namespace GravityShift
{
    // Dresses a finished level with the generated models: frames, corner pipes, wall vents and crystal cells.
    // Everything is purely visual (no colliders) and is skipped wherever it would overlap level geometry.
    // Runs in Start so all level colliders already exist when the overlap checks are made.
    public class LevelDecorator : MonoBehaviour
    {
        int level;
        Transform levelRoot;
        LevelTheme theme;
        System.Random rng;

        public static LevelDecorator Create(int levelNumber, Transform root)
        {
            var go = new GameObject("LevelDecorator");
            var d = go.AddComponent<LevelDecorator>();
            d.level = levelNumber;
            d.levelRoot = root;
            return d;
        }

        void Start()
        {
            theme = LevelTheme.Get(level);
            rng = new System.Random(level * 7919);
            Physics.SyncTransforms();

            float length = LevelBuilder.Length;
            Transform decor = new GameObject("Decor").transform;
            decor.SetParent(levelRoot != null ? levelRoot : transform, false);

            PlaceFrames(decor, length);
            PlacePipes(decor, length);
            PlaceVents(decor, length);
            ReplaceCells();
        }

        bool Free(Vector3 center, Vector3 halfExtents)
        {
            return !Physics.CheckBox(center, halfExtents, Quaternion.identity, ~0, QueryTriggerInteraction.Ignore);
        }

        GameObject Spawn(string model, Transform parent, Vector3 pos, Quaternion rot)
        {
            var go = ModelLibrary.Spawn(model, parent);
            if (go == null) return null;
            go.transform.position = pos;
            go.transform.rotation = rot;
            foreach (var r in go.GetComponentsInChildren<Renderer>())
            {
                if (r.gameObject.name.StartsWith("Glow")) ThemeController.SetColor(r, theme.accent, true);
                else
                {
                    var tinted = r.sharedMaterial;
                    if (tinted != null && (tinted.name == "Wall" || tinted.name == "Metal"))
                    {
                        Color c = tinted.HasProperty("_BaseColor") ? tinted.GetColor("_BaseColor") : Color.gray;
                        ThemeController.SetColor(r, new Color(c.r * theme.wallTint.r, c.g * theme.wallTint.g, c.b * theme.wallTint.b, 1f), false);
                    }
                }
                r.shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.Off;
            }
            return go;
        }

        // cross-section frames every 6 m
        void PlaceFrames(Transform parent, float length)
        {
            for (float z = 3f; z < length - 1f; z += 6f)
            {
                var center = new Vector3(0f, 5f, z);
                if (!Free(center, new Vector3(4.6f, 4.6f, 0.35f))) continue;
                Spawn("RingFrame", parent, center, Quaternion.identity);
            }
        }

        // 2.5 m pipe segments in the corners of the tube
        void PlacePipes(Transform parent, float length)
        {
            float[] xs = { -4.65f, 4.65f };
            float[] ys = { 0.35f, 9.65f };
            foreach (float x in xs)
                foreach (float y in ys)
                {
                    if (rng.NextDouble() < 0.35) continue;       // not every corner gets a pipe
                    for (float z = 0f; z < length - 2.5f; z += 2.5f)
                    {
                        var center = new Vector3(x, y, z + 1.25f);
                        if (!Free(center, new Vector3(0.22f, 0.22f, 1.2f))) continue;
                        Spawn("Pipe", parent, center, Quaternion.identity);
                    }
                }
        }

        // vent panels flush with the side walls
        void PlaceVents(Transform parent, float length)
        {
            bool left = true;
            for (float z = 7f; z < length - 3f; z += 9f)
            {
                float y = 3f + (float)rng.NextDouble() * 4f;
                float x = left ? -4.95f : 4.95f;
                var center = new Vector3(x, y, z);
                if (Free(center + new Vector3(left ? 0.12f : -0.12f, 0f, 0f), new Vector3(0.15f, 0.9f, 0.9f)))
                    Spawn("Vent", parent, center, Quaternion.Euler(0f, left ? 90f : -90f, 0f));
                left = !left;
            }
        }

        // collectibles get a crystal model instead of the cube
        void ReplaceCells()
        {
            if (levelRoot == null) return;
            foreach (var cell in levelRoot.GetComponentsInChildren<GravityCell>())
            {
                var mr = cell.GetComponent<MeshRenderer>();
                var crystal = ModelLibrary.Spawn("Crystal", cell.transform);
                if (crystal == null) continue;
                if (mr != null) mr.enabled = false;
                crystal.transform.localScale = Vector3.one * 1.6f;
            }
        }
    }
}
