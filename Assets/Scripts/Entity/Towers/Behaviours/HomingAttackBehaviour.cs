using Core.Contract;
using Entity.Towers.Contracts;
using UnityEngine;

namespace Entity.Towers.Behaviours
{
    public sealed class HomingAttackBehaviour : IAttackBehaviour
    {
        private ITower _tower;
        private Transform _shootPoint;
        private ITimeService _timeService;
        
        public void Init(ITower tower, ITimeService timeService)
        {
            _tower = tower;
            _timeService = timeService;
        }

        public void Shoot(AttackContext context)
        {
            var projectile = Object.Instantiate(_tower.ProjectilePrefab, _tower.ShootPoint.position + Vector3.up * 1.5f, Quaternion.identity);
            projectile.SetTargetTransform(context.Target.transform);
            projectile.Init(_timeService, context.SpeedProjectile);
        }
    }
}