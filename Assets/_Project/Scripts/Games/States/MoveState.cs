using Core.Inputs;
using Core.StateMachine;
using UnityEngine;

namespace Games
{
    public class MoveState : StateBase
    {
        [SerializeField] protected float speed = 5f;
        private Vector3 inputDirection;

        public MoveState(ObjectController controller) : base(controller)
        {
        }

        public override void OnEnter()
        {
            if (inputDirection == null)
            {
                inputDirection = Vector3.zero;
            }

            _controller.PlayMoveAnimation();
        }

        public override void OnExit()
        {
        }

        public override void OnUpdate()
        {
            float horizontal = InputReader.GetAxis(InputType.MoveLeft, InputType.MoveRight);
            float vertical = InputReader.GetAxis(InputType.MoveDown, InputType.MoveUp);

            inputDirection = new Vector3(horizontal, vertical, 0f);

            if (inputDirection.sqrMagnitude > 0.01f)
            {
                _controller.MoveTo(inputDirection.normalized * speed);
                TurnByDirection(inputDirection.x);
            }
            else
            {
                _controller.ChangeState(StateType.Idle);
            }
        }

        protected virtual void TurnByDirection(float xDirection)
        {
            if (Mathf.Abs(xDirection) > 0.01f)
            {
                float scaleX = xDirection < 0f ? -1f : 1f;
                _controller.transform.localScale = new Vector3(scaleX, 1f, 1f);
            }
        }

        public override bool CanTransitionTo(IState next)
        {
            var nextType = next.GetType().Name;

            if (nextType == nameof(DashState))
                return true;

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