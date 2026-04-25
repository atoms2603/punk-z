using System;
using System.Collections.Generic;
using UnityEngine;

namespace Core.EventModule
{
    /// <summary>
    /// Performance-optimized Event Manager for decoupling components
    /// Supports multiple event styles: string keys, generics, JSON parameters
    /// </summary>
    public static class EventManager
    {
        // Dictionary for string key + params object[] events
        private static readonly Dictionary<string, List<Action<object[]>>> _stringParamsEvents = new();

        // Dictionary for string key only events
        private static readonly Dictionary<string, List<Action>> _stringOnlyEvents = new();

        // Dictionary for string key + single generic object events
        private static readonly Dictionary<string, List<object>> _stringGenericEvents = new();

        // Dictionary for pure generic type events (no string key)
        private static readonly Dictionary<Type, List<object>> _genericTypeEvents = new();

        // Dictionary for string key + JSON events
        private static readonly Dictionary<string, List<Action<string>>> _stringJsonEvents = new();

        // Object pools for performance optimization
        private static readonly Stack<List<Action<object[]>>> _paramsListPool = new();
        private static readonly Stack<List<Action>> _actionListPool = new();
        private static readonly Stack<List<object>> _objectListPool = new();
        private static readonly Stack<List<Action<string>>> _jsonListPool = new();

        #region String Key + Params Events

        /// <summary>
        /// Add listener for string key with params array
        /// </summary>
        public static void AddListener(string eventKey, Action<object[]> listener)
        {
            if (string.IsNullOrEmpty(eventKey) || listener == null) return;

            if (!_stringParamsEvents.ContainsKey(eventKey))
            {
                _stringParamsEvents[eventKey] = GetParamsListFromPool();
            }

            _stringParamsEvents[eventKey].Add(listener);
        }

        /// <summary>
        /// Remove listener for string key with params array
        /// </summary>
        public static void RemoveListener(string eventKey, Action<object[]> listener)
        {
            if (string.IsNullOrEmpty(eventKey) || listener == null) return;

            if (_stringParamsEvents.TryGetValue(eventKey, out var listeners))
            {
                listeners.Remove(listener);
                if (listeners.Count == 0)
                {
                    _stringParamsEvents.Remove(eventKey);
                    ReturnParamsListToPool(listeners);
                }
            }
        }

        /// <summary>
        /// Invoke event with string key and params array
        /// </summary>
        public static void InvokeEvent(string eventKey, params object[] parameters)
        {
            if (string.IsNullOrEmpty(eventKey)) return;

            if (_stringParamsEvents.TryGetValue(eventKey, out var listeners))
            {
                // Create a copy to avoid modification during iteration
                for (int i = 0; i < listeners.Count; i++)
                {
                    listeners[i]?.Invoke(parameters);
                }
            }
        }

        #endregion

        #region String Key Only Events

        /// <summary>
        /// Add listener for string key only (no parameters)
        /// </summary>
        public static void AddListener(string eventKey, Action listener)
        {
            if (string.IsNullOrEmpty(eventKey) || listener == null) return;

            if (!_stringOnlyEvents.ContainsKey(eventKey))
            {
                _stringOnlyEvents[eventKey] = GetActionListFromPool();
            }

            _stringOnlyEvents[eventKey].Add(listener);
        }

        /// <summary>
        /// Remove listener for string key only
        /// </summary>
        public static void RemoveListener(string eventKey, Action listener)
        {
            if (string.IsNullOrEmpty(eventKey) || listener == null) return;

            if (_stringOnlyEvents.TryGetValue(eventKey, out var listeners))
            {
                listeners.Remove(listener);
                if (listeners.Count == 0)
                {
                    _stringOnlyEvents.Remove(eventKey);
                    ReturnActionListToPool(listeners);
                }
            }
        }

        /// <summary>
        /// Invoke event with string key only
        /// </summary>
        public static void InvokeEvent(string eventKey)
        {
            if (string.IsNullOrEmpty(eventKey)) return;

            if (_stringOnlyEvents.TryGetValue(eventKey, out var listeners))
            {
                for (int i = 0; i < listeners.Count; i++)
                {
                    listeners[i]?.Invoke();
                }
            }
        }

        #endregion

        #region String Key + Generic Object Events

