using TMPro;
using UnityEngine;
using UnityEngine.UI;
using WildWildWest.Core.Combat;
using WildWildWest.UI.Hud;
using WildWildWest.UI.Screens;

namespace WildWildWest.EditorTools
{
    /// <summary>
    /// Builds the placeholder HUD from plain UI images and TextMeshPro labels. The
    /// layout and wiring are final; only the sprites need replacing later.
    /// </summary>
    internal static class HudBuilder
    {
        private static readonly Vector2 ReferenceResolution = new Vector2(1920f, 1080f);
        private static readonly Color CrosshairColor = new Color(1f, 1f, 1f, 0.85f);

        public static HudBuildResult Build(Transform parent)
        {
            bool hasText = TextMeshProSetup.EnsureEssentials();

            GameObject canvasObject = CreateUIObject("HUD", parent);
            var canvas = canvasObject.AddComponent<Canvas>();
            canvas.renderMode = RenderMode.ScreenSpaceOverlay;

            var scaler = canvasObject.AddComponent<CanvasScaler>();
            scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
            scaler.referenceResolution = ReferenceResolution;
            scaler.matchWidthOrHeight = 0.5f;

            canvasObject.AddComponent<GraphicRaycaster>();

            BuildCrosshair(canvasObject.transform);
            HealthBarView healthBar = BuildHealthBar(canvasObject.transform, hasText);
            WeaponHudView weaponHud = BuildWeaponLabel(canvasObject.transform, hasText);
            WaveHudView waveHud = BuildWaveLabels(canvasObject.transform, hasText);
            EndScreenView victory = EndScreenBuilder.Build(
                canvasObject.transform,
                "Victory",
                "VICTORY",
                new Color(0.55f, 0.85f, 0.45f),
                hasText);
            EndScreenView defeat = EndScreenBuilder.Build(
                canvasObject.transform,
                "Defeat",
                "DEFEAT",
                new Color(0.9f, 0.28f, 0.22f),
                hasText);

            var hudRoot = canvasObject.AddComponent<HudRoot>();
            using (var writer = new SerializedFieldWriter(hudRoot))
            {
                writer
                    .Reference("healthBar", healthBar)
                    .Reference("weaponHud", weaponHud)
                    .Reference("waveHud", waveHud);
            }

            return new HudBuildResult(hudRoot, victory, defeat);
        }

        private static void BuildCrosshair(Transform parent)
        {
            GameObject crosshair = CreateUIObject("Crosshair", parent);
            Stretch(crosshair, Vector2.one * 0.5f, Vector2.zero, new Vector2(32f, 32f));

            CreateBar(crosshair.transform, "Horizontal", new Vector2(20f, 2f), CrosshairColor);
            CreateBar(crosshair.transform, "Vertical", new Vector2(2f, 20f), CrosshairColor);
        }

        private static HealthBarView BuildHealthBar(Transform parent, bool hasText)
        {
            HealthBarView view = HealthBarFactory.CreateScreen(parent, "HealthBar", includeLabel: hasText);

            var rect = view.GetComponent<RectTransform>();
            rect.anchorMin = new Vector2(0f, 0f);
            rect.anchorMax = new Vector2(0f, 0f);
            rect.pivot = new Vector2(0f, 0f);
            rect.anchoredPosition = new Vector2(48f, 48f);

            using (var writer = new SerializedFieldWriter(view))
                writer.Style("style", HealthBarStyle.Hud());

            view.ApplyStyle(HealthBarStyle.Hud());
            return view;
        }

        private static WeaponHudView BuildWeaponLabel(Transform parent, bool hasText)
        {
            GameObject holder = CreateUIObject("WeaponHud", parent);
            var rect = holder.GetComponent<RectTransform>();
            rect.anchorMin = new Vector2(1f, 0f);
            rect.anchorMax = new Vector2(1f, 0f);
            rect.pivot = new Vector2(1f, 0f);
            rect.anchoredPosition = new Vector2(-48f, 48f);
            rect.sizeDelta = new Vector2(360f, 40f);

            TMP_Text label = hasText ? CreateLabel(holder.transform, "Label", 28f, TextAlignmentOptions.Right) : null;
            if (label != null) StretchToParent(label.gameObject);

            var view = holder.AddComponent<WeaponHudView>();
            using (var writer = new SerializedFieldWriter(view)) writer.Reference("label", label);

            return view;
        }

