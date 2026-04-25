using System;
using System.Collections;
using UnityEngine;

namespace Core.Components
{
    public class Health : MonoBehaviour
    {
        [Header("Health Settings")]
        [SerializeField] private float maxHealth = 100f;
        [SerializeField] private bool canDie = true;

        [Header("Invincibility Frames")]
        [SerializeField] private float invincibleDuration = 0.2f;
        private bool isInvincible = false;

        [Header("Hit Stop")]
        [SerializeField] private float hitStopDuration = 0.05f;

        [Header("Knockback")]
        [SerializeField] private float knockbackForce = 5f;

        [Header("Hit Feedback")]
        [SerializeField] private AudioSource _hitAudioSource;
        [SerializeField] private AudioClip _hitSound;
        [SerializeField] private bool _useScreenShake = true;

        private float _originalTimeScale;

        public float CurrentHealth { get; private set; }

        public event Action<float> OnHealthChanged;   // Pass new HP
        public event Action<float> OnDamaged;         // Pass damage taken
        public event Action<float> OnHealed;          // Pass heal amount
        public event Action OnDeath;

        private Coroutine invincibleRoutine;

        public bool IsDead => CurrentHealth <= 0;

        private void Awake()
        {
            CurrentHealth = maxHealth;
        }

        // -------------------------
        // DAMAGE
        // -------------------------
        public void TakeDamage(float amount, Vector2? knockbackDir = null)
        {
            if (isInvincible)
                return;

            amount = Mathf.Max(0, amount);

            CurrentHealth -= amount;
            CurrentHealth = Mathf.Max(CurrentHealth, 0);

            OnHealthChanged?.Invoke(CurrentHealth);
            OnDamaged?.Invoke(amount);

            Debug.Log($"Current Health: {CurrentHealth}");

            if (amount > 0)
            {
                TriggerHitStop();
                ApplyKnockback(knockbackDir);
                StartInvincibility();
                PlayHitSound();
                TriggerScreenShake();
            }

            if (CurrentHealth <= 0 && canDie)
            {
                Die();
            }
        }

        // -------------------------
        // HEALING
        // -------------------------
        public void Heal(float amount)
        {
            if (amount <= 0) return;

            CurrentHealth += amount;
            CurrentHealth = Mathf.Min(CurrentHealth, maxHealth);

            OnHealthChanged?.Invoke(CurrentHealth);
            OnHealed?.Invoke(amount);
        }

        // -------------------------
        // DEATH
        // -------------------------
        private void Die()
        {
            OnDeath?.Invoke();
            // disable logic here (ex: disable collider)
            // Destroy(gameObject); // optional
        }

        // -------------------------
        // INVINCIBILITY FRAMES
        // -------------------------
        public void StartInvincibility(float duration = 0f)
        {
            if (invincibleRoutine != null)
                StopCoroutine(invincibleRoutine);

            invincibleRoutine = StartCoroutine(InvincibleCoroutine(duration));
        }

        private IEnumerator InvincibleCoroutine(float duration)
        {
            isInvincible = true;

            if(duration > 0f)
                yield return new WaitForSeconds(duration);
            else
                yield return new WaitForSeconds(invincibleDuration);

            isInvincible = false;
        }

        // -------------------------
        // HIT STOP
        // -------------------------
        public void TriggerHitStop()
        {
            if (hitStopDuration <= 0)
                return;

            _originalTimeScale = Time.timeScale;
            Time.timeScale = 0f;
            StartCoroutine(HitStopCoroutine());
        }

        private IEnumerator HitStopCoroutine()
        {
            yield return new WaitForSecondsRealtime(hitStopDuration);
            Time.timeScale = _originalTimeScale;
        }

        // -------------------------
        // HIT SOUND
        // -------------------------
        private void PlayHitSound()
        {
            if (_hitAudioSource != null && _hitSound != null)
            {
                _hitAudioSource.PlayOneShot(_hitSound);
            }
        }

        // -------------------------
        // SCREEN SHAKE
        // -------------------------
        private void TriggerScreenShake()
        {
            if (!_useScreenShake)
                return;

            var screenShake = ScreenShake.Instance;
            if (screenShake != null)
            {
                screenShake.ShakeHit();
            }
        }

        // -------------------------
        // KNOCKBACK
        // -------------------------
        private void ApplyKnockback(Vector2? dir)
        {
            if (!dir.HasValue || knockbackForce <= 0)
                return;

            Rigidbody2D rb = GetComponent<Rigidbody2D>();
            if (rb == null) return;

            rb.AddForce(dir.Value.normalized * knockbackForce, ForceMode2D.Impulse);
        }

        // -------------------------
        // UTILITIES
        // -------------------------
        public void SetMaxHealth(float value)
        {
            maxHealth = value;
            CurrentHealth = Mathf.Min(CurrentHealth, maxHealth);
            OnHealthChanged?.Invoke(CurrentHealth);
        }

        public void ResetHealthFull()
        {
            CurrentHealth = maxHealth;
            OnHealthChanged?.Invoke(CurrentHealth);
        }
    }
}