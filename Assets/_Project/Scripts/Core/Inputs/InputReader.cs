using UnityEngine;

namespace Core.Inputs
{
    public static class InputReader
    {
        private static InputBindings bindings;
        private static bool inputEnabled = true;

        public static void Initialize()
        {
            bindings = Resources.Load<InputBindings>("Inputs/InputBindings");
            if (bindings == null)
                Debug.LogError("InputBindings.asset not found. Create it in Resources.");
        }

        public static KeyCode GetBindingKey(InputType action)
        {
            return bindings.GetKey(action);
        }

        public static void SetInputEnabled(bool enabled)
        {
            inputEnabled = enabled;
        }

        public static bool IsPressed(InputType action)
        {
            return inputEnabled && Input.GetKey(bindings.GetKey(action));
        }

        public static bool IsPressedDown(InputType action)
        {
            return inputEnabled && Input.GetKeyDown(bindings.GetKey(action));
        }

        public static bool IsPressedUp(InputType action)
        {
            return inputEnabled && Input.GetKeyUp(bindings.GetKey(action));
        }

        public static float GetAxis(InputType negative, InputType positive)
        {
            if (!inputEnabled) return 0f;

            float value = 0f;

            if (IsPressed(negative)) value -= 1f;
            if (IsPressed(positive)) value += 1f;

            return value;
        }

        public static bool IsPressedDownInteract()
        {
            return Input.GetKeyDown(bindings.GetKey(InputType.Interact));
        }
    }
}
