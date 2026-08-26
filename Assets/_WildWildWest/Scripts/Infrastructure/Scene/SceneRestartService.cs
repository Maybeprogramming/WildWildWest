using UnityEngine;
using UnityEngine.SceneManagement;
using WildWildWest.Core.Session;

namespace WildWildWest.Infrastructure.Scene
{
    /// <summary>
    /// Reloads the active scene. Time scale is restored first because a paused
    /// end-screen otherwise survives into the next run.
    /// </summary>
    public sealed class SceneRestartService : IRestartService
    {
        public void Restart()
        {
            UnityEngine.Time.timeScale = 1f;
            SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
        }
    }
}
