using UnityEngine;
using WildWildWest.Core.Animation;

namespace WildWildWest.Gameplay.Characters
{
    /// <summary>
    /// The only bridge between gameplay and Mecanim. Every call is a no-op while no
    /// controller is assigned, so characters remain fully playable before animation
    /// clips are imported.
    /// </summary>
    [DisallowMultipleComponent]
    [AddComponentMenu("Wild Wild West/Characters/Mecanim Animation Driver")]
    public sealed class MecanimAnimationDriver : MonoBehaviour, IAnimationDriver
    {
        private static readonly int SpeedId = Animator.StringToHash(AnimationParameterNames.Speed);
        private static readonly int AttackId = Animator.StringToHash(AnimationParameterNames.Attack);
        private static readonly int HitId = Animator.StringToHash(AnimationParameterNames.Hit);
        private static readonly int DieId = Animator.StringToHash(AnimationParameterNames.Die);

        [SerializeField] private Animator animator;

        public void SetLocomotion(float normalizedSpeed)
        {
            if (!IsUsable) return;

            animator.SetFloat(SpeedId, Mathf.Clamp01(normalizedSpeed));
        }

        public void PlayAttack() => SetTrigger(AttackId);

        public void PlayHit() => SetTrigger(HitId);

        public void PlayDeath() => SetTrigger(DieId);

        /// <summary>
        /// Returns the state machine to its entry state. Pooled characters need this,
        /// otherwise a reused body wakes up still lying in its death state.
        /// </summary>
        public void ResetState()
        {
            if (!IsUsable) return;

            animator.Rebind();
            animator.Update(0f);
        }

        private bool IsUsable => animator != null && animator.runtimeAnimatorController != null;

        private void SetTrigger(int parameterId)
        {
            if (!IsUsable) return;

            animator.SetTrigger(parameterId);
        }

        private void Reset() => animator = GetComponentInChildren<Animator>();
    }
}
