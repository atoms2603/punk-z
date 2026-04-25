namespace Games
{
    public class IdleState : StateBase
    {
        public IdleState(ObjectController controller) : base(controller)
        {
        }

        public override void OnEnter()
        {
            _controller.PlayIdleAnimation();
        }

        public override void OnExit()
        {
        }

        public override void OnUpdate()
        {
        }
    }
}