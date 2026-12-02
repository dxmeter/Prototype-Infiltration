using System.Runtime.CompilerServices;
using UnityEngine;
using UnityEngine.AI;

public class GuardPatrolState : GuardBaseState
{
    private float _timer = 0;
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
        if (Guard.CanSeeTarget())
        {
            Guard.SwitchToAlert();
            return;
        }

        if (Guard.HasReachedCurrentDestination() == true)
        {
            _timer += Time.deltaTime;
            if (_timer >= Guard.WaypointWaitTime)
            {
                Guard.AdvanceToNextWaypoint();
                _timer = 0;

                _currentWaypoint = Guard.GetCurrentWaypoint();
                if (_currentWaypoint == null)
                    return;

                Guard.MoveTo(_currentWaypoint.position);

            }
        }
    }

    public override void Exit()
    {
        _timer = 0;
    }
}
