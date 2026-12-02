using UnityEngine;

public class GuardShootingState : GuardBaseState
{

    private float _timer;
    public GuardShootingState(GuardController guard) : base(guard)
    {
    }

    public override void Enter()
    {
        _timer = 0;
    }

    public override void Tick()
    {
        Guard.FaceTarget();

        if (!Guard.CanSeeTarget() || !Guard.IsTargetInAttackRange())
            Guard.SwitchToAlert();
        else
        {
            _timer += Time.deltaTime;
            if (_timer >= Guard.FireRate)
            {
                Guard.ExecuteShoot();
                _timer = 0;
            }
        }
    }

    public override void Exit()
    {
        // évite les déplacement résiduels après le changement d'état
        Guard.StopMoving();
        _timer = 0;
    }
}