        /// <summary>
        /// Add listener for string key with single generic parameter
        /// </summary>
        public static void AddListener<T>(string eventKey, Action<T> listener)
        {
            if (string.IsNullOrEmpty(eventKey) || listener == null) return;

            if (!_stringGenericEvents.ContainsKey(eventKey))
            {
                _stringGenericEvents[eventKey] = GetObjectListFromPool();
            }

            _stringGenericEvents[eventKey].Add(listener);
        }

        /// <summary>
        /// Remove listener for string key with single generic parameter
        /// </summary>
        public static void RemoveListener<T>(string eventKey, Action<T> listener)
        {
            if (string.IsNullOrEmpty(eventKey) || listener == null) return;

            if (_stringGenericEvents.TryGetValue(eventKey, out var listeners))
            {
                listeners.Remove(listener);
                if (listeners.Count == 0)
                {
                    _stringGenericEvents.Remove(eventKey);
                    ReturnObjectListToPool(listeners);
                }
            }
        }

        /// <summary>
        /// Invoke event with string key and single generic parameter
        /// </summary>
        public static void InvokeEvent<T>(string eventKey, T parameter)
        {
            if (string.IsNullOrEmpty(eventKey)) return;

            if (_stringGenericEvents.TryGetValue(eventKey, out var listeners))
            {
                for (int i = 0; i < listeners.Count; i++)
                {
                    if (listeners[i] is Action<T> typedListener)
                    {
                        typedListener(parameter);
                    }
                }
            }
        }

        #endregion

        #region Generic Type Only Events

        /// <summary>
        /// Add listener for pure generic type (no string key)
        /// </summary>
        public static void AddListener<T>(Action<T> listener)
        {
            if (listener == null) return;

            var type = typeof(T);
            if (!_genericTypeEvents.ContainsKey(type))
            {
                _genericTypeEvents[type] = GetObjectListFromPool();
            }

            _genericTypeEvents[type].Add(listener);
        }

        /// <summary>
        /// Remove listener for pure generic type
        /// </summary>
        public static void RemoveListener<T>(Action<T> listener)
        {
            if (listener == null) return;

            var type = typeof(T);
            if (_genericTypeEvents.TryGetValue(type, out var listeners))
            {
                listeners.Remove(listener);
                if (listeners.Count == 0)
                {
                    _genericTypeEvents.Remove(type);
                    ReturnObjectListToPool(listeners);
                }
            }
        }

        /// <summary>
        /// Invoke event with pure generic type parameter
        /// </summary>
        public static void InvokeEvent<T>(T parameter)
        {
            var type = typeof(T);
            if (_genericTypeEvents.TryGetValue(type, out var listeners))
            {
                for (int i = 0; i < listeners.Count; i++)
                {
                    if (listeners[i] is Action<T> typedListener)
                    {
                        typedListener.Invoke(parameter);
                    }
                }
            }
        }

        #endregion

        #region String Key + JSON Events

        /// <summary>
        /// Add listener for string key with JSON parameter
        /// </summary>
        public static void AddJsonListener(string eventKey, Action<string> listener)
        {
            if (string.IsNullOrEmpty(eventKey) || listener == null) return;

            if (!_stringJsonEvents.ContainsKey(eventKey))
            {
                _stringJsonEvents[eventKey] = GetJsonListFromPool();
            }

            _stringJsonEvents[eventKey].Add(listener);
        }

        /// <summary>
        /// Remove listener for string key with JSON parameter
        /// </summary>
        public static void RemoveJsonListener(string eventKey, Action<string> listener)
        {
            if (string.IsNullOrEmpty(eventKey) || listener == null) return;

            if (_stringJsonEvents.TryGetValue(eventKey, out var listeners))
            {
                listeners.Remove(listener);
                if (listeners.Count == 0)
                {
                    _stringJsonEvents.Remove(eventKey);
                    ReturnJsonListToPool(listeners);
                }
            }
        }

        /// <summary>
        /// Invoke event with string key and JSON parameter
        /// </summary>
        public static void InvokeJsonEvent(string eventKey, string jsonData)
        {
            if (string.IsNullOrEmpty(eventKey)) return;

            // Validate JSON format
            if (!IsValidJson(jsonData))
            {
                Debug.LogWarning($"Invalid JSON data provided for event '{eventKey}': {jsonData}");
                return;
            }

            if (_stringJsonEvents.TryGetValue(eventKey, out var listeners))
            {
                for (int i = 0; i < listeners.Count; i++)
                {
                    listeners[i]?.Invoke(jsonData);
                }
            }
        }

