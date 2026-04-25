using Core.StateMachine;
using UnityEngine;

namespace Games
{
    [RequireComponent(typeof(Animator))]
    [RequireComponent(typeof(Rigidbody2D))]
    public class EnemyController : ObjectController
    {
        [Header("Detection")]
        [SerializeField] private Transform _playerTransform;
        [SerializeField] private float _attackRange = 1f;
        [SerializeField] private float _detectionRadius = 5f;

        [Header("Telegraph")]
        [SerializeField] private bool _useTelegraph = true;
        [SerializeField] private float _telegraphDuration = 0.5f;
        [SerializeField] private bool _useHeavyTelegraph;
        [SerializeField] private float _heavyTelegraphDuration = 1f;

        [Header("Attack Damage")]
        [SerializeField] private float _attackDamage = 2f;
        [SerializeField] private float _heavyDamage = 5f;

        private bool _isHandleStateTransitions;
        private bool _isInTelegraph;

        public Transform PlayerTransform => _playerTransform;
        public bool IsTelegraphing => _isInTelegraph;

        protected override void Awake()
        {
            base.Awake();
            _attackState = new EnemyAttackState(this);
            _dieState = new EnemyDieState(this);
            _moveState = new EnemyMoveState(this);
            _telegraphState = new TelegraphState(this);
            _heavyTelegraphState = new HeavyTelegraphState(this);

            _telegraphState = new TelegraphState(this);
            _heavyTelegraphState = new HeavyTelegraphState(this);
        }

        protected override void Update()
        {
            _stateMachine.Update();
            HandleStateTransitions();
        }

        private void FixedUpdate()
        {
            DetectPlayerInRange();
        }

        public void HandleStateTransitions()
        {
            if (!_isHandleStateTransitions)
            {
                ChangeState(StateType.Idle);
                return;
            }

            float distance = Vector3.Distance(transform.position, _playerTransform.position);

            if (_useTelegraph && !_isInTelegraph && distance <= _attackRange + 0.5f)
            {
                if (!_telegraphState.IsTelegraphing)
                {
                    _isInTelegraph = true;
                    ChangeState(StateType.Telegraph);
                    return;
                }
            }

            if (distance <= _attackRange)
            {
                if (_isInTelegraph && _telegraphState.IsTelegraphing)
                    return;

                ChangeState(StateType.Attack);
            }
            else
            {
                _isInTelegraph = false;
                ChangeState(StateType.Move);
            }
        }

        public void SetVelocity(Vector2 v)
        {
            _rb.linearVelocity = v;
        }

        public void ChangeStateTransitionHandling(bool isHandle)
        {
            _isHandleStateTransitions = isHandle;
        }

        public bool DetectPlayerInRange()
        {
            // Check all colliders within detection radius
            Collider2D[] hit = Physics2D.OverlapCircleAll(transform.position, _detectionRadius);

            foreach (var collider in hit)
            {
                if (collider == null)
                    continue;
                if (!collider.CompareTag("Player"))
                    continue;

                _playerTransform = collider.transform;
                _isHandleStateTransitions = true;
                return true;
            }

            _playerTransform = null;
            _isHandleStateTransitions = false;
            return false;
        }

        public void AttackEvent()
        {
            float damage = _isInTelegraph && _useHeavyTelegraph ? _heavyDamage : _attackDamage;
            Collider2D[] hit = Physics2D.OverlapCircleAll(transform.position, _attackRange);

            foreach (var collider in hit)
            {
                if (collider == null)
                    continue;

                if (!collider.CompareTag("Player"))
                    continue;

                Debug.Log($"Hit: {collider.transform.name}");
                var character = collider.GetComponent<CharacterController>();
                character.TakeDamage(damage);
            }

            _isInTelegraph = false;
        }

        private void OnDrawGizmosSelected()
        {
            Gizmos.color = Color.red;
            Gizmos.DrawWireSphere(transform.position, _detectionRadius);
        }
    }
}