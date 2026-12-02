using UnityEngine;

public class GuardAlertState : GuardBaseState
{
    public GuardAlertState(GuardController guard) : base(guard)
    {
    }

    public override void Enter()
    {
        Guard.MoveTo(Guard.LastKnownPosition);
    }

    public override void Tick()
    {
        if (Guard.CanSeeTarget())
        {
            if (Guard.IsTargetInAttackRange())
            {
                Guard.StopMoving();
                Guard.SwitchToShooting();
            }
            else
                Guard.MoveTo(Guard.Target.position);
        }
        else if (!Guard.CanSeeTarget() && Guard.HasLostTargetTimeout())
            Guard.SwitchToPatrol();
    }

    public override void Exit()
    {
        // évite les déplacement résiduels après le changement d'état
        Guard.StopMoving();
    }
}