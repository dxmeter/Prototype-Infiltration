
// Classe de base commune à tous les états du garde, contenant la référence au GuardController.
public abstract class GuardBaseState : IState
{
    protected readonly GuardController Guard;
    protected GuardBaseState(GuardController guard) => Guard = guard;
    public abstract void Enter();
    public abstract void Tick();
    public abstract void Exit();
}
