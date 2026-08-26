using UnityEngine;
using WildWildWest.Core.Effects;

namespace WildWildWest.Gameplay.Spawning
{
    /// <summary>
    /// Placeholder smoke burst for enemy spawns. The particle system is the slot
    /// that later receives FX_Smoke_Tall_01; gameplay only ever calls
    /// <see cref="PlayAt"/>.
    /// </summary>
    [DisallowMultipleComponent]
    [AddComponentMenu("Wild Wild West/Spawning/Spawn Vfx Player")]
    public sealed class SpawnVfxPlayer : MonoBehaviour, ISpawnEffect
    {
        [SerializeField] private ParticleSystem particles;
        [SerializeField, Min(1)] private int burstCount = 22;

        public void PlayAt(Vector3 worldPosition)
        {
            if (particles == null) return;

            var emit = new ParticleSystem.EmitParams
            {
                position = worldPosition,
                applyShapeToPosition = true
            };

            particles.Emit(emit, burstCount);
        }
    }
}
