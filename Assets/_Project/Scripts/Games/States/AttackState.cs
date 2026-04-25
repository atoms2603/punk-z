using Core.Inputs;
using Core.StateMachine;
using UnityEngine;

namespace Games
{
    public class AttackState : StateBase
    {
        [SerializeField] protected float _attackDuration = 0.4f;
        [SerializeField] protected float _comboWindow = 0.15f;
        [SerializeField] protected float _damage = 2f;
        protected float _timer;

        protected float _maxAttackCount = 3;
        protected int _attackCount;

        protected bool _isAttacking;

        public float Damage => _damage;

        public AttackState(ObjectController controller) : base(controller)
        {
        }

        public override void OnEnter()
        {
            _isAttacking = true;
            _timer = 0f;
            _attackCount = 1;
            _controller.MoveTo(Vector3.zero);
            _controller.PlayAttackAnimation(_attackCount);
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

            if (InputReader.IsPressedDown(InputType.Dash))
            {
                _controller.ChangeState(StateType.Dash, true);
                return;
            }

            if (_timer >= _comboWindow && InputReader.IsPressedDown(InputType.Attack))
            {
                _timer = 0f;
                _attackCount++;

                if (_attackCount > _maxAttackCount)
                    _attackCount = 1;

                _controller.PlayAttackAnimation(_attackCount);
            }

            if (_timer >= _attackDuration)
            {
                _isAttacking = false;
                _controller.ChangeState(StateType.Idle);
            }
        }

        public override bool CanTransitionTo(IState next)
        {
            var nextType = next.GetType().Name;

            if (nextType == nameof(DashState))
                return true;

            if (nextType == nameof(HitState))
                return true;

            if (nextType == nameof(DieState))
                return true;

            return !_isAttacking;
        }
    }
}