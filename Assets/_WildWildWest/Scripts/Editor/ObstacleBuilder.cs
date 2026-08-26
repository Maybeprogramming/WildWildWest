using System.Collections.Generic;
using UnityEngine;
using Random = System.Random;

namespace WildWildWest.EditorTools
{
    /// <summary>
    /// Scatters rocks and trees across the arena so it reads as a place rather than
    /// a flat disc, and so enemies have something to path around. Placement uses a
    /// fixed seed, which keeps the generated scene reproducible.
    /// </summary>
    internal static class ObstacleBuilder
    {
        private const int Seed = 20260825;
        private const int RockCount = 22;
        private const int TreeCount = 12;

        /// <summary>Keeps the player's starting area clear.</summary>
        private const float MinDistanceFromCenter = 9f;

        /// <summary>Keeps obstacles inside the fog, away from the spawn ring.</summary>
        private const float MaxDistanceFromCenter = 34f;

        private const float MinSpacing = 4.5f;
        private const int PlacementAttempts = 40;

        public static GameObject Build(Transform parent)
        {
            Material rockMaterial = PrimitiveFactory.LitMaterial(
                ProjectAssetPaths.MaterialsFolder + "/Rock.mat",
                new Color(0.42f, 0.40f, 0.38f));
            Material barkMaterial = PrimitiveFactory.LitMaterial(
                ProjectAssetPaths.MaterialsFolder + "/Bark.mat",
                new Color(0.31f, 0.22f, 0.14f));
            Material foliageMaterial = PrimitiveFactory.LitMaterial(
                ProjectAssetPaths.MaterialsFolder + "/Foliage.mat",
                new Color(0.24f, 0.35f, 0.19f));

            GameObject root = PrimitiveFactory.CreateEmpty("Obstacles", parent);
            var random = new Random(Seed);
            var placed = new List<Vector3>(RockCount + TreeCount);

            for (int i = 0; i < RockCount; i++)
            {
                if (!TryFindSpot(random, placed, out Vector3 position)) continue;

                BuildRock(root.transform, $"Rock_{i:00}", position, random, rockMaterial);
            }

            for (int i = 0; i < TreeCount; i++)
            {
                if (!TryFindSpot(random, placed, out Vector3 position)) continue;

                BuildTree(root.transform, $"Tree_{i:00}", position, random, barkMaterial, foliageMaterial);
            }

            return root;
        }

        private static void BuildRock(
            Transform parent,
            string name,
            Vector3 position,
            Random random,
            Material material)
        {
            GameObject rock = PrimitiveFactory.CreateMesh(
                PrimitiveType.Sphere, name, parent, material, keepCollider: true);

            // Kept close to uniform: a SphereCollider follows the largest axis, so a
            // squashed rock would block more space than it visibly occupies.
            float size = Range(random, 1.2f, 3.2f);
            var scale = new Vector3(
                size * Range(random, 0.92f, 1.08f),
                size * Range(random, 0.75f, 0.95f),
                size * Range(random, 0.92f, 1.08f));

            rock.transform.position = position + Vector3.up * (scale.y * 0.32f);
            rock.transform.rotation = Quaternion.Euler(
                Range(random, -12f, 12f),
                Range(random, 0f, 360f),
                Range(random, -12f, 12f));
            rock.transform.localScale = scale;
        }

        private static void BuildTree(
            Transform parent,
            string name,
            Vector3 position,
            Random random,
            Material barkMaterial,
            Material foliageMaterial)
        {
            GameObject tree = PrimitiveFactory.CreateEmpty(name, parent);
            tree.transform.position = position;
            tree.transform.rotation = Quaternion.Euler(0f, Range(random, 0f, 360f), 0f);

            float height = Range(random, 3.5f, 6f);
            float trunkRadius = Range(random, 0.22f, 0.34f);

            GameObject trunk = PrimitiveFactory.CreateMesh(
                PrimitiveType.Cylinder, "Trunk", tree.transform, barkMaterial, keepCollider: true);
            trunk.transform.localPosition = new Vector3(0f, height * 0.5f, 0f);
            trunk.transform.localScale = new Vector3(trunkRadius * 2f, height * 0.5f, trunkRadius * 2f);

            int crownCount = random.Next(2, 4);
            for (int i = 0; i < crownCount; i++)
            {
                float crownSize = Range(random, 1.6f, 2.6f) * (1f - i * 0.18f);

                GameObject crown = PrimitiveFactory.CreateMesh(
                    PrimitiveType.Sphere, $"Crown_{i}", tree.transform, foliageMaterial);
                crown.transform.localPosition = new Vector3(
                    Range(random, -0.45f, 0.45f),
                    height * 0.85f + i * crownSize * 0.42f,
                    Range(random, -0.45f, 0.45f));
                crown.transform.localScale = Vector3.one * crownSize;
            }
        }

        private static bool TryFindSpot(Random random, List<Vector3> placed, out Vector3 position)
        {
            for (int attempt = 0; attempt < PlacementAttempts; attempt++)
            {
                float angle = Range(random, 0f, Mathf.PI * 2f);
                float distance = Mathf.Lerp(
                    MinDistanceFromCenter,
                    MaxDistanceFromCenter,
                    Mathf.Sqrt((float)random.NextDouble()));

                var candidate = new Vector3(Mathf.Cos(angle) * distance, 0f, Mathf.Sin(angle) * distance);

                if (IsTooClose(placed, candidate)) continue;

                placed.Add(candidate);
                position = candidate;
                return true;
            }

            position = Vector3.zero;
            return false;
        }

        private static bool IsTooClose(List<Vector3> placed, Vector3 candidate)
        {
            foreach (Vector3 existing in placed)
            {
                if ((existing - candidate).sqrMagnitude < MinSpacing * MinSpacing) return true;
            }

            return false;
        }

        private static float Range(Random random, float min, float max) =>
            min + (float)random.NextDouble() * (max - min);
    }
}
