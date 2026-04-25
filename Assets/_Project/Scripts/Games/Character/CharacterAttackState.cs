using Core.Inputs;
using Core.StateMachine;
using UnityEngine;

namespace Games
{
    public class CharacterAttackState : AttackState
    {
        private CharacterController _characterController;
        private AttackState _baseAttackState;

        public CharacterAttackState(CharacterController characterController, AttackState baseAttackState) : base(characterController)
        {
            _characterController = characterController;
            _baseAttackState = baseAttackState;
        }

        public override void OnEnter()
        {
            _isAttacking = true;
            _timer = 0f;
            _attackCount = 1;
            _characterController.MoveTo(Vector3.zero);
            _characterController.PlayAttackAnimation(_attackCount);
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
                _characterController.ChangeState(StateType.Dash, true);
                return;
            }

            if (_timer >= 0.15f && InputReader.IsPressedDown(InputType.Attack))
            {
                _timer = 0f;
                _attackCount++;

                if (_attackCount > 3)
                    _attackCount = 1;

                _characterController.PlayAttackAnimation(_attackCount);
            }

            if (_timer >= 0.4f)
            {
                _isAttacking = false;
                _characterController.ChangeState(StateType.Idle);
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

        public float GetDamage()
        {
            return _baseAttackState?.Damage ?? 2f;
        }
    }
}