using System;
using System.Collections.Generic;
using UnityEngine;

namespace Core.Inputs
{
    [Serializable]
    public class Binding
    {
        public InputType action;
        public KeyCode key;
    }

    [CreateAssetMenu(fileName = "InputBindings", menuName = "Game/Input Bindings")]
    public class InputBindings : ScriptableObject
    {
        public List<Binding> bindings = new();

        private Dictionary<InputType, KeyCode> cached;

        public KeyCode GetKey(InputType action)
        {
            if (cached == null)
            {
                cached = new Dictionary<InputType, KeyCode>();
                foreach (var b in bindings)
                    cached[b.action] = b.key;
            }

            return cached[action];
        }
    }

}
