using System;
using UnityEngine;

namespace Core.EventModule
{
    /// <summary>
    /// Extension methods and utilities for EventManager
    /// Provides additional convenience methods for common use cases
    /// </summary>
    public static class EventManagerExtensions
    {
        private static EventCleanup GetCleanupFor(MonoBehaviour behaviour, bool createIfMissing)
        {
            var cleanups = behaviour.gameObject.GetComponents<EventCleanup>();
            foreach (var cleanup in cleanups)
            {
                if (cleanup.Owner == behaviour)
                {
                    return cleanup;
                }
            }

            if (!createIfMissing)
            {
                return null;
            }

            var newCleanup = behaviour.gameObject.AddComponent<EventCleanup>();
            newCleanup.hideFlags = HideFlags.HideAndDontSave;
            newCleanup.Initialize(behaviour);
            return newCleanup;
        }

        /// <summary>
        /// Subscribe to an event with automatic unsubscribe when GameObject is destroyed
        /// </summary>
        public static void ListenEvent(this MonoBehaviour behaviour, string eventKey, Action listener,
            bool autoCleanup = true)
        {
            // Only add cleanup in play mode to prevent components persisting in editor
            if (!Application.isPlaying)
            {
                Debug.LogWarning("AddListenerWithAutoCleanup should only be called during play mode");
                EventManager.AddListener(eventKey, listener);
                return;
            }

            var cleanup = GetCleanupFor(behaviour, true);
            if (cleanup.HasStringListener(eventKey, listener))
            {
                Debug.LogWarning($"Duplicate listener registration for event '{eventKey}'. Skipping.");
                return;
            }

            EventManager.AddListener(eventKey, listener);

            if (!autoCleanup) return;

            // Add cleanup when object is destroyed
            cleanup.AddStringListener(eventKey, listener);
        }

        /// <summary>
        /// Subscribe to an event with automatic unsubscribe when GameObject is destroyed
        /// </summary>
        public static void ListenEvent<T>(this MonoBehaviour behaviour, string eventKey, Action<T> listener,
            bool autoCleanup = true)
        {
            // Only add cleanup in play mode to prevent components persisting in editor
            if (!Application.isPlaying)
            {
                Debug.LogWarning("AddListenerWithAutoCleanup should only be called during play mode");
                EventManager.AddListener(eventKey, listener);
                return;
            }

            var cleanup = GetCleanupFor(behaviour, true);
            if (cleanup.HasGenericListener(eventKey, listener))
            {
                Debug.LogWarning($"Duplicate listener registration for event '{eventKey}'. Skipping.");
                return;
            }

            EventManager.AddListener(eventKey, listener);

            if (!autoCleanup) return;

            cleanup.AddGenericListener(eventKey, listener);
        }

        /// <summary>
        /// Subscribe to pure type event with automatic cleanup
        /// </summary>
        public static void ListenEvent<T>(this MonoBehaviour behaviour, Action<T> listener, bool autoCleanup = true)
        {
            // Only add cleanup in play mode to prevent components persisting in editor
            if (!Application.isPlaying)
            {
                Debug.LogWarning("AddListenerWithAutoCleanup should only be called during play mode");
                EventManager.AddListener(listener);
                return;
            }

            var cleanup = GetCleanupFor(behaviour, true);
            if (cleanup.HasTypeListener(listener))
            {
                Debug.LogWarning($"Duplicate listener registration for type '{typeof(T)}'. Skipping.");
                return;
            }

            if (!autoCleanup) return;

            EventManager.AddListener(listener);

            cleanup.AddTypeListener(listener);
        }

        /// <summary>
        /// Subscribe to an event with params array with automatic unsubscribe when GameObject is destroyed
        /// </summary>
        public static void ListenEvent(this MonoBehaviour behaviour, string eventKey, Action<object[]> listener,
            bool autoCleanup = true)
        {
            // Only add cleanup in play mode to prevent components persisting in editor
            if (!Application.isPlaying)
            {
                Debug.LogWarning("AddListenerWithAutoCleanup should only be called during play mode");
                EventManager.AddListener(eventKey, listener);
                return;
            }

            var cleanup = GetCleanupFor(behaviour, true);
            if (cleanup.HasParamsListener(eventKey, listener))
            {
                Debug.LogWarning($"Duplicate listener registration for event '{eventKey}'. Skipping.");
                return;
            }

            EventManager.AddListener(eventKey, listener);

            if (!autoCleanup) return;

            // Add cleanup when object is destroyed
            cleanup.AddParamsListener(eventKey, listener);
        }

