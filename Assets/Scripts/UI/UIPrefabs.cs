using UnityEngine;

namespace GravityShift
{
    // UI is authored as prefabs in Assets/Resources/UI (made by Gravity Shift > Bake UI Prefabs, then edited by hand).
    // Load returns null when the prefab does not exist yet, and the caller falls back to building the UI in code.
    public static class UIPrefabs
    {
        public static T Load<T>(string prefabName, Transform parent) where T : Component
        {
            var prefab = Resources.Load<GameObject>("UI/" + prefabName);
            if (prefab == null) return null;
            var go = Object.Instantiate(prefab, parent);
            go.name = prefabName;
            UIFactory.EnsureEventSystem();
            return go.GetComponent<T>();
        }
    }
}
