using System;
using System.Collections.Generic;
using System.Linq;
using Core;
using Core.Contract;
using Game.Contract;
using UnityEngine;
using Object = UnityEngine.Object;

namespace Game
{
    public sealed class EnemyHandler : IEnemyHandler, IDisposable
    {
        private readonly GameModel _gameModel;
        private readonly ITimeService _timeService;

        private readonly List<Monster> _diedMonster = new();

        public EnemyHandler(GameModel gameModel, ITimeService timeService)
        {
            _gameModel = gameModel;
            _timeService = timeService;

            _timeService.Tick += Tick;
        }
        
        public Monster GetMonster(float range, Vector3 position)
        {
            var monster = _gameModel.Monsters.FirstOrDefault(m => Vector3.Distance(m.transform.position, position) <= range);
            return monster;
        }

        private void Tick(ECombatPhase phase)
        {
            if(phase != ECombatPhase.PostProcess)
                return;

            foreach (var monster in _gameModel.Monsters)
            {
                if (monster.IsAlive) 
                    continue;
                
                _diedMonster.Add(monster);
                monster.Dispose();
                Object.Destroy(monster.gameObject);
            }
            
            _gameModel.Monsters.RemoveAll(m => _diedMonster.Contains(m));
            _diedMonster.Clear();
        }

        public void Dispose()
        {
            _timeService.Tick -= Tick;
        }
    }
}