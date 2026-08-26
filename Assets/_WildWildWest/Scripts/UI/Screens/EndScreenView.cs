using TMPro;
using UnityEngine;
using UnityEngine.UI;
using WildWildWest.Core.Session;

namespace WildWildWest.UI.Screens
{
    /// <summary>
    /// Full-screen outcome panel with a restart button. Victory and defeat are the
    /// same widget with different copy, not two class hierarchies.
    /// </summary>
    [DisallowMultipleComponent]
    [AddComponentMenu("Wild Wild West/UI/End Screen View")]
    public sealed class EndScreenView : MonoBehaviour
    {
        [SerializeField] private TMP_Text title;
        [SerializeField] private Button restartButton;

        private IRestartService restart;

        public void Construct(IRestartService restart)
        {
            this.restart = restart;

            if (restartButton == null) return;

            restartButton.onClick.RemoveListener(OnRestartClicked);
            restartButton.onClick.AddListener(OnRestartClicked);
        }

        public void Show() => gameObject.SetActive(true);

        public void Hide() => gameObject.SetActive(false);

        private void OnRestartClicked() => restart?.Restart();

        private void OnDestroy()
        {
            if (restartButton != null) restartButton.onClick.RemoveListener(OnRestartClicked);
        }
    }
}
