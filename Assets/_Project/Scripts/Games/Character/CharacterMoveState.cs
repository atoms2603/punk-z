using Core.Inputs;
using Core.StateMachine;
using UnityEngine;

namespace Games
{
    public class CharacterMoveState : MoveState
    {
        private Vector3 inputDirection;

        private CharacterController _characterController;
        public CharacterMoveState(CharacterController characterController) : base(characterController)
        {
            _characterController = _controller as CharacterController;
        }

        public override void OnEnter()
        {
            if (inputDirection == null)
            {
                inputDirection = Vector3.zero;
            }

            _characterController.PlayMoveAnimation();
        }

        public override void OnExit()
        {
        }

        public override void OnUpdate()
        {
            if (InputReader.IsPressedDown(InputType.Dash))
            {
                if (_characterController.CheckDashAvailability())
                {
                    _characterController.ChangeState(StateType.Dash, true);
                    return;
                }
            }

            float horizontal = InputReader.GetAxis(InputType.MoveLeft, InputType.MoveRight);
            float vertical = InputReader.GetAxis(InputType.MoveDown, InputType.MoveUp);
            if (horizontal == 0 && vertical == 0)
            {
                _characterController.MoveTo(Vector3.zero);
                _characterController.ChangeState(StateType.Idle);
                return;
            }

            ManualMovement(horizontal, vertical);
        }

        private void ManualMovement(float horizontal, float vertical)
        {
            inputDirection.x = horizontal;
            inputDirection.y = vertical;

            _characterController.MoveTo(inputDirection * speed);

            TurnByDirection(inputDirection.x);
        }

        public override bool CanTransitionTo(IState next)
        {
            var nextType = next.GetType().Name;

            if (nextType == nameof(DashState))
                return _characterController.CheckDashAvailability();

            if (nextType == nameof(AttackState))
                return true;

            if (nextType == nameof(HitState))
                return true;

            if (nextType == nameof(DieState))
                return true;

            return true;
        }
    }
}