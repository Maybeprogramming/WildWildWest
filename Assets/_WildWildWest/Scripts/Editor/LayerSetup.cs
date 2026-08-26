using UnityEditor;
using UnityEngine;

namespace WildWildWest.EditorTools
{
    /// <summary>
    /// Creates the user layers the prototype relies on for physics filtering, so
    /// generated prefabs and scenes never depend on layer numbers typed by hand.
    /// </summary>
    internal static class LayerSetup
    {
        public const string Player = "Player";
        public const string Enemy = "Enemy";
        public const string Ground = "Ground";

        private const int FirstUserLayer = 8;
        private const string TagManagerPath = "ProjectSettings/TagManager.asset";

        private static readonly string[] RequiredLayers = { Player, Enemy, Ground };

        public static void EnsureLayers()
        {
            Object[] assets = AssetDatabase.LoadAllAssetsAtPath(TagManagerPath);
            if (assets == null || assets.Length == 0)
            {
                Debug.LogError($"[LayerSetup] Could not load {TagManagerPath}.");
                return;
            }

            var tagManager = new SerializedObject(assets[0]);
            SerializedProperty layers = tagManager.FindProperty("layers");

            foreach (string layerName in RequiredLayers) EnsureLayer(layers, layerName);

            tagManager.ApplyModifiedPropertiesWithoutUndo();
            AssetDatabase.SaveAssets();
        }

        public static int LayerIndex(string layerName)
        {
            int index = LayerMask.NameToLayer(layerName);
            if (index < 0) Debug.LogError($"[LayerSetup] Layer '{layerName}' is missing. Run EnsureLayers first.");

            return index;
        }

        public static int MaskOf(params string[] layerNames)
        {
            int mask = 0;
            foreach (string layerName in layerNames)
            {
                int index = LayerIndex(layerName);
                if (index >= 0) mask |= 1 << index;
            }

            return mask;
        }

        private static void EnsureLayer(SerializedProperty layers, string layerName)
        {
            for (int i = 0; i < layers.arraySize; i++)
            {
                if (layers.GetArrayElementAtIndex(i).stringValue == layerName) return;
            }

            for (int i = FirstUserLayer; i < layers.arraySize; i++)
            {
                SerializedProperty slot = layers.GetArrayElementAtIndex(i);
                if (!string.IsNullOrEmpty(slot.stringValue)) continue;

                slot.stringValue = layerName;
                return;
            }

            Debug.LogError($"[LayerSetup] No free user layer left for '{layerName}'.");
        }
    }
}
