using UnityEngine;
using WildWildWest.Core.Time;
using WildWildWest.Core.Waves;
using WildWildWest.Gameplay.Cameras;
using WildWildWest.Gameplay.Player;
using WildWildWest.Gameplay.Spawning;
using WildWildWest.Gameplay.Waves;
using WildWildWest.Infrastructure.Input;
using WildWildWest.Infrastructure.Scene;
using WildWildWest.Infrastructure.Time;
using WildWildWest.UI.Hud;
using WildWildWest.UI.Screens;

namespace WildWildWest.Bootstrap
{
    /// <summary>
    /// Composition root of the arena scene. This is the only place where concrete
    /// implementations are chosen; everything downstream receives interfaces.
    /// </summary>
    [DisallowMultipleComponent]
    [DefaultExecutionOrder(ExecutionOrder)]
    [AddComponentMenu("Wild Wild West/Bootstrap/Game Bootstrapper")]
    public sealed class GameBootstrapper : MonoBehaviour
    {
        /// <summary>Runs before every other gameplay component so wiring is done first.</summary>
        private const int ExecutionOrder = -1000;

        [SerializeField] private PlayerComposition player;
        [SerializeField] private ThirdPersonCameraRig cameraRig;
        [SerializeField] private HudRoot hud;
        [SerializeField] private ArenaSpawner spawner;
        [SerializeField] private WaveDirector waveDirector;
        [SerializeField] private EndScreenView victoryScreen;
        [SerializeField] private EndScreenView defeatScreen;

        private ITimeProvider time;
        private GameFlow flow;

        private void Awake()
        {
            if (!ValidateReferences()) return;

            time = new UnityTimeProvider();

            cameraRig.Construct(player.MoveInput, player.CameraTarget);
            player.Construct(time, cameraRig.AimSource);
        }

        /// <summary>
        /// The arena half of the graph is wired here rather than in Awake, so the
        /// NavMesh fallback bake has already run before the first enemy is placed.
        /// </summary>
        private void Start()
        {
            if (time == null) return;

            if (spawner != null)
            {
                spawner.Construct(time, player.transform, player.Damageable, cameraRig.AimSource);

                if (waveDirector != null) waveDirector.Construct(spawner);
            }

            IWaveRunner waveRunner = waveDirector != null ? waveDirector.Runner : null;
            if (hud != null) hud.Construct(player.Health, player.WeaponSwitcher, waveRunner);

            var restart = new SceneRestartService();
            victoryScreen?.Construct(restart);
            defeatScreen?.Construct(restart);

            flow = new GameFlow(
                waveRunner,
                player.DeathHandler,
                waveDirector,
                player.GetComponent<CursorLocker>(),
                victoryScreen,
                defeatScreen);

            // After GameFlow is subscribed, so a zero-wave run still reaches victory.
            waveDirector?.Begin();
        }

        private void OnDestroy()
        {
            flow?.Dispose();
            Time.timeScale = 1f;
        }

        private bool ValidateReferences()
        {
            if (player == null)
            {
                Debug.LogError("[GameBootstrapper] Player composition is not assigned.", this);
                return false;
            }

            if (cameraRig == null)
            {
                Debug.LogError("[GameBootstrapper] Camera rig is not assigned.", this);
                return false;
            }

            return true;
        }
    }
}
