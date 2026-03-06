using System;
using Core;
using Core.Contract;
using Entity.Towers.Contracts;
using Game.Contract;
using UnityEngine;

namespace Entity.Towers
{
    public abstract class TowerAbstract : MonoBehaviour, IDisposable, ITower
    {
        [field:SerializeField] public Transform TowerTransform { get; private set; }
        [field:SerializeField] public Transform ShootPoint { get; private set; }
        [field:SerializeField] public float ShootInterval { get; private set; }
        [field:SerializeField] public float RangeAttack { get; private set; }
        [field:SerializeField] public float SpeedRotation { get; private set; }
        [field:SerializeField] public float SpeedProjectile { get; private set; }
        [field:SerializeField] public Projectile ProjectilePrefab { get; private set; }
        
        protected IReloadBehaviour ReloadBehaviour;
        protected IAttackBehaviour AttackBehaviour;
        
        protected ITimeService TimeService;
        protected IEnemyHandler EnemyHandler;
        
        protected Monster Monster;
        
        protected virtual Vector3 EnemyPositionForCheck => Monster.transform.position;

        public void Init(ITimeService timeService, IReloadBehaviour reloadBehaviour, IEnemyHandler enemyHandler)
        {
            TimeService = timeService;
            ReloadBehaviour = reloadBehaviour;
            EnemyHandler = enemyHandler;
            
            TimeService.Tick += Tick;
            
            reloadBehaviour.SetMaxReloadTime(ShootInterval);

            Init();
        }
        
        protected virtual void Init() { }

        protected virtual void Execute() {}

        protected virtual void Decision() {}

        protected virtual void Movement() {}
        
        protected void GetMonster()
        {
            if(Monster == null || Vector3.Distance(ShootPoint.position, EnemyPositionForCheck) > RangeAttack)
                Monster = EnemyHandler.GetMonster(RangeAttack, transform.position);
        }

        private void Tick(ECombatPhase combatPhase)
        {
            switch (combatPhase)
            {
                case ECombatPhase.Movement:
                    Movement();
                    break;
                case ECombatPhase.Decision:
                    Decision();
                    break;
                case ECombatPhase.Execution:
                    Execute();
                    break;
            }
        }

        public void Dispose()
        {
            TimeService.Tick -= Tick;
        }
    }
}