using UnityEngine;

namespace Entity.Towers.Contracts
{
    public interface ITower
    {
        Transform TowerTransform { get; }
        Transform ShootPoint { get; }
        float ShootInterval { get; }
        float RangeAttack { get; }
        float SpeedRotation { get; }
        float SpeedProjectile { get; }
        Projectile ProjectilePrefab { get; }
    }
}