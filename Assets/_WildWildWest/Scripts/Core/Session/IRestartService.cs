namespace WildWildWest.Core.Session
{
    /// <summary>Starts the current run over. How the scene is reloaded is an infrastructure detail.</summary>
    public interface IRestartService
    {
        void Restart();
    }
}
