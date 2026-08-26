using UnityEditor;
using UnityEditor.Animations;
using UnityEngine;
using WildWildWest.Gameplay.Characters;
using WildWildWest.Gameplay.Player;
using WildWildWest.Gameplay.Weapons;
using WildWildWest.Infrastructure.Input;
using Object = UnityEngine.Object;

namespace WildWildWest.EditorTools
{
    /// <summary>
    /// Assembles the player prefab out of primitives. The mesh lives under
    /// <c>View</c> and the weapon models under <c>WeaponSocket</c>, so both can be
    /// replaced with Polygon assets later without re-wiring a single reference.
    /// </summary>
    public static class PlayerPrefabBuilder
    {
        private const float CapsuleHeight = 2f;
        private const float CapsuleRadius = 0.4f;
        private const float EyeHeight = 1.6f;

        public static GameObject Build()
        {
            LayerSetup.EnsureLayers();
            AssetDatabaseUtility.EnsureFolder(ProjectAssetPaths.PrefabsFolder);
            AssetDatabaseUtility.EnsureFolder(ProjectAssetPaths.MaterialsFolder);

            HitscanWeaponConfig revolver = WeaponConfigBuilder.BuildRevolver();
            MeleeWeaponConfig knife = WeaponConfigBuilder.BuildKnife();

            Material bodyMaterial = PrimitiveFactory.LitMaterial(
                ProjectAssetPaths.MaterialsFolder + "/PlayerBody.mat",
                new Color(0.20f, 0.45f, 0.75f));
            Material gearMaterial = PrimitiveFactory.LitMaterial(
                ProjectAssetPaths.MaterialsFolder + "/Gear.mat",
                new Color(0.18f, 0.16f, 0.14f));
            Material glassMaterial = PrimitiveFactory.LitMaterial(
                ProjectAssetPaths.MaterialsFolder + "/Glass.mat",
                new Color(0.05f, 0.07f, 0.10f),
                smoothness: 0.9f);
            Material tracerMaterial = PrimitiveFactory.UnlitMaterial(
                ProjectAssetPaths.MaterialsFolder + "/Tracer.mat",
                new Color(1f, 0.85f, 0.35f));

            var root = new GameObject("Player");

            CharacterController controller = root.AddComponent<CharacterController>();
            controller.center = new Vector3(0f, CapsuleHeight * 0.5f, 0f);
            controller.height = CapsuleHeight;
            controller.radius = CapsuleRadius;
            controller.slopeLimit = 50f;
            controller.stepOffset = 0.35f;

            GameObject view = BuildView(root.transform, bodyMaterial, gearMaterial, glassMaterial);
            Animator animator = view.GetComponent<Animator>();

            GameObject cameraTarget = PrimitiveFactory.CreateEmpty(
                "CameraTarget", root.transform, new Vector3(0f, EyeHeight, 0f));

            GameObject socket = PrimitiveFactory.CreateEmpty(
                "WeaponSocket", root.transform, new Vector3(0.32f, 1.35f, 0.45f));

            GameObject revolverView = PrimitiveFactory.CreateMesh(
                PrimitiveType.Cube, "RevolverView", socket.transform, gearMaterial);
            revolverView.transform.localScale = new Vector3(0.08f, 0.16f, 0.34f);

            GameObject knifeView = PrimitiveFactory.CreateMesh(
                PrimitiveType.Cube, "KnifeView", socket.transform, gearMaterial);
            knifeView.transform.localScale = new Vector3(0.04f, 0.12f, 0.42f);
            knifeView.SetActive(false);

            GameObject muzzle = PrimitiveFactory.CreateEmpty(
                "Muzzle", socket.transform, new Vector3(0f, 0f, 0.22f));

            LineRenderer tracer = BuildTracer(root.transform, tracerMaterial);
            ParticleSystem impact = BuildImpactEffect(root.transform, tracerMaterial);

            var inputAdapter = root.AddComponent<PlayerInputAdapter>();
            root.AddComponent<CursorLocker>();
            var motor = root.AddComponent<CharacterMotor>();
            var health = root.AddComponent<HealthComponent>();
            var animationDriver = root.AddComponent<MecanimAnimationDriver>();
            var hitReaction = root.AddComponent<HitReaction>();
            var presentation = root.AddComponent<PrimitiveWeaponPresentation>();
            var weaponHolder = root.AddComponent<WeaponHolder>();
            var movement = root.AddComponent<PlayerMovement>();
            var attack = root.AddComponent<PlayerAttack>();
            var deathHandler = root.AddComponent<PlayerDeathHandler>();
            var composition = root.AddComponent<PlayerComposition>();

            int weaponHitMask = LayerSetup.MaskOf(LayerSetup.Enemy, LayerSetup.Ground);

            using (var writer = new SerializedFieldWriter(health)) writer.Float("maxHealth", 100f);
            using (var writer = new SerializedFieldWriter(motor)) writer.Float("gravity", 25f);
            using (var writer = new SerializedFieldWriter(animationDriver)) writer.Reference("animator", animator);
            using (var writer = new SerializedFieldWriter(hitReaction)) writer.Reference("health", health);

            using (var writer = new SerializedFieldWriter(presentation))
            {
                writer
                    .Reference("tracer", tracer)
                    .Float("tracerDuration", 0.04f)
                    .Reference("impactEffect", impact);
            }

            using (var writer = new SerializedFieldWriter(movement))
            {
                writer
                    .Reference("motor", motor)
                    .Float("moveSpeed", 7.5f)
                    .Float("turnSpeed", 900f);
            }

            using (var writer = new SerializedFieldWriter(attack)) writer.Reference("weaponHolder", weaponHolder);

            using (var writer = new SerializedFieldWriter(deathHandler))
            {
                writer
                    .Reference("health", health)
                    .ReferenceArray("disableOnDeath", movement, attack);
            }

            WriteWeaponSlots(weaponHolder, muzzle.transform, weaponHitMask, revolver, revolverView, knife, knifeView);

            using (var writer = new SerializedFieldWriter(composition))
            {
                writer
                    .Reference("inputAdapter", inputAdapter)
                    .Reference("animationDriver", animationDriver)
                    .Reference("movement", movement)
                    .Reference("attack", attack)
                    .Reference("deathHandler", deathHandler)
                    .Reference("hitReaction", hitReaction)
                    .Reference("health", health)
                    .Reference("weaponHolder", weaponHolder)
                    .Reference("weaponPresentation", presentation)
                    .Reference("cameraTarget", cameraTarget.transform);
            }

            PrimitiveFactory.SetLayerRecursively(root, LayerSetup.LayerIndex(LayerSetup.Player));

            GameObject prefab = PrefabUtility.SaveAsPrefabAsset(root, ProjectAssetPaths.PlayerPrefab);
            Object.DestroyImmediate(root);

            return prefab;
        }