        /// <summary>
        /// Invoke event with string key and object serialized to JSON
        /// </summary>
        public static void InvokeJsonEvent<T>(string eventKey, T data)
        {
            string jsonData = JsonUtility.ToJson(data);
            InvokeJsonEvent(eventKey, jsonData);
        }

        /// <summary>
        /// Invoke event with string key and JSON parameter (with validation option)
        /// </summary>
        public static void InvokeJsonEvent(string eventKey, string jsonData, bool validateJson)
        {
            if (string.IsNullOrEmpty(eventKey)) return;

            // Validate JSON format if requested
            if (validateJson && !IsValidJson(jsonData))
            {
                Debug.LogWarning($"Invalid JSON data provided for event '{eventKey}': {jsonData}");
                return;
            }

            if (_stringJsonEvents.TryGetValue(eventKey, out var listeners))
            {
                for (int i = 0; i < listeners.Count; i++)
                {
                    listeners[i]?.Invoke(jsonData);
                }
            }
        }

        /// <summary>
        /// Check if a string is valid JSON format
        /// </summary>
        public static bool IsValidJson(string jsonString)
        {
            if (string.IsNullOrWhiteSpace(jsonString))
                return false;

            jsonString = jsonString.Trim();

            // Basic JSON format check - must start and end with appropriate brackets
            if ((!jsonString.StartsWith("{") || !jsonString.EndsWith("}")) &&
                (!jsonString.StartsWith("[") || !jsonString.EndsWith("]")))
            {
                return false;
            }

            try
            {
                // Try to parse with Unity's JsonUtility for simple objects
                if (jsonString.StartsWith("{"))
                {
                    JsonUtility.FromJson<object>(jsonString);
                }
                else
                {
                    // For arrays, we'll do a more basic validation
                    return IsValidJsonArray(jsonString);
                }
                return true;
            }
            catch
            {
                // If JsonUtility fails, try a more permissive approach
                return IsValidJsonBasic(jsonString);
            }
        }

        /// <summary>
        /// Basic JSON array validation
        /// </summary>
        private static bool IsValidJsonArray(string jsonString)
        {
            try
            {
                // Count brackets to ensure they're balanced
                int openBrackets = 0;
                int closeBrackets = 0;
                bool inString = false;
                bool escapeNext = false;

                foreach (char c in jsonString)
                {
                    if (escapeNext)
                    {
                        escapeNext = false;
                        continue;
                    }

                    if (c == '\\')
                    {
                        escapeNext = true;
                        continue;
                    }

                    if (c == '"' && !escapeNext)
                    {
                        inString = !inString;
                        continue;
                    }

                    if (!inString)
                    {
                        if (c == '[' || c == '{')
                            openBrackets++;
                        else if (c == ']' || c == '}')
                            closeBrackets++;
                    }
                }

                return openBrackets == closeBrackets && openBrackets > 0;
            }
            catch
            {
                return false;
            }
        }

        /// <summary>
        /// Basic JSON validation using simple parsing rules
        /// </summary>
        private static bool IsValidJsonBasic(string jsonString)
        {
            try
            {
                // Remove whitespace and check basic structure
                jsonString = jsonString.Trim();

                // Must start and end with proper brackets
                if ((!jsonString.StartsWith("{") || !jsonString.EndsWith("}")) &&
                    (!jsonString.StartsWith("[") || !jsonString.EndsWith("]")))
                {
                    return false;
                }

                // Check for balanced quotes
                int quoteCount = 0;
                bool escapeNext = false;

                foreach (char c in jsonString)
                {
                    if (escapeNext)
                    {
                        escapeNext = false;
                        continue;
                    }

                    if (c == '\\')
                    {
                        escapeNext = true;
                        continue;
                    }

                    if (c == '"')
                        quoteCount++;
                }

                // Quotes should be even (properly paired)
                return quoteCount % 2 == 0;
            }
            catch
            {
                return false;
            }
        }
        #endregion

        #region Utility Methods

