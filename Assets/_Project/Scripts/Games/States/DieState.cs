using Core.StateMachine;

namespace Games
{
    public class DieState : StateBase
    {
        public DieState(ObjectController enemyController) : base(enemyController)
        {
        }

        public override void OnEnter()
        {
            _controller.PlayDieAnimation();
        }

        public override void OnExit()
        {
        }

        public override void OnUpdate()
        {
        }

        public override bool CanTransitionTo(IState next)
        {
            return false;
        }
    }
}