using TMPro;
using UnityEditor;
using UnityEngine;
using UnityEngine.UI;
using WildWildWest.UI.Screens;

namespace WildWildWest.EditorTools
{
    /// <summary>Builds the shared victory/defeat panel. Copy and color are the only differences.</summary>
    internal static class EndScreenBuilder
    {
        private static readonly Vector2 PanelSize = new Vector2(640f, 320f);

        public static EndScreenView Build(
            Transform parent,
            string objectName,
            string titleText,
            Color accent,
            bool includeLabel)
        {
            GameObject root = CreateUi("EndScreen_" + objectName, parent);
            StretchToParent(root);

            GameObject dim = CreateUi("Dim", root.transform);
            StretchToParent(dim);
            Image dimImage = dim.AddComponent<Image>();
            dimImage.sprite = BuiltinSprite();
            dimImage.color = new Color(0f, 0f, 0f, 0.72f);
            dimImage.raycastTarget = true;

            GameObject panel = CreateUi("Panel", root.transform);
            var panelRect = panel.GetComponent<RectTransform>();
            panelRect.anchorMin = panelRect.anchorMax = panelRect.pivot = Vector2.one * 0.5f;
            panelRect.sizeDelta = PanelSize;
            Image panelImage = panel.AddComponent<Image>();
            panelImage.sprite = BuiltinSprite();
            panelImage.color = new Color(accent.r * 0.15f, accent.g * 0.15f, accent.b * 0.15f, 0.95f);

            TMP_Text title = null;
            if (includeLabel)
            {
                title = CreateLabel(panel.transform, "Title", 56f, TextAlignmentOptions.Center);
                title.color = accent;
                title.text = titleText;
                var titleRect = title.rectTransform;
                titleRect.anchorMin = new Vector2(0f, 0.45f);
                titleRect.anchorMax = new Vector2(1f, 1f);
                titleRect.offsetMin = new Vector2(24f, 0f);
                titleRect.offsetMax = new Vector2(-24f, -16f);
            }

            Button button = CreateRestartButton(panel.transform, includeLabel);

            var view = root.AddComponent<EndScreenView>();
            using (var writer = new SerializedFieldWriter(view))
            {
                writer.Reference("title", title).Reference("restartButton", button);
            }

            root.SetActive(false);
            return view;
        }

        private static Button CreateRestartButton(Transform parent, bool includeLabel)
        {
            GameObject buttonObject = CreateUi("RestartButton", parent);
            var rect = buttonObject.GetComponent<RectTransform>();
            rect.anchorMin = rect.anchorMax = rect.pivot = new Vector2(0.5f, 0f);
            rect.anchoredPosition = new Vector2(0f, 48f);
            rect.sizeDelta = new Vector2(280f, 64f);

            Image image = buttonObject.AddComponent<Image>();
            image.sprite = BuiltinSprite();
            image.color = new Color(0.85f, 0.75f, 0.45f);

            var button = buttonObject.AddComponent<Button>();
            button.targetGraphic = image;

            if (includeLabel)
            {
                TMP_Text label = CreateLabel(buttonObject.transform, "Label", 28f, TextAlignmentOptions.Center);
                label.color = new Color(0.12f, 0.1f, 0.08f);
                label.text = "RESTART";
                StretchToParent(label.gameObject);
            }

            return button;
        }

        private static TMP_Text CreateLabel(Transform parent, string name, float fontSize, TextAlignmentOptions alignment)
        {
            GameObject labelObject = CreateUi(name, parent);
            var label = labelObject.AddComponent<TextMeshProUGUI>();
            label.fontSize = fontSize;
            label.alignment = alignment;
            label.raycastTarget = false;
            return label;
        }

        private static GameObject CreateUi(string name, Transform parent)
        {
            var instance = new GameObject(name, typeof(RectTransform));
            instance.transform.SetParent(parent, worldPositionStays: false);
            return instance;
        }

        private static void StretchToParent(GameObject target)
        {
            var rect = target.GetComponent<RectTransform>();
            rect.anchorMin = Vector2.zero;
            rect.anchorMax = Vector2.one;
            rect.offsetMin = Vector2.zero;
            rect.offsetMax = Vector2.zero;
        }

        private static Sprite BuiltinSprite() =>
            AssetDatabase.GetBuiltinExtraResource<Sprite>("UI/Skin/Background.psd");
    }
}