        /// <summary>
        /// Invoke event with delay
        /// </summary>
        public static void InvokeEventDelayed(this MonoBehaviour behaviour, string eventKey, float delay)
        {
            behaviour.StartCoroutine(InvokeDelayedCoroutine(eventKey, delay));
        }

        /// <summary>
        /// Invoke generic event with delay
        /// </summary>
        public static void InvokeEventDelayed<T>(this MonoBehaviour behaviour, string eventKey, T parameter,
            float delay)
        {
            behaviour.StartCoroutine(InvokeDelayedCoroutine(eventKey, parameter, delay));
        }

        private static System.Collections.IEnumerator InvokeDelayedCoroutine(string eventKey, float delay)
        {
            yield return new WaitForSeconds(delay);
            EventManager.InvokeEvent(eventKey);
        }

        private static System.Collections.IEnumerator InvokeDelayedCoroutine<T>(string eventKey, T parameter,
            float delay)
        {
            yield return new WaitForSeconds(delay);
            EventManager.InvokeEvent(eventKey, parameter);
        }

        /// <summary>
        /// Remove all event listeners that this MonoBehaviour is subscribed to
        /// </summary>
        public static void RemoveAllEventListeners(this MonoBehaviour behaviour)
        {
            var cleanup = GetCleanupFor(behaviour, false);
            if (cleanup != null)
            {
                cleanup.RemoveAllListeners();
            }
        }

        /// <summary>
        /// Remove a specific event listener
        /// </summary>
        public static void RemoveEventListener(this MonoBehaviour behaviour, string eventKey, Action listener)
        {
            EventManager.RemoveListener(eventKey, listener);
            var cleanup = GetCleanupFor(behaviour, false);
            if (cleanup != null)
            {
                cleanup.RemoveStringListener(eventKey, listener);
            }
        }

        /// <summary>
        /// Remove a specific event listener with generic parameter
        /// </summary>
        public static void RemoveEventListener<T>(this MonoBehaviour behaviour, string eventKey, Action<T> listener)
        {
            EventManager.RemoveListener(eventKey, listener);

            var cleanup = GetCleanupFor(behaviour, false);
            if (cleanup != null)
            {
                cleanup.RemoveGenericListener(eventKey, listener);
            }
        }

        /// <summary>
        /// Remove a specific pure type event listener
        /// </summary>
        public static void RemoveEventListener<T>(this MonoBehaviour behaviour, Action<T> listener)
        {
            EventManager.RemoveListener(listener);

            var cleanup = GetCleanupFor(behaviour, false);
            if (cleanup != null)
            {
                cleanup.RemoveTypeListener(listener);
            }
        }

        /// <summary>
        /// Remove a specific event listener with params array
        /// </summary>
        public static void RemoveEventListener(this MonoBehaviour behaviour, string eventKey, Action<object[]> listener)
        {
            EventManager.RemoveListener(eventKey, listener);

            var cleanup = GetCleanupFor(behaviour, false);
            if (cleanup != null)
            {
                cleanup.RemoveParamsListener(eventKey, listener);
            }
        }
    }

    /// <summary>
    /// Automatic cleanup component for event listeners
    /// Automatically removes event listeners when GameObject is destroyed
    /// </summary>
    public class EventCleanup : MonoBehaviour
    {
        private class StringListenerInfo
        {
            public string EventKey;
            public Action Listener;

            public StringListenerInfo(string key, Action action)
            {
                EventKey = key;
                Listener = action;
            }
        }

        private class ParamsListenerInfo
        {
            public string EventKey;
            public Action<object[]> Listener;

            public ParamsListenerInfo(string key, Action<object[]> action)
            {
                EventKey = key;
                Listener = action;
            }
        }

        private class GenericListenerInfo
        {
            public string EventKey;
            public object Listener;
            public Type ListenerType;

            public GenericListenerInfo(string key, object action, Type type)
            {
                EventKey = key;
                Listener = action;
                ListenerType = type;
            }
        }

        private class TypeListenerInfo
        {
            public object Listener;
            public Type ListenerType;

            public TypeListenerInfo(object action, Type type)
            {
                Listener = action;
                ListenerType = type;
            }
        }