        private static GameObject BuildView(
            Transform parent,
            Material bodyMaterial,
            Material gearMaterial,
            Material glassMaterial)
        {
            GameObject view = PrimitiveFactory.CreateEmpty(PrimitiveFactory.ViewObjectName, parent);

            GameObject body = PrimitiveFactory.CreateMesh(
                PrimitiveType.Capsule, "Body", view.transform, bodyMaterial);
            body.transform.localPosition = new Vector3(0f, CapsuleHeight * 0.5f, 0f);
            body.transform.localScale = new Vector3(0.8f, 1f, 0.8f);

            BuildGlasses(view.transform, gearMaterial, glassMaterial);

            Animator animator = view.AddComponent<Animator>();
            animator.runtimeAnimatorController =
                AssetDatabase.LoadAssetAtPath<AnimatorController>(ProjectAssetPaths.PlayerAnimator);
            animator.applyRootMotion = false;
            animator.cullingMode = AnimatorCullingMode.CullUpdateTransforms;

            return view;
        }

        /// <summary>
        /// Round shooter glasses on the head. They double as the facing indicator,
        /// which a bare capsule badly needs.
        /// </summary>
        private static void BuildGlasses(Transform parent, Material frameMaterial, Material glassMaterial)
        {
            const float eyeHeight = 1.72f;
            const float faceDepth = 0.3f;
            const float eyeSpacing = 0.13f;

            GameObject glasses = PrimitiveFactory.CreateEmpty("Glasses", parent);

            foreach (int side in new[] { -1, 1 })
            {
                GameObject lens = PrimitiveFactory.CreateMesh(
                    PrimitiveType.Cylinder, $"Lens{(side < 0 ? "Left" : "Right")}", glasses.transform, glassMaterial);
                lens.transform.localPosition = new Vector3(side * eyeSpacing, eyeHeight, faceDepth);
                lens.transform.localRotation = Quaternion.Euler(90f, 0f, 0f);
                lens.transform.localScale = new Vector3(0.13f, 0.02f, 0.13f);
            }

            GameObject bridge = PrimitiveFactory.CreateMesh(
                PrimitiveType.Cube, "Bridge", glasses.transform, frameMaterial);
            bridge.transform.localPosition = new Vector3(0f, eyeHeight, faceDepth);
            bridge.transform.localScale = new Vector3(eyeSpacing * 2f, 0.025f, 0.03f);

            foreach (int side in new[] { -1, 1 })
            {
                GameObject temple = PrimitiveFactory.CreateMesh(
                    PrimitiveType.Cube, $"Temple{(side < 0 ? "Left" : "Right")}", glasses.transform, frameMaterial);
                temple.transform.localPosition = new Vector3(side * 0.23f, eyeHeight, faceDepth - 0.12f);
                temple.transform.localScale = new Vector3(0.025f, 0.025f, 0.24f);
            }
        }

