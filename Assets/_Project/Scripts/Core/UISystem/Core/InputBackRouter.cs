using UnityEngine;

namespace Core.UIModule
{
    /// <summary>
    /// Forwards platform back/Escape to UIManager.Back(). Attach anywhere in a scene.
    /// </summary>
    public class InputBackRouter : MonoBehaviour
    {
        [SerializeField] private bool _enabled = true;

        private void Update()
        {
            if (!_enabled) return;
            if (Input.GetKeyDown(KeyCode.Escape))
            {
                if (UIManager.Instance != null)
                {
                    UIManager.Instance.Back();
                }
            }
        }
    }
}

