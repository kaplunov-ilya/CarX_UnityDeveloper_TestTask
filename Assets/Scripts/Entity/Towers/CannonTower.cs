using UnityEngine;
using Entity.Towers;
using Entity.Towers.Behaviours;
using Entity.Towers.Supports;

public class CannonTower : TowerAbstract
{
    private readonly TargetInfo _targetInfo = new();

    private TargetTracker _targetTracker;
    
    private bool _isAiming = false;
    private float _invRotationSpeed;
    
    protected override Vector3 EnemyPositionForCheck => _targetInfo.LeadPosition;
    
    protected override void Init()
    {
        _targetTracker = new(gameObject.transform, ShootPoint, SpeedRotation);
        
        _invRotationSpeed = 1f / SpeedRotation;

        AttackBehaviour = new PredictAttackBehaviour();
        AttackBehaviour.Init(this, TimeService);
    }

    protected override void Movement()
    {
        if(Monster == null)
            return;

        if (Vector3.Distance(transform.position, Monster.transform.position) > RangeAttack)
            return;
    
        Visualize();
        
        _targetTracker.Track(_targetInfo.LeadPosition, TimeService.DeltaTime);
    }

    protected override void Decision()
    {
        ReloadBehaviour.SetDeltaTime(TimeService.DeltaTime);
        GetMonster();
    
        if(Monster == null)
            return;
    
        if (!ReloadBehaviour.IsReload)
        {
            _targetInfo.LeadPosition = Monster.transform.position;
            return;
        }

        if (_isAiming)
            return;
        
        CalculatePredict();
    }
    
    protected override void Execute()
    {
        Shoot();
    }

    // Решил оставить здесь, ибо эти данные нужны для нескольких классов, для которых центральным является этот
    private void CalculatePredict()
    {
        bool tryGettingPosition = TurretAimPredictor.GetPredictPosition(
            towerPos: ShootPoint.position,
            towerForward: transform.forward,
            bulletSpeed: SpeedProjectile,
            invRotationSpeed: _invRotationSpeed,
            enemyPos: Monster.transform.position,
            enemyVel: Monster.ActualVelocity,
            aimPosition: out var aimPosition,
            launchDelay: TimeService.DeltaTime);

        if (tryGettingPosition)
        {
            // Если точка упреждения выходит за радиус поражения, то считаем предикт невалидным
            if (Vector3.Distance(ShootPoint.position, aimPosition) > RangeAttack)
            {
                _targetInfo.LeadPosition = Monster.transform.position;
                _isAiming = false;
                Monster = null;
                return;
            }
            
            _targetInfo.LeadPosition = new Vector3(
                aimPosition.x,
                Monster.transform.position.y,  // Y врага
                aimPosition.z
                );
            _targetInfo.Monster = Monster;
            _isAiming = true;
        }
        else
        {
            _targetInfo.LeadPosition = Monster.transform.position;
            _isAiming = false;
        }
    }

    private void Shoot()
    {
        if (CanBeShoot()) 
            return;
        
        AttackBehaviour.Shoot(new(Monster, _targetInfo.LeadPosition, SpeedProjectile));

        ReloadBehaviour.Reload();
        _isAiming = false;
    }

    private bool CanBeShoot()
    {
        if(!ReloadBehaviour.IsReload || !_isAiming)
            return true;

        if (Monster == null || _targetInfo.Monster != Monster || Vector3.Distance(ShootPoint.position, _targetInfo.LeadPosition) > RangeAttack)
        {
            _isAiming = false;
            Monster = null;
            return true;
        }

        return !_targetTracker.IsLookingAt(_targetInfo.LeadPosition);
    }

    private void Visualize()
    {
        Debug.DrawRay(transform.position, transform.forward * 5f, Color.blue);
        Debug.DrawLine(transform.position, Monster.transform.position, Color.red);
    
        // Жёлтая — именно ActualVelocity, нормализованная для наглядности
        Debug.DrawRay(Monster.transform.position, Monster.ActualVelocity.normalized * 3f, Color.yellow);
    
        // Белая — куда смотрит враг
        Debug.DrawRay(Monster.transform.position, Monster.transform.forward * 3f, Color.white);
        
        Debug.DrawRay(_targetInfo.LeadPosition, Vector3.up,    Color.green);
        Debug.DrawRay(_targetInfo.LeadPosition, Vector3.right, Color.green);
        Debug.DrawRay(_targetInfo.LeadPosition, Vector3.forward, Color.green);
    }

    private sealed class TargetInfo
    {
        public Monster Monster { get; set; }
        public Vector3 LeadPosition { get; set; }
    }
}