using Core.StateMachine;

namespace Games
{
    public class EnemyDieState : DieState
    {
        private EnemyController _enemyController;

        public EnemyDieState(EnemyController enemyController) : base(enemyController)
        {
            _enemyController = _controller as EnemyController;
        }

        public override void OnEnter()
        {
            _enemyController.ChangeStateTransitionHandling(false);
            base.OnEnter();
        }
    }
}