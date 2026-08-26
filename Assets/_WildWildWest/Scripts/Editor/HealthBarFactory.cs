using TMPro;
using UnityEditor;
using UnityEngine;
using UnityEngine.UI;
using WildWildWest.Core.Combat;
using WildWildWest.UI.Hud;

namespace WildWildWest.EditorTools
{
    /// <summary>
    /// Builds the shared health-bar hierarchy used by the HUD and by world-space
    /// enemy bars. Runtime behaviour lives in <see cref="HealthBarView"/>; this
    /// only lays out the placeholders.
    /// </summary>
    internal static class HealthBarFactory
    {
        public static HealthBarView CreateScreen(Transform parent, string name, bool includeLabel) =>
            Create(parent, name, includeLabel, worldSpace: false, localPosition: Vector3.zero, worldScale: 1f);

        public static HealthBarView CreateWorld(Transform parent, string name, bool includeLabel, Vector3 localPosition)
        {
            HealthBarView view = Create(parent, name, includeLabel, worldSpace: true, localPosition, worldScale: 0.01f);
            view.gameObject.AddComponent<Billboard>();
            return view;
        }

        private static HealthBarView Create(
            Transform parent,
            string name,
            bool includeLabel,
            bool worldSpace,
            Vector3 localPosition,
            float worldScale)
        {
            var root = new GameObject(name, typeof(RectTransform));
            root.transform.SetParent(parent, worldPositionStays: false);
            root.transform.localPosition = localPosition;
            root.transform.localScale = Vector3.one * worldScale;

            RectTransform rootRect = root.GetComponent<RectTransform>();
            rootRect.sizeDelta = HealthBarStyle.Hud().Size;

            if (worldSpace)
            {
                var canvas = root.AddComponent<Canvas>();
                canvas.renderMode = RenderMode.WorldSpace;
            }

            Image background = CreateStretchedImage("Background", root.transform, Color.black);
            Image fillImage = CreateLeftFill("Fill", root.transform, Color.red);
            TMP_Text label = includeLabel
                ? CreateCenteredLabel(root.transform)
                : null;

            var view = root.AddComponent<HealthBarView>();
            using (var writer = new SerializedFieldWriter(view))
            {
                writer
                    .Reference("rootRect", rootRect)
                    .Reference("fill", fillImage.rectTransform)
                    .Reference("fillImage", fillImage)
                    .Reference("backgroundImage", background)
                    .Reference("label", label)
                    .Style("style", HealthBarStyle.Hud());
            }

            return view;
        }

        private static Image CreateStretchedImage(string name, Transform parent, Color color)
        {
            var instance = new GameObject(name, typeof(RectTransform));
            instance.transform.SetParent(parent, worldPositionStays: false);

            var rect = instance.GetComponent<RectTransform>();
            rect.anchorMin = Vector2.zero;
            rect.anchorMax = Vector2.one;
            rect.offsetMin = Vector2.zero;
            rect.offsetMax = Vector2.zero;

            var image = instance.AddComponent<Image>();
            image.sprite = BuiltinUiSprite();
            image.color = color;
            image.raycastTarget = false;

            return image;
        }

        /// <summary>
        /// Left-anchored fill whose width is driven at runtime. Stretching it to the
        /// parent and using Image.Type.Filled is what made the boss bar look stuck.
        /// </summary>
        private static Image CreateLeftFill(string name, Transform parent, Color color)
        {
            var instance = new GameObject(name, typeof(RectTransform));
            instance.transform.SetParent(parent, worldPositionStays: false);

            var rect = instance.GetComponent<RectTransform>();
            rect.anchorMin = new Vector2(0f, 0f);
            rect.anchorMax = new Vector2(0f, 1f);
            rect.pivot = new Vector2(0f, 0.5f);
            rect.anchoredPosition = Vector2.zero;
            rect.sizeDelta = new Vector2(100f, 0f);

            var image = instance.AddComponent<Image>();
            image.sprite = BuiltinUiSprite();
            image.color = color;
            image.raycastTarget = false;

            return image;
        }

        private static TMP_Text CreateCenteredLabel(Transform parent)
        {
            var instance = new GameObject("Label", typeof(RectTransform));
            instance.transform.SetParent(parent, worldPositionStays: false);

            var rect = instance.GetComponent<RectTransform>();
            rect.anchorMin = Vector2.zero;
            rect.anchorMax = Vector2.one;
            rect.offsetMin = Vector2.zero;
            rect.offsetMax = Vector2.zero;

            var label = instance.AddComponent<TextMeshProUGUI>();
            label.alignment = TextAlignmentOptions.Center;
            label.color = Color.white;
            label.raycastTarget = false;
            label.text = string.Empty;
            label.enableAutoSizing = false;

            return label;
        }

        private static Sprite BuiltinUiSprite() =>
            AssetDatabase.GetBuiltinExtraResource<Sprite>("UI/Skin/Background.psd");
    }
}
