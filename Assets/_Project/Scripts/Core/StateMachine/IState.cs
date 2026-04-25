namespace Core.StateMachine
{
    public interface IState
    {
        bool CanTransitionTo(IState next);
        void OnEnter();
        void OnExit();
        void OnUpdate();
    }
}