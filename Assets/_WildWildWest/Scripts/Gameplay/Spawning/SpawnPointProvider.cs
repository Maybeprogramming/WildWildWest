using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.AI;
using WildWildWest.Core.Spawning;
using Random = UnityEngine.Random;

namespace WildWildWest.Gameplay.Spawning
{
    /// <summary>
    /// Picks a spawn point, preferring the ones outside the player's view so enemies
    /// are never seen popping in, and snaps the result onto the baked NavMesh.
    /// </summary>
    [DisallowMultipleComponent]
    [AddComponentMenu("Wild Wild West/Spawning/Spawn Point Provider")]
    public sealed class SpawnPointProvider : MonoBehaviour, ISpawnPointProvider
    {
        [SerializeField] private SpawnPoint[] points = Array.Empty<SpawnPoint>();
        [SerializeField, Range(-1f, 1f)] private float visibleDotThreshold = 0.35f;
        [SerializeField, Min(0.1f)] private float navMeshSampleRadius = 4f;

        private readonly List<Vector3> hidden = new List<Vector3>();
        private readonly List<Vector3> all = new List<Vector3>();

        public int Count => points.Length;

        public bool TryGetSpawnPosition(Transform observer, out Vector3 position)
        {
            position = Vector3.zero;

            CollectCandidates(observer);

            List<Vector3> source = hidden.Count > 0 ? hidden : all;
            if (source.Count == 0) return false;

            Vector3 chosen = source[Random.Range(0, source.Count)];
            return TryProjectOnNavMesh(chosen, out position);
        }

        [ContextMenu("Collect Spawn Points From Children")]
        public void CollectFromChildren() => points = GetComponentsInChildren<SpawnPoint>(includeInactive: false);

        private void CollectCandidates(Transform observer)
        {
            hidden.Clear();
            all.Clear();

            foreach (SpawnPoint point in points)
            {
                if (point == null) continue;

                Vector3 candidate = point.Position;
                all.Add(candidate);

                if (observer == null || !IsVisibleFrom(observer, candidate)) hidden.Add(candidate);
            }
        }

        private bool IsVisibleFrom(Transform observer, Vector3 candidate)
        {
            Vector3 toCandidate = candidate - observer.position;
            toCandidate.y = 0f;
            if (toCandidate.sqrMagnitude < Mathf.Epsilon) return true;

            return Vector3.Dot(observer.forward.normalized, toCandidate.normalized) > visibleDotThreshold;
        }

        private bool TryProjectOnNavMesh(Vector3 candidate, out Vector3 position)
        {
            if (NavMesh.SamplePosition(candidate, out NavMeshHit hit, navMeshSampleRadius, NavMesh.AllAreas))
            {
                position = hit.position;
                return true;
            }

            position = candidate;
            return true;
        }

        private void Reset() => CollectFromChildren();
    }
}
