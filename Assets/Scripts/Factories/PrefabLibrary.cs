using System;
using UnityEngine;

namespace GravityShift
{
    // prefab from the catalog, or the code-built version if there isn't one
    public static class PrefabLibrary
    {
        public static GameObject Spawn(Func<GameCatalog, GameObject> pick, Func<GameObject> fallback)
        {
            var cat = GameCatalog.Instance;
            GameObject prefab = cat != null ? pick(cat) : null;
            if (prefab == null) return fallback();
#if UNITY_EDITOR
            // baking in the editor: keep the link to the prefab asset, so the scene shows real prefab instances
            if (!Application.isPlaying)
            {
                var linked = UnityEditor.PrefabUtility.InstantiatePrefab(prefab) as GameObject;
                if (linked != null) return linked;
            }
#endif
            return UnityEngine.Object.Instantiate(prefab);
        }
    }
}
