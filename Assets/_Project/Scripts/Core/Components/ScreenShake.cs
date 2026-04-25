using UnityEngine;
using System.Collections;

namespace Core.Components
{
    public class ScreenShake : MonoBehaviour
    {
        private static ScreenShake _instance;
        public static ScreenShake Instance => _instance;

        [Header("Shake Settings")]
        [SerializeField] private float _shakeIntensity = 0.5f;
        [SerializeField] private float _shakeDuration = 0.1f;
        [SerializeField] private float _shakeFalloff = 2f;

        private Vector3 _originalPosition;
        private Transform _cameraTransform;
        private Coroutine _shakeCoroutine;
        private bool _isShaking;

        private void Awake()
        {
            if (_instance == null)
                _instance = this;

            _cameraTransform = GetComponent<Camera>().transform;
            _originalPosition = _cameraTransform.localPosition;
        }

        private void OnDestroy()
        {
            if (_instance == this)
                _instance = null;
        }

        public void Shake(float intensity = -1, float duration = -1)
        {
            float finalIntensity = intensity > 0 ? intensity : _shakeIntensity;
            float finalDuration = duration > 0 ? duration : _shakeDuration;

            if (_shakeCoroutine != null)
                StopCoroutine(_shakeCoroutine);

            _shakeCoroutine = StartCoroutine(ShakeCoroutine(finalIntensity, finalDuration));
        }

        private IEnumerator ShakeCoroutine(float intensity, float duration)
        {
            _isShaking = true;
            float elapsed = 0f;

            while (elapsed < duration)
            {
                float decay = 1f - (elapsed / duration);
                float currentIntensity = intensity * decay * decay;

                float offsetX = Random.Range(-1f, 1f) * currentIntensity;
                float offsetY = Random.Range(-1f, 1f) * currentIntensity;

                _cameraTransform.localPosition = _originalPosition + new Vector3(offsetX, offsetY, 0f);

                elapsed += Time.deltaTime * _shakeFalloff;
                yield return null;
            }

            _cameraTransform.localPosition = _originalPosition;
            _isShaking = false;
        }

        public void ShakeHit()
        {
            Shake(0.3f, 0.08f);
        }

        public void ShakeHeavy()
        {
            Shake(0.8f, 0.2f);
        }

        public void ShakeMedium()
        {
            Shake(0.5f, 0.15f);
        }
    }
}