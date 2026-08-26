using System;
using System.IO;
using System.Linq;
using TMPro;
using UnityEditor;
using UnityEngine;

namespace WildWildWest.EditorTools
{
    /// <summary>
    /// TextMeshPro needs its essential resources imported once per project before any
    /// text can be created. Generators call this so a fresh clone builds correctly,
    /// and fall back to a label-free HUD if the import is unavailable.
    /// </summary>
    internal static class TextMeshProSetup
    {
        private const string SettingsResourceName = "TMP Settings";

        public static bool IsReady
        {
            get
            {
                // Reading TMP_Settings.defaultFontAsset throws while the settings
                // asset is missing, so probe the resource itself first.
                var settings = Resources.Load<TMP_Settings>(SettingsResourceName);
                return settings != null && TMP_Settings.defaultFontAsset != null;
            }
        }

        public static bool EnsureEssentials()
        {
            if (IsReady) return true;

            try
            {
                string packagePath = FindEssentialResourcesPackage();
                if (packagePath != null)
                {
                    AssetDatabase.ImportPackage(packagePath, interactive: false);
                    AssetDatabase.Refresh();
                }
                else
                {
                    TMP_PackageResourceImporter.ImportResources(true, false, false);
                    AssetDatabase.Refresh();
                }
            }
            catch (Exception exception)
            {
                Debug.LogWarning($"[TextMeshProSetup] Automatic TMP import failed: {exception.Message}");
            }

            if (IsReady) return true;

            Debug.LogWarning(
                "[TextMeshProSetup] TMP essentials are missing, so HUD labels were skipped. " +
                "Import them via Window > TextMeshPro > Import TMP Essential Resources, " +
                "then run Tools > Wild Wild West > Build Arena Scene again.");

            return false;
        }

        /// <summary>
        /// The importer TextMeshPro ships with is interactive, so in batch mode the
        /// package is located in the package cache and imported directly.
        /// </summary>
        private static string FindEssentialResourcesPackage()
        {
            const string cacheRoot = "Library/PackageCache";
            if (!Directory.Exists(cacheRoot)) return null;

            return Directory
                .EnumerateDirectories(cacheRoot, "com.unity.ugui@*")
                .Select(directory => Path.Combine(directory, "Package Resources", "TMP Essential Resources.unitypackage"))
                .FirstOrDefault(File.Exists);
        }
    }
}
