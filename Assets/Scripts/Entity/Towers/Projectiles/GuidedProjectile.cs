using UnityEngine;
using Entity.Towers.Contracts;

public class GuidedProjectile : Projectile
{
	[SerializeField] private int m_damage = 10;
	
	protected override int Damage => m_damage;
	
	protected override void Movement()
	{
		if (Target == null)
		{
			IsDestroyed = true;
			return;
		}

		var direction = (Target.transform.position - transform.position).normalized;
		transform.Translate(direction * Speed * TimeService.DeltaTime, Space.World);
	}

	void OnTriggerEnter(Collider other)
	{
		var monster = other.gameObject.GetComponent<Monster>();
		if (monster == null)
			return;

		MonstersToHit.Add(monster);
	}
}