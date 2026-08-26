using TMPro;
using UnityEngine;
using UnityEngine.UI;
using WildWildWest.Core.Combat;

namespace WildWildWest.UI.Hud
{
    /// <summary>
    /// One health bar widget for the HUD and for world-space enemy bars. Fill is a
    /// left-anchored rect whose width follows <see cref="HealthBarStyle.FillWidth"/>,
    /// because <c>Image.Type.Filled</c> does nothing without a sprite.
    /// </summary>
    [DisallowMultipleComponent]
    [AddComponentMenu("Wild Wild West/UI/Health Bar View")]
    public sealed class HealthBarView : MonoBehaviour
    {
        [SerializeField] private RectTransform rootRect;
        [SerializeField] private RectTransform fill;
        [SerializeField] private Image fillImage;
        [SerializeField] private Image backgroundImage;
        [SerializeField] private TMP_Text label;
        [SerializeField] private HealthBarStyle style;

        private IHealth health;

        public void Construct(IHealth health)
        {
            Unsubscribe();

            this.health = health;

            Subscribe();
            ApplyStyle(style);
            Refresh();
        }

        /// <summary>Re-skins the bar. Called when a pooled enemy becomes a different kind.</summary>
        public void ApplyStyle(HealthBarStyle style)
        {
            this.style = style ?? this.style;
            if (this.style == null) return;

            if (rootRect != null) rootRect.sizeDelta = this.style.Size;

            if (backgroundImage != null) backgroundImage.color = this.style.BackgroundColor;
            if (fillImage != null) fillImage.color = this.style.FillColor;

            if (label != null)
            {
                label.gameObject.SetActive(this.style.ShowsLabel);
                label.color = this.style.LabelColor;
                label.fontSize = this.style.FontSize;
            }

            Refresh();
        }

        public void SetVisible(bool visible) => gameObject.SetActive(visible);

        /// <summary>Places a world-space bar just above a scaled capsule head.</summary>
        public void SetLocalHeight(float localHeight)
        {
            Vector3 local = transform.localPosition;
            transform.localPosition = new Vector3(local.x, localHeight, local.z);
        }

        private void Subscribe()
        {
            if (health != null) health.Changed += OnHealthChanged;
        }

        private void Unsubscribe()
        {
            if (health != null) health.Changed -= OnHealthChanged;
        }

        private void OnHealthChanged(float current, float max) => Refresh();

        private void Refresh()
        {
            if (style == null) return;

            float normalized = health != null ? health.Normalized : 0f;

            if (fill != null)
            {
                fill.anchorMin = new Vector2(0f, 0f);
                fill.anchorMax = new Vector2(0f, 1f);
                fill.pivot = new Vector2(0f, 0.5f);
                fill.anchoredPosition = Vector2.zero;
                fill.sizeDelta = new Vector2(style.FillWidth(normalized), 0f);
            }

            if (label == null || !style.ShowsLabel) return;

            label.text = health != null
                ? $"{Mathf.CeilToInt(health.Current)} / {Mathf.CeilToInt(health.Max)}"
                : string.Empty;
        }

        private void OnDestroy() => Unsubscribe();
    }
}
