namespace Entity.Towers.Contracts
{
    public interface IReloadBehaviour
    {
        bool IsReload { get; }
        void SetMaxReloadTime(float time);
        void SetDeltaTime(float deltaTime);
        void Reload();
    }
}