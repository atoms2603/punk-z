using UnityEngine;

namespace Games
{
    public class EnemyMoveState : MoveState
    {
        private float stopDistance = 1f;

        private Transform target;

        private EnemyController _enemyController;
        public EnemyMoveState(EnemyController enemyController) : base(enemyController)
        {
            _enemyController = _controller as EnemyController;
        }

        public override void OnEnter()
        {
            target = _enemyController.PlayerTransform;
            _enemyController.PlayMoveAnimation();
        }

        public override void OnExit()
        {
            target = null;
            _enemyController.SetVelocity(Vector2.zero);
        }

        public override void OnUpdate()
        {
            if (target == null)
            {
                _enemyController.ChangeState(StateType.Idle);
                return;
            }
            ChasePlayer();
        }

        private void ChasePlayer()
        {
            Vector3 direction = target.position - _enemyController.transform.position;
            direction.z = 0f;

            if (direction.magnitude <= stopDistance)
            {
                _enemyController.ChangeState(StateType.Attack);
                return;
            }

            // Move toward player
            Vector3 moveDir = direction.normalized;

            _enemyController.SetVelocity(moveDir * speed);
            TurnByDirection(moveDir.x);
        }
    }
}