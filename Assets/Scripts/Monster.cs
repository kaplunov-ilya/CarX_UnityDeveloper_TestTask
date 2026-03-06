using System;
using UnityEngine;
using Core;
using Core.Contract;

public class Monster : MonoBehaviour, IDisposable
{
	[SerializeField] private int m_maxHP = 30;

	[field: SerializeField] public float Speed { get; private set; } = 5f;

	private ITimeService _timeService;
	private Vector3 _previousPosition;

	public GameObject MoveTarget { get; set; }
	public int Hp { get; private set; }
	public bool IsAlive { get; private set; } = true;
	public Vector3 ActualVelocity { get; private set; }
	
	
	public void Init(ITimeService timeService)
	{
		_timeService = timeService;
		Hp = m_maxHP;

		_timeService.Tick += Tick;
	}

	public void SetAlive(bool isAlive)
	{
		IsAlive = isAlive;
	}

	public void TakeDamage(int damage)
	{
		Hp -= damage;
		
		if (Hp <= 0)
			SetAlive(false);
	}

	private void Tick(ECombatPhase combatPhase)
	{
		switch (combatPhase)
		{
			case ECombatPhase.Movement:
				Movement();
				break;
			case ECombatPhase.Execution:
				Execute();
				break;
		}
	}

	private void Movement()
	{
		if (MoveTarget is null)
			return;
		
		_previousPosition = transform.position;
		
		transform.position = Vector3.MoveTowards(
			transform.position,
			MoveTarget.transform.position,
			Speed * _timeService.DeltaTime
			);
		
		ActualVelocity = (transform.position - _previousPosition) / _timeService.DeltaTime;
	}

	private void Execute()
	{
		if (Vector3.Distance(transform.position, MoveTarget.transform.position) <= 0.03f)
		{
			Dispose();
			SetAlive(false);
		}
	}

	public void Dispose()
	{
		_timeService.Tick -= Tick;
	}
}