using Core.StateMachine;
using Cysharp.Threading.Tasks;
using UnityEngine;

namespace Games
{
    public class HitState : StateBase
    {
        private float _hitDuration = 0.2f;
        private float _timer;

        private bool _isHitProcessed = false;
        public HitState(ObjectController controller) : base(controller)
        {
        }

        public override void OnEnter()
        {
            _timer = 0;
            _isHitProcessed = true;
            _controller.PlayHitAnimation();
            // TODO: Disable other state transitions during hit
            //_controller.ChangeStateTransitionHandling(false);
            _ = PlayHitColor(0.2f);
        }

        public override void OnExit()
        {
            _isHitProcessed = false;
        }

        public override void OnUpdate()
        {
            _timer += Time.deltaTime;
            if (_timer >= _hitDuration)
            {
                _isHitProcessed = false;
                // TODO: Disable other state transitions during hit
                //_controller.ChangeStateTransitionHandling(true);
                _controller.ChangeState(StateType.Idle);
            }
        }

        public override bool CanTransitionTo(IState next)
        {
            return !_isHitProcessed;
        }

        private async UniTask PlayHitColor(float duration)
        {
            _controller.ChangeColorEffect(true);
            await UniTask.WaitForSeconds(duration);
            _controller.ChangeColorEffect(false);
        }
    }
}