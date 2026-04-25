using UnityEngine;

namespace Cainos.PixelArtTopDown_Basic
{
    public class CameraFollow : MonoBehaviour
    {
        public static Transform target;
        public float lerpSpeed = 1.0f;

        private Vector3 targetPos;

        private void Start()
        {
            if (target == null) return;
        }

        private void Update()
        {
            if (target == null) return;

            targetPos = target.position;
            transform.position = Vector3.Lerp(transform.position, targetPos, lerpSpeed * Time.deltaTime);
        }

        public static void SetTarget(Transform newTarget)
        {
           target = newTarget;
        }
    }
}
