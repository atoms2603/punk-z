using Core.Inputs;
using Core.UIModule;
using Games.UI.Popup;
using UnityEngine;

namespace Games
{
    [RequireComponent(typeof(Animator))]
    [RequireComponent(typeof(Rigidbody2D))]
    public class CharacterController : ObjectController
    {
        [Header("Attack Info")]
        [SerializeField] private Transform _attackPos;
        [SerializeField] private float _attackRange = 1f;

        protected CharacterAttackState _characterAttackState;
        protected CharacterMoveState _characterMoveState;

        protected override void Awake()
        {
            base.Awake();
            _characterAttackState = new CharacterAttackState(this, _attackState as AttackState);
            _characterMoveState = new CharacterMoveState(this);
            _attackState = _characterAttackState;
            _moveState = _characterMoveState;
        }

        protected override void Update()
        {
            base.Update();
            HandleUserInput();
            HandleStateTransitions();
        }

        private void HandleUserInput()
        {
            if (InputReader.IsPressedDown(InputType.Inventory))
            {
                if (UIManager.Instance.IsOpen(UIIds.InventoryPopup))
                {
                    UIManager.Instance.ClosePopup(UIIds.InventoryPopup);
                }
                else
                {
                    UIManager.Instance.ShowPopup(UIIds.InventoryPopup, new InventoryPopupArgs(), UILayer.Popup);
                }
            }
        }

        private void HandleStateTransitions()
        {
            if (InputReader.IsPressed(InputType.Attack))
            {
                ChangeState(StateType.Attack);
            }

            if (InputReader.IsPressed(InputType.HeavyAttack))
            {
                ChangeState(StateType.HeavyAttack);
            }

            float horizontal = InputReader.GetAxis(InputType.MoveLeft, InputType.MoveRight);
            float vertical = InputReader.GetAxis(InputType.MoveDown, InputType.MoveUp);

            if (horizontal != 0 || vertical != 0)
            {
                ChangeState(StateType.Move);
            }

            if (InputReader.IsPressedDown(InputType.Dash))
            {
                if (_dashState.CanTransitionTo(_dashState))
                {
                    ChangeState(StateType.Dash, isForce: true);
                }
            }
        }

        public void AttackEvent()
        {
            float damage = (_attackState as CharacterAttackState)?.GetDamage() ?? 2f;
            ApplyDamageToArea(damage);
        }

        public void HeavyAttackEvent()
        {
            float damage = _heavyAttackState.GetDamage();
            ApplyDamageToArea(damage);
        }

        private void ApplyDamageToArea(float damage)
        {
            Collider2D[] hit = Physics2D.OverlapCircleAll(_attackPos.position, _attackRange);

            foreach (var collider in hit)
            {
                if (collider == null)
                    continue;

                if (!collider.CompareTag("Enemy"))
                    continue;

                Debug.Log($"Hit: {collider.transform.name}");
                var enemy = collider.GetComponent<EnemyController>();
                enemy.TakeDamage(damage);
            }
        }
    }
}