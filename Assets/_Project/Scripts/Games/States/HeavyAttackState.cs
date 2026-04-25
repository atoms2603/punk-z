using Core.Inputs;
using Core.StateMachine;
using UnityEngine;

namespace Games
{
    public class HeavyAttackState : StateBase
    {
        [SerializeField] private float _attackDuration = 0.8f;
        [SerializeField] private float _damage = 5f;
        [SerializeField] private float _knockbackForce = 10f;
        private float _timer;
        private bool _isAttacking;

        public HeavyAttackState(ObjectController controller) : base(controller)
        {
        }

        public override void OnEnter()
        {
            _isAttacking = true;
            _timer = 0f;
            _controller.MoveTo(Vector3.zero);
            _controller.PlayAttackAnimation(100);
        }

        public override void OnExit()
        {
            _isAttacking = false;
            _timer = 0f;
        }

        public override void OnUpdate()
        {
            if (!_isAttacking)
                return;

            _timer += Time.deltaTime;

            if (_timer >= _attackDuration)
            {
                _isAttacking = false;
                _controller.ChangeState(StateType.Idle);
            }
        }

        public override bool CanTransitionTo(IState next)
        {
            return !_isAttacking;
        }

        public float GetDamage() => _damage;
        public float GetKnockback() => _knockbackForce;
    }
}