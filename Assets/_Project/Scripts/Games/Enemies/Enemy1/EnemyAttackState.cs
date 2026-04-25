using Core.StateMachine;
using UnityEngine;

namespace Games
{
    public class EnemyAttackState : AttackState
    {
        private float _attackCooldown = 0.8f;
        private float _attackTimer;
        private bool _isAttacking;

        private Transform _player;


        private EnemyController _enemyController;
        public EnemyAttackState(EnemyController enemyController) : base(enemyController)
        {
            _enemyController = _controller as EnemyController;
        }

        public override void OnEnter()
        {
            _isAttacking = true;
            _attackTimer = 0f;

            _player = _enemyController.PlayerTransform;
            _enemyController.SetVelocity(Vector3.zero);
            _enemyController.PlayAttackAnimation(1);
        }

        public override void OnExit()
        {
            _isAttacking = false;
            _attackTimer = 0f;
        }

        public override void OnUpdate()
        {
            if (_player == null)
            {
                _isAttacking = false;
                _enemyController.ChangeState(StateType.Idle);
                return;
            }

            _attackTimer += Time.deltaTime;
            if (_attackTimer >= _attackCooldown)
            {
                _isAttacking = false;
                _enemyController.ChangeState(StateType.Idle);
            }
        }

        public override bool CanTransitionTo(IState next)
        {
            return !_isAttacking;
        }
    }
}