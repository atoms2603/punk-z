namespace Core.StateMachine
{
    public class StateMachine
    {
        private IState currentState;

        public void ChangeState(IState newState, bool isForce = false)
        {
            if (currentState == null)
            {
                currentState = newState;
                currentState.OnEnter();
                return;
            }

            if (isForce)
            {
                currentState?.OnExit();
                currentState = newState;
                currentState.OnEnter();
                return;
            }

            if (newState == currentState)
                return;

            if (!currentState.CanTransitionTo(newState))
                return;

            currentState?.OnExit();

            currentState = newState;
            currentState.OnEnter();
        }

        public void Update()
        {
            currentState?.OnUpdate();
        }
    }
}