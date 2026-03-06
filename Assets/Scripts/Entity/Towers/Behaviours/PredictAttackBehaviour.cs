using Core.Contract;
using Entity.Towers.Contracts;
using UnityEngine;

namespace Entity.Towers.Behaviours
{
    public sealed class PredictAttackBehaviour : IAttackBehaviour
    {
        private ITower _tower;
        private ITimeService _timeService;
        
        public void Init(ITower tower, ITimeService timeService)
        {
            _tower = tower;
            _timeService = timeService;
        }
        
        public void Shoot(AttackContext context)
        {
            Vector3 dirToLead = (context.LeadPosition - _tower.ShootPoint.position).normalized;
            var projectile = Object.Instantiate(_tower.ProjectilePrefab, _tower.ShootPoint.position, Quaternion.LookRotation(dirToLead));
            projectile.Init(_timeService, context.SpeedProjectile);
        }
    }
}