using Entity.Towers.Contracts;
using UnityEngine;

public class CannonProjectile : Projectile
{
    [SerializeField] private int m_damage = 10;

    protected override int Damage => m_damage;

    protected override void Movement()
    {
        var translation = transform.forward * (Speed * TimeService.DeltaTime);
        transform.Translate(translation, Space.World);
    }

    private void OnTriggerEnter(Collider other)
    {
        var monster = other.gameObject.GetComponent<Monster>();
        if (monster == null)
            return;
        
        MonstersToHit.Add(monster);
    }
}