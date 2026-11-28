using UnityEngine;

namespace GravityShift
{
    // tags and layers used by the game. Registered by ProjectTagSetup (Gravity Shift > Register Tags and Layers)
    public static class GameTags
    {
        public const string Player = "Player";           // built-in Unity tag
        public const string Platform = "Platform";
        public const string Hazard = "Hazard";
        public const string Interactable = "Interactable";
        public const string Door = "Door";
        public const string Collectible = "Collectible";
        public const string Checkpoint = "Checkpoint";
        public const string Exit = "Exit";

        public static readonly string[] CustomTags = { Platform, Hazard, Interactable, Door, Collectible, Checkpoint, Exit };

        // first free user layers, 8+
        public static readonly string[] CustomLayers = { "Player", "Platform", "Hazard", "Interactable" };

        public static void Apply(GameObject go, string tag, string layer)
        {
            if (go == null) return;
            if (!string.IsNullOrEmpty(tag))
            {
                try { go.tag = tag; }
                catch (UnityException) { /* tag not registered yet: harmless, the editor script registers it */ }
            }
            if (!string.IsNullOrEmpty(layer))
            {
                int index = LayerMask.NameToLayer(layer);
                if (index >= 0) SetLayerRecursive(go.transform, index);
            }
        }

        // only Player/Platform/Hazard/Interactable get a layer
        public static void Apply(GameObject go, string role)
        {
            bool hasLayer = role == Player || role == Platform || role == Hazard || role == Interactable;
            Apply(go, role, hasLayer ? role : null);
        }

        static void SetLayerRecursive(Transform t, int layer)
        {
            t.gameObject.layer = layer;
            for (int i = 0; i < t.childCount; i++) SetLayerRecursive(t.GetChild(i), layer);
        }
    }
}
