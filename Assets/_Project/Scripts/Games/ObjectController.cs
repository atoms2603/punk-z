using Core.Components;
using Core.StateMachine;
using UnityEngine;

namespace Games
{
    [RequireComponent(typeof(Animator))]
    [RequireComponent(typeof(Rigidbody2D))]
    public abstract class ObjectController : MonoBehaviour
    {
        [Header("Required Component")]
        [SerializeField] protected Animator _animator;
        [SerializeField] protected Rigidbody2D _rb;
        [SerializeField] protected Health _health;

        [SerializeField] protected SpriteRenderer _sprite;

        [SerializeField] protected Color _hitColor = Color.white;
        [SerializeField] protected Color _originalColor;
        [SerializeField] protected bool IsInvincible = false;


        protected const string RUN_STATE = "Run";
        protected const string ATTACK_STATE = "Attack";
        protected const string HEAVY_ATTACK_STATE = "HeavyAttack";
        protected const string TELEGRAPH_STATE = "Telegraph";
        protected const string HIT_STATE = "Hit";
        protected const string DASH_STATE = "Dash";
        protected const string DIE_STATE = "Die";
        protected const string IDLE_STATE = "Idle";

        protected StateMachine _stateMachine;

        protected IdleState _idleState;
        protected MoveState _moveState;
        protected AttackState _attackState;
        protected HeavyAttackState _heavyAttackState;
        protected DashState _dashState;
        protected HitState _hitState;
        protected DieState _dieState;
        protected TelegraphState _telegraphState;
        protected HeavyTelegraphState _heavyTelegraphState;

        public Health Health => _health;

        protected virtual void Awake()
        {
            if (!_animator)
            {
                _animator = GetComponent<Animator>();
            }

            if (!_rb)
            {
                _rb = GetComponent<Rigidbody2D>();
            }

            if (!_health)
            {
                _health = GetComponent<Health>();
            }

            _stateMachine = new StateMachine();

            _idleState = new IdleState(this);
            _moveState = new MoveState(this);
            _attackState = new AttackState(this);
            _heavyAttackState = new HeavyAttackState(this);
            _dashState = new DashState(this);
            _hitState = new HitState(this);
            _dieState = new DieState(this);
            _telegraphState = new TelegraphState(this);
            _heavyTelegraphState = new HeavyTelegraphState(this);

            _originalColor = _sprite.color;
        }

        protected virtual void Start()
        {
            _stateMachine.ChangeState(_idleState);
        }

        protected virtual void Update()
        {
            _stateMachine.Update();
        }

        public void ChangeState(StateType state, bool isForce = false)
        {
            switch (state)
            {
                case StateType.Idle:
                    _stateMachine.ChangeState(_idleState, isForce);
                    break;
                case StateType.Move:
                    _stateMachine.ChangeState(_moveState, isForce);
                    break;
                case StateType.Attack:
                    _stateMachine.ChangeState(_attackState, isForce);
                    break;
                case StateType.HeavyAttack:
                    _stateMachine.ChangeState(_heavyAttackState, isForce);
                    break;
                case StateType.Dash:
                    _stateMachine.ChangeState(_dashState, isForce);
                    break;
                case StateType.Hit:
                    _stateMachine.ChangeState(_hitState, isForce);
                    break;
                case StateType.Die:
                    _stateMachine.ChangeState(_dieState, isForce);
                    break;
                case StateType.Telegraph:
                    _stateMachine.ChangeState(_telegraphState, isForce);
                    break;
                case StateType.HeavyTelegraph:
                    _stateMachine.ChangeState(_heavyTelegraphState, isForce);
                    break;
            }
        }

        public void MoveTo(Vector2 v)
        {
            _rb.linearVelocity = v;
        }

        public void TakeDamage(float damage)
        {
            _health.TakeDamage(damage);
            if (_health.IsDead)
            {
                ChangeState(StateType.Die, true);
            }
            else
            {
                ChangeState(StateType.Hit, true);
            }
        }

        public void PlayMoveAnimation()
        {
            _animator.CrossFade(RUN_STATE, 0.1f);
        }

        public void PlayAttackAnimation(int attackCount)
        {
            string stateName = attackCount >= 100 ? HEAVY_ATTACK_STATE : $"{ATTACK_STATE}{attackCount}";
            _animator.CrossFade(stateName, 0.1f);
        }

        public void PlayTelegraphAnimation()
        {
            _animator.CrossFade(TELEGRAPH_STATE, 0.1f);
        }

        public void PlayHeavyTelegraphAnimation()
        {
            _animator.CrossFade(TELEGRAPH_STATE, 0.1f);
        }

        public void PlayIdleAnimation()
        {
            _animator.Play(IDLE_STATE);
        }

        public void PlayHitAnimation()
        {
            _animator.Play(HIT_STATE);
        }

        public void PlayDashAnimation()
        {
            _animator.CrossFade(DASH_STATE, 0.1f);
        }

        public void PlayDieAnimation()
        {
            _animator.Play(DIE_STATE);
        }

        public void ChangeColorEffect(bool isHit)
        {
            _sprite.color = isHit ? _hitColor : _originalColor;
        }

        public void SetInvincible(bool isInvincible)
        {
            IsInvincible = isInvincible;
        }

        public virtual bool CheckDashAvailability()
        {
            return _dashState.CanTransitionTo(_dashState);
        }

        protected void OnDrawGizmos()
        {
            //Gizmos.color = Color.yellow;
            //Gizmos.DrawWireSphere(_attackPos.position, _attackRange);
        }
    }
}
