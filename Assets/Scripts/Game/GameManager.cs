using Core;

namespace Game
{
    public sealed class GameManager
    {
        private readonly GameModel _gameModel;
        private readonly TimeService _timeService;
        
        public GameManager(GameModel gameModel, TimeService timeService)
        {
            _gameModel = gameModel;
            _timeService = timeService;
        }

        public void StartGame()
        {
            _timeService.SetPhaseGame(true);
        }
    }
}