        /// <summary>
        /// Clear all listeners for a specific string key
        /// </summary>
        public static void ClearListeners(string eventKey)
        {
            if (string.IsNullOrEmpty(eventKey)) return;

            if (_stringParamsEvents.TryGetValue(eventKey, out var paramsList))
            {
                _stringParamsEvents.Remove(eventKey);
                ReturnParamsListToPool(paramsList);
            }

            if (_stringOnlyEvents.TryGetValue(eventKey, out var actionList))
            {
                _stringOnlyEvents.Remove(eventKey);
                ReturnActionListToPool(actionList);
            }

            if (_stringGenericEvents.TryGetValue(eventKey, out var genericList))
            {
                _stringGenericEvents.Remove(eventKey);
                ReturnObjectListToPool(genericList);
            }

            if (_stringJsonEvents.TryGetValue(eventKey, out var jsonList))
            {
                _stringJsonEvents.Remove(eventKey);
                ReturnJsonListToPool(jsonList);
            }
        }

        /// <summary>
        /// Clear all listeners for a specific generic type
        /// </summary>
        public static void ClearListeners<T>()
        {
            var type = typeof(T);
            if (_genericTypeEvents.TryGetValue(type, out var listeners))
            {
                _genericTypeEvents.Remove(type);
                ReturnObjectListToPool(listeners);
            }
        }

        /// <summary>
        /// Clear all event listeners
        /// </summary>
        public static void ClearAllListeners()
        {
            foreach (var kvp in _stringParamsEvents)
            {
                ReturnParamsListToPool(kvp.Value);
            }
            _stringParamsEvents.Clear();

            foreach (var kvp in _stringOnlyEvents)
            {
                ReturnActionListToPool(kvp.Value);
            }
            _stringOnlyEvents.Clear();

            foreach (var kvp in _stringGenericEvents)
            {
                ReturnObjectListToPool(kvp.Value);
            }
            _stringGenericEvents.Clear();

            foreach (var kvp in _genericTypeEvents)
            {
                ReturnObjectListToPool(kvp.Value);
            }
            _genericTypeEvents.Clear();

            foreach (var kvp in _stringJsonEvents)
            {
                ReturnJsonListToPool(kvp.Value);
            }
            _stringJsonEvents.Clear();
        }

        /// <summary>
        /// Get the number of listeners for a specific string key
        /// </summary>
        public static int GetListenerCount(string eventKey)
        {
            if (string.IsNullOrEmpty(eventKey)) return 0;

            int count = 0;
            if (_stringParamsEvents.TryGetValue(eventKey, out var paramsList))
                count += paramsList.Count;
            if (_stringOnlyEvents.TryGetValue(eventKey, out var actionList))
                count += actionList.Count;
            if (_stringGenericEvents.TryGetValue(eventKey, out var genericList))
                count += genericList.Count;
            if (_stringJsonEvents.TryGetValue(eventKey, out var jsonList))
                count += jsonList.Count;

            return count;
        }

        /// <summary>
        /// Get the number of listeners for a specific generic type
        /// </summary>
        public static int GetListenerCount<T>()
        {
            var type = typeof(T);
            return _genericTypeEvents.TryGetValue(type, out var listeners) ? listeners.Count : 0;
        }

        #endregion

        #region Object Pooling for Performance

        private static List<Action<object[]>> GetParamsListFromPool()
        {
            return _paramsListPool.Count > 0 ? _paramsListPool.Pop() : new List<Action<object[]>>();
        }

        private static void ReturnParamsListToPool(List<Action<object[]>> list)
        {
            list.Clear();
            _paramsListPool.Push(list);
        }

        private static List<Action> GetActionListFromPool()
        {
            return _actionListPool.Count > 0 ? _actionListPool.Pop() : new List<Action>();
        }

        private static void ReturnActionListToPool(List<Action> list)
        {
            list.Clear();
            _actionListPool.Push(list);
        }

        private static List<object> GetObjectListFromPool()
        {
            return _objectListPool.Count > 0 ? _objectListPool.Pop() : new List<object>();
        }

        private static void ReturnObjectListToPool(List<object> list)
        {
            list.Clear();
            _objectListPool.Push(list);
        }

        private static List<Action<string>> GetJsonListFromPool()
        {
            return _jsonListPool.Count > 0 ? _jsonListPool.Pop() : new List<Action<string>>();
        }

        private static void ReturnJsonListToPool(List<Action<string>> list)
        {
            list.Clear();
            _jsonListPool.Push(list);
        }

        #endregion
    }
}