        private static WaveHudView BuildWaveLabels(Transform parent, bool hasText)
        {
            GameObject holder = CreateUIObject("WaveHud", parent);
            var rect = holder.GetComponent<RectTransform>();
            rect.anchorMin = new Vector2(0.5f, 1f);
            rect.anchorMax = new Vector2(0.5f, 1f);
            rect.pivot = new Vector2(0.5f, 1f);
            rect.anchoredPosition = new Vector2(0f, -36f);
            rect.sizeDelta = new Vector2(560f, 84f);

            TMP_Text waveLabel = null;
            TMP_Text enemiesLabel = null;

            if (hasText)
            {
                waveLabel = CreateLabel(holder.transform, "WaveLabel", 34f, TextAlignmentOptions.Center);
                Place(waveLabel.gameObject, new Vector2(0f, 0f), new Vector2(560f, 44f));

                enemiesLabel = CreateLabel(holder.transform, "EnemiesLabel", 24f, TextAlignmentOptions.Center);
                enemiesLabel.color = new Color(0.92f, 0.78f, 0.42f);
                Place(enemiesLabel.gameObject, new Vector2(0f, -44f), new Vector2(560f, 34f));
            }

            var view = holder.AddComponent<WaveHudView>();
            using (var writer = new SerializedFieldWriter(view))
            {
                writer.Reference("waveLabel", waveLabel).Reference("enemiesLabel", enemiesLabel);
            }

            return view;
        }

        private static TMP_Text CreateLabel(Transform parent, string name, float fontSize, TextAlignmentOptions alignment)
        {
            GameObject labelObject = CreateUIObject(name, parent);

            var label = labelObject.AddComponent<TextMeshProUGUI>();
            label.fontSize = fontSize;
            label.alignment = alignment;
            label.color = Color.white;
            label.text = string.Empty;
            label.raycastTarget = false;

            return label;
        }

        private static void CreateBar(Transform parent, string name, Vector2 size, Color color)
        {
            GameObject bar = CreateUIObject(name, parent);
            Stretch(bar, Vector2.one * 0.5f, Vector2.zero, size);

            var image = bar.AddComponent<Image>();
            image.color = color;
            image.raycastTarget = false;
        }

        private static GameObject CreateUIObject(string name, Transform parent)
        {
            var instance = new GameObject(name, typeof(RectTransform));
            instance.transform.SetParent(parent, worldPositionStays: false);

            return instance;
        }

        private static void Stretch(GameObject target, Vector2 anchor, Vector2 position, Vector2 size)
        {
            var rect = target.GetComponent<RectTransform>();
            rect.anchorMin = anchor;
            rect.anchorMax = anchor;
            rect.pivot = Vector2.one * 0.5f;
            rect.anchoredPosition = position;
            rect.sizeDelta = size;
        }

        /// <summary>Anchors a child to the top of its parent and offsets it downward.</summary>
        private static void Place(GameObject target, Vector2 position, Vector2 size)
        {
            var rect = target.GetComponent<RectTransform>();
            rect.anchorMin = new Vector2(0.5f, 1f);
            rect.anchorMax = new Vector2(0.5f, 1f);
            rect.pivot = new Vector2(0.5f, 1f);
            rect.anchoredPosition = position;
            rect.sizeDelta = size;
        }

        private static void StretchToParent(GameObject target)
        {
            var rect = target.GetComponent<RectTransform>();
            rect.anchorMin = Vector2.zero;
            rect.anchorMax = Vector2.one;
            rect.offsetMin = Vector2.zero;
            rect.offsetMax = Vector2.zero;
        }
    }
}
