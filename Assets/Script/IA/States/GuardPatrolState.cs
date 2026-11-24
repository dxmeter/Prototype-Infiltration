using System.Runtime.CompilerServices;
using UnityEngine;
using UnityEngine.AI;

public class GuardPatrolState : GuardBaseState
{
    private float _timer = 0;
    private float _breakDuration = 3f;
    private Transform _currentWaypoint;

    public GuardPatrolState(GuardController guard) : base(guard)
    {
    }

    public override void Enter()
    {
        _currentWaypoint = Guard.GetCurrentWaypoint();

        if (_currentWaypoint != null)
        {
            Guard.MoveTo(_currentWaypoint.position);
        }
    }

    public override void Tick()
    {
        if (Guard.HasReachedCurrentDestination() == true)
        {
            _timer += Time.deltaTime;
            if (_timer >= _breakDuration)
            {
                Guard.AdvanceToNextWaypoint();
                _timer = 0;

                _currentWaypoint = Guard.GetCurrentWaypoint();
                if (_currentWaypoint == null)
                    return;
            }
        }

        if (Guard.CanSeeTarget())
            Guard.IsTargetInAttackRange();
        else
            Guard.HasLostTargetTimeout();
    }

    public override void Exit()
    {
    }
}
