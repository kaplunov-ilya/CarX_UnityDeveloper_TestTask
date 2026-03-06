using UnityEngine;
using Entity.Towers;
using Entity.Towers.Behaviours;

public class SimpleTower : TowerAbstract
{
	protected override void Init()
	{
		AttackBehaviour = new HomingAttackBehaviour();
		AttackBehaviour.Init(this, TimeService);
	}
	
	protected override void Decision()
	{
		ReloadBehaviour.SetDeltaTime(TimeService.DeltaTime);
		GetMonster();
	}

	protected override void Execute()
	{
		if (ProjectilePrefab == null || Monster == null || !ReloadBehaviour.IsReload)
			return;
		
		if (Vector3.Distance(transform.position, Monster.transform.position) > RangeAttack)
			return;
		
		AttackBehaviour.Shoot(new(Monster, Monster.transform.position, SpeedProjectile));
		
		ReloadBehaviour.Reload();
	}
}