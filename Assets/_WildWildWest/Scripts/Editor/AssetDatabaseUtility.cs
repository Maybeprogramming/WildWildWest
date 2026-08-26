using System;
using System.IO;
using UnityEditor;
using UnityEngine;
using Object = UnityEngine.Object;

namespace WildWildWest.EditorTools
{
    /// <summary>
    /// Thin helpers over <see cref="AssetDatabase"/> used by the prototype generators.
    /// </summary>
    internal static class AssetDatabaseUtility
    {
        /// <summary>
        /// Creates every missing folder along an "Assets/a/b/c" path.
        /// </summary>
        public static void EnsureFolder(string assetFolderPath)
        {
            if (string.IsNullOrWhiteSpace(assetFolderPath))
                throw new ArgumentException("Folder path must not be empty.", nameof(assetFolderPath));

            if (AssetDatabase.IsValidFolder(assetFolderPath)) return;

            string[] segments = assetFolderPath.Split('/');
            if (segments.Length == 0 || segments[0] != "Assets")
                throw new ArgumentException($"Folder path must start with 'Assets': {assetFolderPath}", nameof(assetFolderPath));

            string current = segments[0];
            for (int i = 1; i < segments.Length; i++)
            {
                string next = current + "/" + segments[i];
                if (!AssetDatabase.IsValidFolder(next)) AssetDatabase.CreateFolder(current, segments[i]);
                current = next;
            }
        }

        /// <summary>
        /// Loads the asset at <paramref name="assetPath"/>, creating it from
        /// <paramref name="factory"/> when it does not exist yet. Existing assets are
        /// never replaced, so manual tweaks and clip assignments survive regeneration.
        /// </summary>
        public static T LoadOrCreate<T>(string assetPath, Func<T> factory) where T : Object
        {
            if (factory == null) throw new ArgumentNullException(nameof(factory));

            T existing = AssetDatabase.LoadAssetAtPath<T>(assetPath);
            if (existing != null) return existing;

            EnsureFolder(Path.GetDirectoryName(assetPath)!.Replace('\\', '/'));

            T created = factory();
            if (created == null)
            {
                Debug.LogError($"[AssetDatabaseUtility] Factory returned null for '{assetPath}'.");
                return null;
            }

            AssetDatabase.CreateAsset(created, assetPath);
            return created;
        }
    }
}
