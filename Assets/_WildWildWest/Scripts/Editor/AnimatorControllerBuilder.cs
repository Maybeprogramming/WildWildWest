using UnityEditor;
using UnityEditor.Animations;
using UnityEngine;
using WildWildWest.Core.Animation;

namespace WildWildWest.EditorTools
{
    /// <summary>
    /// Generates ready-to-fill Animator Controllers for characters: a 1D locomotion
    /// blend tree plus Attack, Hit and Die states wired to triggers. Motion slots are
    /// left empty so animation clips can be dropped in without rebuilding the graph.
    /// </summary>
    public static class AnimatorControllerBuilder
    {
        private const string SpeedParameter = AnimationParameterNames.Speed;
        private const string AttackParameter = AnimationParameterNames.Attack;
        private const string HitParameter = AnimationParameterNames.Hit;
        private const string DieParameter = AnimationParameterNames.Die;

        private const string LocomotionState = "Locomotion";
        private const string AttackState = "Attack";
        private const string HitState = "Hit";
        private const string DieState = "Die";

        private const float TransitionDuration = 0.08f;
        private const float ReturnExitTime = 0.85f;

        public static void BuildAll(bool overwriteExisting = false)
        {
            AssetDatabaseUtility.EnsureFolder(ProjectAssetPaths.AnimatorsFolder);

            Build(ProjectAssetPaths.PlayerAnimator, overwriteExisting);
            Build(ProjectAssetPaths.EnemyAnimator, overwriteExisting);
        }

        public static AnimatorController Build(string assetPath, bool overwriteExisting = false)
        {
            AnimatorController existing = AssetDatabase.LoadAssetAtPath<AnimatorController>(assetPath);
            if (existing != null)
            {
                if (!overwriteExisting) return existing;

                AssetDatabase.DeleteAsset(assetPath);
            }

            AssetDatabaseUtility.EnsureFolder(ProjectAssetPaths.AnimatorsFolder);

            AnimatorController controller = AnimatorController.CreateAnimatorControllerAtPath(assetPath);
            controller.AddParameter(SpeedParameter, AnimatorControllerParameterType.Float);
            controller.AddParameter(AttackParameter, AnimatorControllerParameterType.Trigger);
            controller.AddParameter(HitParameter, AnimatorControllerParameterType.Trigger);
            controller.AddParameter(DieParameter, AnimatorControllerParameterType.Trigger);

            AnimatorStateMachine stateMachine = controller.layers[0].stateMachine;

            AnimatorState locomotion = CreateLocomotion(controller);
            stateMachine.defaultState = locomotion;

            AnimatorState attack = stateMachine.AddState(AttackState);
            AnimatorState hit = stateMachine.AddState(HitState);
            AnimatorState die = stateMachine.AddState(DieState);

            AddTriggeredTransition(stateMachine, attack, AttackParameter);
            AddTriggeredTransition(stateMachine, hit, HitParameter);
            AddTriggeredTransition(stateMachine, die, DieParameter);

            AddReturnTransition(attack, locomotion);
            AddReturnTransition(hit, locomotion);

            EditorUtility.SetDirty(controller);
            return controller;
        }

        private static AnimatorState CreateLocomotion(AnimatorController controller)
        {
            AnimatorState state = controller.CreateBlendTreeInController(LocomotionState, out BlendTree tree, 0);

            tree.blendType = BlendTreeType.Simple1D;
            tree.blendParameter = SpeedParameter;
            tree.useAutomaticThresholds = false;
            tree.name = LocomotionState;

            tree.children = new[]
            {
                new ChildMotion { motion = null, threshold = 0f, timeScale = 1f },
                new ChildMotion { motion = null, threshold = 0.5f, timeScale = 1f },
                new ChildMotion { motion = null, threshold = 1f, timeScale = 1f }
            };

            return state;
        }

        private static void AddTriggeredTransition(
            AnimatorStateMachine stateMachine,
            AnimatorState target,
            string triggerParameter)
        {
            AnimatorStateTransition transition = stateMachine.AddAnyStateTransition(target);
            transition.hasExitTime = false;
            transition.duration = TransitionDuration;
            transition.canTransitionToSelf = false;
            transition.AddCondition(AnimatorConditionMode.If, 0f, triggerParameter);
        }

        private static void AddReturnTransition(AnimatorState from, AnimatorState to)
        {
            AnimatorStateTransition transition = from.AddTransition(to);
            transition.hasExitTime = true;
            transition.exitTime = ReturnExitTime;
            transition.duration = TransitionDuration;
        }
    }
}
