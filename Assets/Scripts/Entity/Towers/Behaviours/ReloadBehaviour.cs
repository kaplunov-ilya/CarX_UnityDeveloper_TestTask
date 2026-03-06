using Entity.Towers.Contracts;

namespace Entity.Towers.Behaviours
{
    public sealed class ReloadBehaviour : IReloadBehaviour
    {
        private float _reloadTimeMax = 2;
        private float _reloadTimeNow;
        
        public bool IsReload { get; private set; }

        public void SetMaxReloadTime(float time)
        {
            _reloadTimeMax = time;
        }
        
        public void SetDeltaTime(float deltaTime)
        {
            _reloadTimeNow += deltaTime;

            if (_reloadTimeNow > _reloadTimeMax)
                IsReload = true;
        }

        public void Reload()
        {
            IsReload = false;
            _reloadTimeNow = 0;
        }
    }
}