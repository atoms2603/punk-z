using Core.Inputs;
using Core.StateMachine;
using UnityEngine;

namespace Games
{
public class DashState : StateBase
    {
        [SerializeField] private float _dashSpeed = 8f;
        [SerializeField] private float _dashDuration = 0.2f;
        [SerializeField] private float _dashCooldown = 0.5f;
        private float _timer;
        private float _cooldownTimer;
        private bool _isDashing;
        private bool _isOnCooldown;

        public bool IsOnCooldown => _isOnCooldown;

        public DashState(ObjectController controller) : base(controller)
        {
        }

        public void StartCooldown()
        {
            _isOnCooldown = true;
            _cooldownTimer = _dashCooldown;
        }

        public override bool CanTransitionTo(IState next)
        {
            if (_isOnCooldown)
                return false;

            if (_isDashing)
            {
                var nextType = next.GetType().Name;
                if (nextType == nameof(DashState))
                    return false;
                return true;
            }

            return true;
        }

        public override void OnEnter()
        {
            _controller.Health.StartInvincibility(_dashDuration);
            _timer = 0f;
            _isDashing = true;
            _controller.MoveTo(Vector3.zero);
            _controller.PlayDashAnimation();
            StartCooldown();
        }

        public override void OnExit()
        {
            _timer = 0f;
            _isDashing = false;
        }

        public override void OnUpdate()
        {
            if (_isOnCooldown)
            {
                _cooldownTimer -= Time.deltaTime;
                if (_cooldownTimer <= 0)
                {
                    _isOnCooldown = false;
                    _cooldownTimer = 0f;
                }
            }

            _timer += Time.deltaTime;
            if (_timer >= _dashDuration)
            {
                _isDashing = false;
                _controller.MoveTo(Vector3.zero);
                _controller.ChangeState(StateType.Idle);
                return;
            }

            Dash();
        }

        private void Dash()
        {
            Vector3 dashDir = GetDashDirection();
            _controller.MoveTo(dashDir * _dashSpeed);
        }

        private Vector3 GetDashDirection()
        {
            // Get raw WASD input
            float horizontal = InputReader.GetAxis(InputType.MoveLeft, InputType.MoveRight);
            float vertical = InputReader.GetAxis(InputType.MoveDown, InputType.MoveUp);

            Vector3 inputDir = new Vector3(horizontal, vertical, 0f);

            // If player is holding WASD → dash in that direction
            if (inputDir.sqrMagnitude > 0.01f)
                return inputDir.normalized;

            // Otherwise → dash based on current facing direction
            return GetFacingDirection();
        }

        private Vector3 GetFacingDirection()
        {
            float xDir = Mathf.Sign(_controller.transform.localScale.x);
            return new Vector3(xDir, 0f, 0f);
        }
    }
}