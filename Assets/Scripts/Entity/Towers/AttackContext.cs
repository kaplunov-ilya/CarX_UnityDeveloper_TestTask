using UnityEngine;

namespace Entity.Towers
{
    public readonly struct AttackContext
    {
        public AttackContext(Monster target, Vector3 leadPosition, float speedProjectile)
        {
            Target = target;
            LeadPosition = leadPosition;
            SpeedProjectile = speedProjectile;
        }

        public Monster Target { get; } 
        public Vector3 LeadPosition { get; }
        public float SpeedProjectile { get; }
    }
}