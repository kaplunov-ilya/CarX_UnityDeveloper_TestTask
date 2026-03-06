using System.Collections.Generic;
using Entity.Towers;

namespace Game
{
    public sealed class GameModel
    {
        public readonly List<Monster> Monsters = new List<Monster>();
        public readonly List<TowerAbstract> Towers = new List<TowerAbstract>();
    }
}