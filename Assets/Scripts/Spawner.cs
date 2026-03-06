using System;
using UnityEngine;
using Core;
using Core.Contract;
using Game;

public class Spawner : MonoBehaviour, IDisposable
{
	[SerializeField] private float _interval = 3;
	[SerializeField] private GameObject _moveTarget;
	[SerializeField] private Monster _monsterPrefab;

	private float _timer = 0;

	private ITimeService _timeService;
	private GameModel _gameModel;

	public void Init(ITimeService timeService, GameModel gameModel)
	{
		_timeService = timeService;
		_gameModel = gameModel;

		_timeService.Tick += Tick;
	}

	private void Tick(ECombatPhase phase)
	{
		if(phase != ECombatPhase.PostProcess)
			return;

		TrySpawn();
	}

	private void TrySpawn()
	{
		_timer += _timeService.DeltaTime;
		
		if (_timer > _interval)
		{
			_timer = 0;
			
			var newMonster = Instantiate(_monsterPrefab);
			newMonster.transform.position = transform.position;
			newMonster.MoveTarget = _moveTarget;
			newMonster.Init(_timeService);
			
			_gameModel.Monsters.Add(newMonster);
		}
	}
	
	public void Dispose()
	{
		_timeService.Tick -= Tick;
	}
}