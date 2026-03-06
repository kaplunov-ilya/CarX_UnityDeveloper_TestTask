using System.Collections.Generic;
using Entity.Towers;
using Entity.Towers.Behaviours;
using Game;
using UnityEngine;

namespace Core
{
    public sealed class EntryPoint : MonoBehaviour
    {
        [SerializeField] private TimeService _timeService;
        [SerializeField] private Spawner _spawner;

        [SerializeField] private List<TowerAbstract> _towers;

        private void Start()
        {
            var gameModel = new GameModel();
            var gameManager = new GameManager(gameModel, _timeService);
            var enemyHandler = new EnemyHandler(gameModel, _timeService);
            
            gameModel.Towers.AddRange(_towers);
            
            _timeService.SetPhaseGame(false);
            
            _spawner.Init(_timeService, gameModel);

            foreach (var tower in _towers)
            {
                tower.Init(_timeService, new ReloadBehaviour(), enemyHandler);
            }
            
            gameManager.StartGame();
        }
    }
}