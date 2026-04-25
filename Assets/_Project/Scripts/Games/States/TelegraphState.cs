using Core.StateMachine;
using UnityEngine;

namespace Games
{
    public class TelegraphState : StateBase
    {
        [SerializeField] private float _telegraphDuration = 0.5f;
        private float _timer;
        private bool _isInTelegraph;

        public bool IsTelegraphing => _isInTelegraph;

        public TelegraphState(ObjectController controller) : base(controller)
        {
        }

        public override void OnEnter()
        {
            _isInTelegraph = true;
            _timer = 0f;
            _controller.PlayIdleAnimation();
        }

        public override void OnExit()
        {
            _isInTelegraph = false;
            _timer = 0f;
        }

        public override void OnUpdate()
        {
            _timer += Time.deltaTime;
            if (_timer >= _telegraphDuration)
            {
                _isInTelegraph = false;
                _controller.ChangeState(StateType.Attack);
            }
        }

        public override bool CanTransitionTo(IState next)
        {
            var nextType = next.GetType().Name;

            if (nextType == nameof(HitState))
                return true;

            if (nextType == nameof(DieState))
                return true;

            return !_isInTelegraph;
        }
    }

    public class HeavyTelegraphState : StateBase
    {
        [SerializeField] private float _telegraphDuration = 1f;
        private float _timer;
        private bool _isInTelegraph;

        public bool IsTelegraphing => _isInTelegraph;

        public HeavyTelegraphState(ObjectController controller) : base(controller)
        {
        }

        public override void OnEnter()
        {
            _isInTelegraph = true;
            _timer = 0f;
            _controller.PlayIdleAnimation();
        }

        public override void OnExit()
        {
            _isInTelegraph = false;
            _timer = 0f;
        }

        public override void OnUpdate()
        {
            _timer += Time.deltaTime;
            if (_timer >= _telegraphDuration)
            {
                _isInTelegraph = false;
                _controller.ChangeState(StateType.HeavyAttack);
            }
        }

        public override bool CanTransitionTo(IState next)
        {
            var nextType = next.GetType().Name;

            if (nextType == nameof(HitState))
                return true;

            if (nextType == nameof(DieState))
                return true;

            return !_isInTelegraph;
        }
    }
}