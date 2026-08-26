using UnityEngine;
using UnityEngine.AI;
using WildWildWest.Core.Animation;

namespace WildWildWest.Gameplay.Enemies
{
    /// <summary>
    /// Walks the enemy toward its target along the baked NavMesh and reports the
    /// resulting speed to the animation driver. Knows nothing about combat.
    /// </summary>
    [DisallowMultipleComponent]
    [RequireComponent(typeof(NavMeshAgent))]
    [AddComponentMenu("Wild Wild West/Enemies/NavMesh Chaser")]
    public sealed class NavMeshChaser : MonoBehaviour
    {
        [SerializeField] private NavMeshAgent agent;
        [SerializeField, Min(0.05f)] private float repathInterval = 0.25f;

        private IAnimationDriver animationDriver = NullAnimationDriver.Instance;
        private Transform target;
        private float nextRepathTime;

        public void Construct(Transform target, IAnimationDriver animationDriver, float moveSpeed, float stoppingDistance)
        {
            this.target = target;
            this.animationDriver = animationDriver ?? NullAnimationDriver.Instance;

            if (agent == null) agent = GetComponent<NavMeshAgent>();
            if (agent == null) return;

            agent.speed = moveSpeed;
            agent.stoppingDistance = stoppingDistance;
            agent.isStopped = false;
            nextRepathTime = 0f;
        }

        /// <summary>Freezes movement, used when the enemy dies.</summary>
        public void Stop()
        {
            if (agent == null || !agent.isActiveAndEnabled || !agent.isOnNavMesh) return;

            agent.isStopped = true;
            agent.ResetPath();
            animationDriver.SetLocomotion(0f);
        }

        /// <summary>Places the enemy on the NavMesh without interpolating from its old position.</summary>
        public void Warp(Vector3 position)
        {
            if (agent == null) agent = GetComponent<NavMeshAgent>();
            if (agent == null) return;

            if (agent.isActiveAndEnabled) agent.Warp(position);
            else transform.position = position;
        }

        private void Update()
        {
            if (agent == null || target == null) return;
            if (!agent.isActiveAndEnabled || !agent.isOnNavMesh) return;

            if (Time.time >= nextRepathTime)
            {
                nextRepathTime = Time.time + repathInterval;
                agent.SetDestination(target.position);
            }

            float normalizedSpeed = agent.speed > 0f ? agent.velocity.magnitude / agent.speed : 0f;
            animationDriver.SetLocomotion(normalizedSpeed);
        }
    }
}
