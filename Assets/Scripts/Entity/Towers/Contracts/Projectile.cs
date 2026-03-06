using System;
using System.Collections.Generic;
using Core;
using Core.Contract;
using UnityEngine;

namespace Entity.Towers.Contracts
{
    public abstract class Projectile : MonoBehaviour, IDisposable
    {
        protected readonly List<Monster> MonstersToHit = new List<Monster>();
        
        protected ITimeService TimeService;
        protected float Speed;

        protected virtual int Damage => 10;
        
        protected Transform Target { get; private set; }
        
        protected bool IsDestroyed { get; set; }

        public void SetTargetTransform(Transform targetTransform)
        {
            Target = targetTransform;
        }
        
        public void Init(ITimeService timeService, float speed)
        {
            TimeService = timeService;
            Speed = speed;
            
            TimeService.Tick += Tick;
        }
        
        private void Tick(ECombatPhase phase)
        {
            switch (phase)
            {
                case ECombatPhase.Movement:
                    Movement();
                    break;
                case ECombatPhase.Execution:
                    HitMonsters(Damage);
                    break;
            }
        }

        protected virtual void Movement(){}
        
        private void HitMonsters(int damage)
        {
            if (IsDestroyed)
            {
                Dispose();
                Destroy(gameObject);
                return;
            }
            
            if(MonstersToHit.Count == 0)
                return;
        
            foreach (var monster in MonstersToHit)
            {
                monster.TakeDamage(damage);
            }
        
            MonstersToHit.Clear();
        
            Dispose();
            // По хорошему сам себя не должен удалять
            Destroy(gameObject);
        }

        public void Dispose()
        {
            TimeService.Tick -= Tick;
        }
    }
}