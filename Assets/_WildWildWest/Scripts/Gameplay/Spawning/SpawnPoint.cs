using UnityEngine;

namespace WildWildWest.Gameplay.Spawning
{
    /// <summary>Marks a place where enemies may enter the arena.</summary>
    [DisallowMultipleComponent]
    [AddComponentMenu("Wild Wild West/Spawning/Spawn Point")]
    public sealed class SpawnPoint : MonoBehaviour
    {
        [SerializeField, Min(0.1f)] private float gizmoRadius = 0.7f;
        [SerializeField] private Color gizmoColor = new Color(0.95f, 0.45f, 0.1f, 0.9f);

        public Vector3 Position => transform.position;

        private void OnDrawGizmos()
        {
            Gizmos.color = gizmoColor;
            Gizmos.DrawWireSphere(Position, gizmoRadius);
            Gizmos.DrawLine(Position, Position + Vector3.up * 2f);
        }
    }
}