        private static LineRenderer BuildTracer(Transform parent, Material material)
        {
            GameObject holder = PrimitiveFactory.CreateEmpty("Tracer", parent);

            LineRenderer tracer = holder.AddComponent<LineRenderer>();
            tracer.useWorldSpace = true;
            tracer.positionCount = 2;
            tracer.widthMultiplier = 0.03f;
            tracer.numCapVertices = 0;
            tracer.shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.Off;
            tracer.receiveShadows = false;
            tracer.sharedMaterial = material;
            tracer.enabled = false;

            return tracer;
        }

        private static ParticleSystem BuildImpactEffect(Transform parent, Material material)
        {
            GameObject holder = PrimitiveFactory.CreateEmpty("ImpactEffect", parent);

            var particles = holder.AddComponent<ParticleSystem>();

            ParticleSystem.MainModule main = particles.main;
            main.duration = 0.3f;
            main.loop = false;
            main.playOnAwake = false;
            main.startLifetime = 0.18f;
            main.startSpeed = 3.5f;
            main.startSize = 0.08f;
            main.gravityModifier = 0.6f;

            ParticleSystem.EmissionModule emission = particles.emission;
            emission.rateOverTime = 0f;
            emission.SetBursts(new[] { new ParticleSystem.Burst(0f, 8) });

            ParticleSystem.ShapeModule shape = particles.shape;
            shape.shapeType = ParticleSystemShapeType.Cone;
            shape.angle = 25f;
            shape.radius = 0.05f;

            var renderer = holder.GetComponent<ParticleSystemRenderer>();
            renderer.sharedMaterial = material;
            renderer.shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.Off;
            renderer.receiveShadows = false;

            return particles;
        }

        private static void WriteWeaponSlots(
            WeaponHolder holder,
            Transform muzzle,
            int hitMask,
            WeaponConfig primaryConfig,
            GameObject primaryView,
            WeaponConfig secondaryConfig,
            GameObject secondaryView)
        {
            using var writer = new SerializedFieldWriter(holder);

            writer.Reference("muzzle", muzzle).Mask("hitMask", hitMask);

            SerializedProperty slots = writer.Array("slots", 2);
            if (slots == null) return;

            WriteSlot(slots.GetArrayElementAtIndex(0), primaryConfig, primaryView);
            WriteSlot(slots.GetArrayElementAtIndex(1), secondaryConfig, secondaryView);
        }

        private static void WriteSlot(SerializedProperty slot, WeaponConfig config, GameObject view)
        {
            slot.FindPropertyRelative(nameof(WeaponHolder.WeaponSlot.Config)).objectReferenceValue = config;
            slot.FindPropertyRelative(nameof(WeaponHolder.WeaponSlot.View)).objectReferenceValue = view;
        }
    }
}
