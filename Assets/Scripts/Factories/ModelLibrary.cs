using UnityEngine;

namespace GravityShift
{
    // Loads Resources/Models/<name>. Every part of a model gets the material named by its prefix
    // (Player_torso -> Player, Glow_visor -> Glow, Metal_pack -> Metal), so models never carry their own materials.
    public static class ModelLibrary
    {
        public static GameObject Spawn(string modelName, Transform parent)
        {
            var prefab = Resources.Load<GameObject>("Models/" + modelName);
            if (prefab == null) return null;
            var go = Object.Instantiate(prefab, parent);
            go.name = modelName;
            go.transform.localPosition = Vector3.zero;
            go.transform.localRotation = Quaternion.identity;
            go.transform.localScale = Vector3.one;
            ApplyMaterials(go);
            return go;
        }

        public static void ApplyMaterials(GameObject go)
        {
            foreach (var r in go.GetComponentsInChildren<Renderer>())
            {
                string n = r.gameObject.name;
                int cut = n.IndexOf('_');
                string key = cut > 0 ? n.Substring(0, cut) : "Metal";
                r.sharedMaterial = MaterialLibrary.Get(key);
            }
        }
    }
}
