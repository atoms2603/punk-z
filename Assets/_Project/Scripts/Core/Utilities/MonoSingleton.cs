using UnityEngine;

namespace Core.Utilities
{
    /// <summary>
    /// Generic MonoBehaviour Singleton base class with configurable options
    /// Provides thread-safe singleton implementation with auto-find and DontDestroyOnLoad support
    /// </summary>
    /// <typeparam name="T">The type that inherits from MonoSingleton</typeparam>
    public abstract class MonoSingleton<T> : MonoBehaviour where T : MonoSingleton<T>
    {
        [Header("Singleton Settings")]
        [SerializeField] protected bool dontDestroyOnLoad = true;
        
        protected virtual bool autoFind { get; } = true;
        protected virtual bool createIfNotFound { get; } = false;

        // Thread-safe singleton instance
        private static T _instance;
        private static readonly object _lock = new object();
        protected static bool _applicationIsQuitting;
        
        /// <summary>
        /// Gets the singleton instance. Creates one if it doesn't exist and createIfNotFound is true.
        /// </summary>
        public static T Instance
        {
            get
            {
                if (_applicationIsQuitting)
                {
                    Debug.LogWarning($"[MonoSingleton] Instance of {typeof(T)} already destroyed. Returning null.");
                    return null;
                }
                
                // Thread-safe singleton pattern
                lock (_lock)
                {
                    if (_instance == null)
                    {
                        // Try to find existing instance in scene
                        _instance = FindFirstObjectByType<T>();
                        
                        if (_instance == null)
                        {
                            // Check if we should create a new instance
                            var tempInstance = CreateTempInstanceForSettings();
                            bool shouldCreate = tempInstance != null && tempInstance.createIfNotFound;
                            
                            if (tempInstance != null)
                            {
                                DestroyImmediate(tempInstance.gameObject);
                            }
                            
                            if (shouldCreate)
                            {
                                CreateNewInstance();
                            }
                        }
                        else
                        {
                            // Found existing instance, initialize it
                            _instance.InitializeSingleton();
                        }
                    }
                    
                    return _instance;
                }
            }
        }
        
        /// <summary>
        /// Checks if an instance exists without creating one
        /// </summary>
        public static bool HasInstance => _instance != null && !_applicationIsQuitting;
        
        /// <summary>
        /// Gets the instance only if it already exists, returns null otherwise
        /// </summary>
        public static T GetExistingInstance()
        {
            return _applicationIsQuitting ? null : _instance;
        }
        
        /// <summary>
        /// Virtual Awake method - override in derived classes if needed
        /// </summary>
        protected virtual void Awake()
        {
            InitializeSingleton();
        }
        
        /// <summary>
        /// Virtual Start method - override in derived classes if needed
        /// </summary>
        protected virtual void Start()
        {
            // Override in derived classes
        }
        
        /// <summary>
        /// Virtual Update method - override in derived classes if needed
        /// </summary>
        protected virtual void Update()
        {
            // Override in derived classes
        }

        /// <summary>
        /// Virtual OnDestroy method - override in derived classes if needed
        /// </summary>
        protected virtual void OnDestroy()
        {
            if (_instance == this)
            {
                _instance = null;
            }
        }
        
        /// <summary>
        /// Virtual method called when singleton is initialized
        /// Override this instead of Awake for singleton-specific initialization
        /// </summary>
        protected virtual void OnSingletonInitialized()
        {
            // Override in derived classes for singleton initialization logic
        }
        
        /// <summary>
        /// Virtual method called when application is quitting
        /// Override this for cleanup logic
        /// </summary>
        protected virtual void OnApplicationQuit()
        {
            _applicationIsQuitting = true;
        }
        
        /// <summary>
        /// Initialize the singleton instance
        /// </summary>
        private void InitializeSingleton()
        {
            if (_instance == null)
            {
                _instance = this as T;
                
                if (dontDestroyOnLoad)
                {
                    DontDestroyOnLoad(gameObject);
                }
                
                OnSingletonInitialized();
            }
            else if (_instance != this)
            {
                Debug.LogWarning($"[MonoSingleton] Multiple instances of {typeof(T)} detected. Destroying duplicate.");
                Destroy(gameObject);
            }
        }
        
        /// <summary>
        /// Create a new singleton instance
        /// </summary>
        private static void CreateNewInstance()
        {
            GameObject singletonObject = new GameObject(typeof(T).Name);
            _instance = singletonObject.AddComponent<T>();
            
            Debug.Log($"[MonoSingleton] Created new instance of {typeof(T)}");
        }
        
        /// <summary>
        /// Create a temporary instance to check settings
        /// </summary>
        private static T CreateTempInstanceForSettings()
        {
            try
            {
                GameObject tempObject = new GameObject("TempSingleton");
                tempObject.hideFlags = HideFlags.HideAndDontSave;
                return tempObject.AddComponent<T>();
            }
            catch
            {
                return null;
            }
        }
        
        /// <summary>
        /// Force destroy the singleton instance
        /// </summary>
        public static void DestroyInstance()
        {
            if (_instance != null)
            {
                if (Application.isPlaying)
                {
                    Destroy(_instance.gameObject);
                }
                else
                {
                    DestroyImmediate(_instance.gameObject);
                }
                _instance = null;
            }
        }
    }
    
    /// <summary>
    /// Non-generic base class for MonoSingleton utilities
    /// </summary>
    public abstract class MonoSingletonBase : MonoBehaviour
    {
        [Header("Singleton Settings")]
        [SerializeField] protected bool autoFind = true;
        [SerializeField] protected bool dontDestroyOnLoad = true;
        [SerializeField] protected bool createIfNotFound = true;

        /// <summary>
        /// Virtual method called when singleton is initialized
        /// </summary>
        protected virtual void OnSingletonInitialized()
        {
            // Override in derived classes
        }
    }
}

