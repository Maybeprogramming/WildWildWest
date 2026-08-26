namespace WildWildWest.Core.Animation
{
    /// <summary>
    /// Animator parameter names shared by the runtime driver and the controller
    /// generator, so a rename cannot silently break the graph.
    /// </summary>
    public static class AnimationParameterNames
    {
        public const string Speed = "Speed";
        public const string Attack = "Attack";
        public const string Hit = "Hit";
        public const string Die = "Die";
    }
}
