using Core.Contract;

namespace Entity.Towers.Contracts
{
    public interface IAttackBehaviour
    {
        void Init(ITower tower, ITimeService timeService);
        void Shoot(AttackContext context);
    }
}