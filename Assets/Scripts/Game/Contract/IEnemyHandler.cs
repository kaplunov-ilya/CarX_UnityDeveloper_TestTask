using UnityEngine;

namespace Game.Contract
{
    public interface IEnemyHandler
    {
        Monster GetMonster(float range, Vector3 position);
    }
}