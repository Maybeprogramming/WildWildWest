namespace WildWildWest.EditorTools
{
    /// <summary>
    /// Every asset path the generators write to. Keeping them here means a folder
    /// can be renamed in one place instead of hunting through builder classes.
    /// </summary>
    internal static class ProjectAssetPaths
    {
        public const string Root = "Assets/_WildWildWest";

        public const string FogMaterialFolder = Root + "/Effects/Material";
        public const string MaterialsFolder = Root + "/Materials";
        public const string ConfigsFolder = Root + "/Configs";
        public const string WeaponConfigsFolder = ConfigsFolder + "/Weapons";
        public const string EnemyConfigsFolder = ConfigsFolder + "/Enemies";
        public const string WaveConfigsFolder = ConfigsFolder + "/Waves";
        public const string AnimatorsFolder = Root + "/Animators";
        public const string PrefabsFolder = Root + "/Prefabs";
        public const string ScenesFolder = Root + "/Scenes";

        public const string FogMaterial = FogMaterialFolder + "/RadialFog.mat";
        public const string FogSettings = ConfigsFolder + "/FogSettings.asset";

        public const string PlayerAnimator = AnimatorsFolder + "/PlayerAnimator.controller";
        public const string EnemyAnimator = AnimatorsFolder + "/EnemyAnimator.controller";

        public const string RevolverConfig = WeaponConfigsFolder + "/Revolver.asset";
        public const string KnifeConfig = WeaponConfigsFolder + "/Knife.asset";

        public const string BanditConfig = EnemyConfigsFolder + "/Bandit.asset";
        public const string BruiserConfig = EnemyConfigsFolder + "/Bruiser.asset";
        public const string BossConfig = EnemyConfigsFolder + "/Boss.asset";

        public const string WaveOneConfig = WaveConfigsFolder + "/Wave_1.asset";
        public const string WaveTwoConfig = WaveConfigsFolder + "/Wave_2.asset";
        public const string WaveThreeConfig = WaveConfigsFolder + "/Wave_3.asset";

        public const string PlayerPrefab = PrefabsFolder + "/Player.prefab";
        public const string EnemyPrefab = PrefabsFolder + "/Enemy.prefab";

        public const string ArenaScene = ScenesFolder + "/Arena.unity";
        public const string ArenaNavMesh = ScenesFolder + "/Arena_NavMesh.asset";
    }
}