        private System.Collections.Generic.List<StringListenerInfo> _stringListeners = new();
        private System.Collections.Generic.List<ParamsListenerInfo> _paramsListeners = new();
        private System.Collections.Generic.List<GenericListenerInfo> _genericListeners = new();
        private System.Collections.Generic.List<TypeListenerInfo> _typeListeners = new();

        public void Initialize(MonoBehaviour owner)
        {
            Owner = owner;
        }

        public MonoBehaviour Owner { get; private set; }

        public bool HasStringListener(string eventKey, Action listener)
        {
            return _stringListeners.Exists(info => info.EventKey == eventKey && info.Listener == listener);
        }

        public bool HasParamsListener(string eventKey, Action<object[]> listener)
        {
            return _paramsListeners.Exists(info => info.EventKey == eventKey && info.Listener == listener);
        }

        public bool HasGenericListener<T>(string eventKey, Action<T> listener)
        {
            return _genericListeners.Exists(info => info.EventKey == eventKey && info.Listener.Equals(listener));
        }

        public bool HasTypeListener<T>(Action<T> listener)
        {
            return _typeListeners.Exists(info => info.Listener.Equals(listener));
        }

        public void AddStringListener(string eventKey, Action listener)
        {
            _stringListeners.Add(new StringListenerInfo(eventKey, listener));
        }

        public void AddParamsListener(string eventKey, Action<object[]> listener)
        {
            _paramsListeners.Add(new ParamsListenerInfo(eventKey, listener));
        }

        public void AddGenericListener<T>(string eventKey, Action<T> listener)
        {
            _genericListeners.Add(new GenericListenerInfo(eventKey, listener, typeof(T)));
        }

        public void AddTypeListener<T>(Action<T> listener)
        {
            _typeListeners.Add(new TypeListenerInfo(listener, typeof(T)));
        }

        public void RemoveStringListener(string eventKey, Action listener)
        {
            _stringListeners.RemoveAll(info => info.EventKey == eventKey && info.Listener == listener);
        }

        public void RemoveParamsListener(string eventKey, Action<object[]> listener)
        {
            _paramsListeners.RemoveAll(info => info.EventKey == eventKey && info.Listener == listener);
        }

        public void RemoveGenericListener<T>(string eventKey, Action<T> listener)
        {
            _genericListeners.RemoveAll(info => info.EventKey == eventKey && info.Listener.Equals(listener));
        }

        public void RemoveTypeListener<T>(Action<T> listener)
        {
            _typeListeners.RemoveAll(info => info.Listener.Equals(listener));
        }

        public void RemoveAllListeners()
        {
            // Clean up string listeners
            foreach (var info in _stringListeners)
            {
                EventManager.RemoveListener(info.EventKey, info.Listener);
            }

            // Clean up params listeners
            foreach (var info in _paramsListeners)
            {
                EventManager.RemoveListener(info.EventKey, info.Listener);
            }

            // Clean up generic listeners
            foreach (var info in _genericListeners)
            {
                // Use reflection to call the correct generic RemoveListener method
                var methods = typeof(EventManager).GetMethods(System.Reflection.BindingFlags.Public |
                                                              System.Reflection.BindingFlags.Static);

                foreach (var method in methods)
                {
                    if (method.Name == "RemoveListener" &&
                        method.IsGenericMethodDefinition &&
                        method.GetParameters().Length == 2 &&
                        method.GetParameters()[0].ParameterType == typeof(string))
                    {
                        var genericMethod = method.MakeGenericMethod(info.ListenerType);
                        genericMethod.Invoke(null, new[] { info.EventKey, info.Listener });
                        break;
                    }
                }
            }

            // Clean up type listeners
            foreach (var info in _typeListeners)
            {
                // Use reflection to call the correct pure type RemoveListener method
                var methods = typeof(EventManager).GetMethods(System.Reflection.BindingFlags.Public |
                                                              System.Reflection.BindingFlags.Static);

                foreach (var method in methods)
                {
                    if (method.Name == "RemoveListener" &&
                        method.IsGenericMethodDefinition &&
                        method.GetParameters().Length == 1)
                    {
                        var genericMethod = method.MakeGenericMethod(info.ListenerType);
                        genericMethod.Invoke(null, new[] { info.Listener });
                        break;
                    }
                }
            }

            // Clear all lists after removal
            _stringListeners.Clear();
            _paramsListeners.Clear();
            _genericListeners.Clear();
            _typeListeners.Clear();
        }

        private void OnDestroy()
        {
            RemoveAllListeners();
        }
    }
}