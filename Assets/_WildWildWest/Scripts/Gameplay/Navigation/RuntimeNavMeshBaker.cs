using Unity.AI.Navigation;
using UnityEngine;

namespace WildWildWest.Gameplay.Navigation
{
    /// <summary>
    /// Safety net for the prototype: bakes the arena NavMesh at startup when the
    /// baked asset is missing, so enemies can always path even right after the
    /// scene has been regenerated.
    /// </summary>
    [DisallowMultipleComponent]
    [RequireComponent(typeof(NavMeshSurface))]
    [AddComponentMenu("Wild Wild West/Navigation/Runtime NavMesh Baker")]
    public sealed class RuntimeNavMeshBaker : MonoBehaviour
    {
        [SerializeField] private NavMeshSurface surface;
        [SerializeField] private bool alwaysRebuild;

        private void Awake()
        {
            if (surface == null) surface = GetComponent<NavMeshSurface>();
            if (surface == null) return;
            if (!alwaysRebuild && surface.navMeshData != null) return;

            surface.BuildNavMesh();
        }
    }
}
