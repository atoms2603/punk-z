using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using Core.Utilities;
using Unity.VisualScripting;
using Core.EventModule;
using Core.Pool;

namespace Core.UIModule
{
    /// <summary>
    /// Central navigation and history manager for UIModule.
    /// Uses PoolManager for efficient UI object spawning and despawning.
    /// </summary>
    public class UIManager : MonoSingleton<UIManager>
    {
        public const string UI_SHOW_EVENT = "UI.Show";
        public const string UI_HIDE_EVENT = "UI.Hide";
        
        private Transform _hudRoot;
        private Transform _popupRoot;
        private Transform _topRoot;
        private Transform _tutorialRoot;
        
        private Dictionary<UILayer, GameObject> _blockingUIRoots = new();
        
        [SerializeField]
        private int sortingOrderPerLayer = 100;

        private readonly Stack<BaseScreen> _screenStack = new();
        private readonly List<BaseWindow> _windows = new();
        private readonly Stack<BasePopup> _popupStack = new();
        private readonly Dictionary<string, UIHandle> _openById = new();
        private readonly Dictionary<BaseUI, UILayer> _uiLayer = new();
        [SerializeField] private GameObject _splashUI;
        
        public bool IsInitialized { get; private set; }
        
        private bool _showingSplash;

        protected override void Awake()
        {
            base.Awake();
            
            // Backfill roots from UIRoot if not assigned
            var root = GetComponent<UIRoot>() ?? FindFirstObjectByType<UIRoot>();
            if (root != null)
            {
                _hudRoot = _hudRoot ? _hudRoot : root.HUDLayer;
                _popupRoot = _popupRoot ? _popupRoot : root.PopupLayer;
                _topRoot = _topRoot ? _topRoot : root.TopLayer;
                _tutorialRoot = _tutorialRoot ? _tutorialRoot : root.TutorialLayer;
            }

            SetupRootUI();
            SetupBlockingUI();
            
            if (_splashUI != null)
            {
                _showingSplash = true;
                _splashUI.SetActive(true);
            }
            
            IsInitialized = true;
        }

        private void SetupRootUI()
        {
            if (_hudRoot != null)
            {
                var canvas = _hudRoot.GetOrAddComponent<Canvas>();
                canvas.overrideSorting = true;
                canvas.sortingOrder = (int)UILayer.HUD * sortingOrderPerLayer;
            }

            if (_popupRoot != null)
            {
                var canvas = _popupRoot.GetOrAddComponent<Canvas>();
                canvas.overrideSorting = true;
                canvas.sortingOrder = (int)UILayer.Popup * sortingOrderPerLayer;
            }
            
            if (_topRoot != null)
            {
                var canvas = _topRoot.GetOrAddComponent<Canvas>();
                canvas.overrideSorting = true;
                canvas.sortingOrder = (int)UILayer.Top * sortingOrderPerLayer;
            }
            
            if (_tutorialRoot != null)
            {
                var canvas = _tutorialRoot.GetOrAddComponent<Canvas>();
                canvas.overrideSorting = true;
                canvas.sortingOrder = (int)UILayer.Tutorial * sortingOrderPerLayer;
            }
        }

        #region Public API (ID-driven)
        
        public bool IsOpen(string uiId)
        {
            return _openById.TryGetValue(uiId, out var handle) && handle.IsOpen;
        }

        public BaseScreen ChangeScreen(string uiId, UIParam payload = null)
        {
            if (_showingSplash)
            {
                _showingSplash = false;
                _splashUI.SetActive(false);
            }
            if (_screenStack.Count > 0)
            {
                var top = _screenStack.Pop();
                DespawnUI(top.gameObject);
            }
            
            return ShowScreen(uiId, payload);
        }

        public BaseWindow ShowWindow(string uiId, UIParam payload = null)
        {
            var instance = SpawnUI(uiId, UILayer.HUD);
            if (instance == null) return null;

            var window = instance.GetComponent<BaseWindow>();
            if (window == null)
            {
                Debug.LogError($"[UIModule] UI '{uiId}' is not a Window.");
                DespawnUI(instance);
                return null;
            }

            PushWindow(window, uiId, UILayer.HUD, payload);
            return window;
        }

        public BasePopup ShowPopup(string uiId, UIParam payload = null, UILayer layer = UILayer.Popup)
        {
            var instance = SpawnUI(uiId, layer);
            if (instance == null) return null;

            var popup = instance.GetComponent<BasePopup>();
            if (popup == null)
            {
                Debug.LogError($"[UIModule] UI '{uiId}' is not a Popup.");
                DespawnUI(instance);
                return null;
            }
            
            PushPopup(popup, uiId, layer, payload);
            return popup;
        }

        public BasePopup ShowPopup<TResult>(string uiId)
        {
            return ShowPopup<TResult>(uiId, null);
        }

        public BasePopup ShowPopup<TResult>(string uiId, UIParam payload, Action<TResult> onResult = null, UILayer layer = UILayer.Popup)
        {
            var instance = SpawnUI(uiId, layer);
            if (instance == null) return null;

            var popup = instance.GetComponent<BasePopup>();
            if (popup == null)
            {
                Debug.LogError($"[UIModule] UI '{uiId}' is not a Popup.");
                DespawnUI(instance);
                return null;
            }

            TrySubscribePopupResult(popup, onResult);
            
            PushPopup(popup, uiId, layer, payload);
            return popup;
        }

        #endregion

        #region Hide

        public void CloseWindow(BaseWindow window)
        {
            if (window == null) return;
            if (_windows.Remove(window))
            {
                DespawnUI(window.gameObject);
                if (_openById.ContainsKey(window.Id))
                {
                    _openById.Remove(window.Id);
                }
            }
        }
        
        public void CloseWindow(string uiId)
        {
            if (string.IsNullOrEmpty(uiId)) return;
            if (_openById.TryGetValue(uiId, out var handle) && handle != null && handle.Instance != null)
            {
                var window = handle.Instance.GetComponent<BaseWindow>();
                CloseWindow(window);
            }
        }

        public void CloseTopWindow()
        {
            if (_windows.Count == 0) return;
            var top = _windows[^1];
            CloseWindow(top);
        }
        
        public void ClosePopup(string uiId)
        {
            if (string.IsNullOrEmpty(uiId)) return;
            if (_openById.TryGetValue(uiId, out var handle) && handle != null && handle.Instance != null)
            {
                var popup = handle.Instance.GetComponent<BasePopup>();
                ClosePopup(popup);
                return;
            }
            
            var popupInStack = _popupStack.FirstOrDefault(p => p.Id == uiId);
            if (popupInStack == null)
            {
                Debug.LogWarning("[UIModule] No open popup found with ID: " + uiId);
                return;
            }
            
            ClosePopup(popupInStack);
        }

        public void ClosePopup(BasePopup popup)
        {
            if (popup == null) return;
            if (_popupStack.Contains(popup))
            {
                // Remove specific popup from stack
                var tempStack = new Stack<BasePopup>();
                while (_popupStack.Count > 0)
                {
                    var top = _popupStack.Pop();
                    if (top == popup)
                    {
                        DespawnUI(top.gameObject);
                        break;
                    }
                    else
                    {
                        tempStack.Push(top);
                    }
                }

                while (tempStack.Count > 0)
                {
                    _popupStack.Push(tempStack.Pop());
                }

                if (_openById.ContainsKey(popup.Id))
                {
                    _openById.Remove(popup.Id);
                }
            }
        }

        public void CloseTopPopup()
        {
            if (_popupStack.Count == 0) return;
            ClosePopup(_popupStack.Peek());
        }

        public void CloseAllPopups()
        {
            while (_popupStack.Count > 0)
            {
                ClosePopup(_popupStack.Peek());
            }
        }

        public void Back()
        {
            if (_popupStack.Count > 0)
            {
                CloseTopPopup();
                return;
            }

            if (_windows.Count > 0)
            {
                CloseTopWindow();
                return;
            }

            if (_screenStack.Count > 1)
            {
                var top = _screenStack.Pop();
                DespawnUI(top.gameObject);
                return;
            }
        }

        #endregion

        #region Internals

        private GameObject SpawnUI(string uiId, UILayer layer)
        {
            var parent = GetLayerRoot(layer);
            if (parent == null)
            {
                Debug.LogError($"[UIModule] Missing layer root for {layer}.");
                return null;
            }

            var instance = PoolManager.Spawn(uiId, Vector3.zero, Quaternion.identity, parent);
            if (instance != null)
            {
                instance.name = uiId; // Use registration ID as name for clarity
            }
            else
            {
                Debug.LogError($"[UIModule] Failed to spawn UI '{uiId}' from PoolManager.");
                return null;
            }
            
            // Reset UI RectTransform to fill parent
            var rt = instance.GetComponent<RectTransform>();
            if (rt != null)
            {
                rt.anchorMin = Vector2.zero;
                rt.anchorMax = Vector2.one;
                rt.anchoredPosition = Vector2.zero;
                rt.sizeDelta = Vector2.zero;
                rt.localScale = Vector3.one;
            }

            var baseUI = instance.GetComponent<BaseUI>();
            _uiLayer[baseUI] = layer;
            PushShowUIEvent(uiId, layer);
            
            return instance;
        }

        private void DespawnUI(GameObject instance)
        {
            if (instance == null) return;
            PoolManager.Despawn(instance.gameObject);
            var baseUI = instance.GetComponent<BaseUI>();
            if (baseUI != null)
            {
                if (_uiLayer.TryGetValue(baseUI, out var layer))
                {
                    _uiLayer.Remove(baseUI);
                    PushHideUIEvent(baseUI.Id, layer);
                }
            }
        }

        private Transform GetLayerRoot(UILayer layer) => layer switch
        {
            UILayer.HUD => _hudRoot,
            UILayer.Popup => _popupRoot,
            UILayer.Top => _topRoot,
            UILayer.Tutorial => _tutorialRoot,
            _ => _hudRoot
        };

        private void PushScreen(BaseScreen screen, string id, UIParam payload)
        {
            if (_screenStack.Count > 0)
            {
                var current = _screenStack.Peek();
                current.OnFocusLost();
                current.OnHide();
            }
            _screenStack.Push(screen);
            screen.OnSetup(payload);
            screen.OnShow();
            screen.OnFocusGained();
            TrackOpen(id, UILayer.Screen, screen.gameObject);
        }

        private void PushWindow(BaseWindow window, string id, UILayer layer, UIParam payload)
        {
            _windows.Add(window);
            window.OnSetup(payload);
            window.OnShow();
            window.OnFocusGained();
            TrackOpen(id, layer, window.gameObject);
        }

        private void PushPopup(BasePopup popup, string id, UILayer layer, UIParam payload)
        {
            _popupStack.Push(popup);
            popup.OnSetup(payload);
            popup.OnShow();
            popup.OnFocusGained();
            TrackOpen(id, layer, popup.gameObject);
        }

        private BaseScreen ShowScreen(string uiId, UIParam payload = null)
        {
            var instance = SpawnUI(uiId, UILayer.Screen);
            if (instance == null) return null;

            var screen = instance.GetComponent<BaseScreen>();
            if (screen == null)
            {
                Debug.LogError($"[UIModule] UI '{uiId}' is not a Screen.");
                DespawnUI(instance);
                return null;
            }
            
            PushScreen(screen, uiId, payload);
            return screen;
        }

        private void TrackOpen(string id, UILayer layer, GameObject instance)
        {
            if (string.IsNullOrEmpty(id)) return;
            _openById[id] = new UIHandle(id, layer, instance);
        }

        private void TrySubscribePopupResult<TResult>(BasePopup popup, Action<TResult> onResult)
        {
            if (onResult == null) return;
            var t = popup.GetType();
            while (t != null && t != typeof(object))
            {
                if (t.IsGenericType && t.GetGenericTypeDefinition() == typeof(BasePopup<,>))
                {
                    var genArgs = t.GetGenericArguments();
                    if (genArgs.Length == 2 && genArgs[1] == typeof(TResult))
                    {
                        var eventInfo = t.GetEvent("Completed");
                        if (eventInfo != null)
                        {
                            var handlerType = typeof(Action<>).MakeGenericType(typeof(TResult));
                            var handler = Delegate.CreateDelegate(handlerType, onResult.Target, onResult.Method);
                            eventInfo.AddEventHandler(popup, handler);
                        }
                    }
                    return;
                }
                t = t.BaseType;
            }
            Debug.LogWarning($"[UIModule] Popup '{popup.GetType().Name}' does not expose Completed event with result type {typeof(TResult).Name}.");
        }

        #endregion

        #region Getters
        
        public string GetScreen()
        {
            var root = GetLayerRoot(UILayer.Screen);
            if (root == null || root.childCount == 0) return "";

            var go = root.GetChild(0);
            return go == null ? "" : go.name;
        }

        public string GetPopup()
        {
            var root = GetLayerRoot(UILayer.Screen);

            if (root== null || root.childCount == 0) return "";
            var go = root.GetChild(0);
            return go == null ? "" : go.name;
        }

        public bool IsScreenActive(string uiId)
        {
            return GetActiveScreen(uiId) != null;
        }

        public bool IsWindowActive(string uiId, bool mustOnTop = true)
        {
            return GetActiveWindow(uiId, mustOnTop) != null;
        }

        public bool IsPopupActive(string uiId, bool mustOnTop = true)
        {
            return GetActivePopup(uiId, mustOnTop) != null;
        }

        public BaseScreen GetActiveScreen(string uiId)
        {
            if (_screenStack.Count == 0) return null;
            var screen = _screenStack.Peek();
            return screen != null && screen.Id == uiId ? screen : null;
        }

        public BaseWindow GetActiveWindow(string uiId, bool mustOnTop = true)
        {
            if (_windows.Count == 0) return null;
            if (mustOnTop)
            {
                var window = _windows[^1];
                return window != null && window.Id == uiId ? window : null;
            }
            
            return _windows.FirstOrDefault(w => w.Id == uiId);
        }

        public BasePopup GetActivePopup(string uiId, bool mustOnTop = true)
        {
            if (_popupStack.Count == 0) return null;
            if (mustOnTop)
            {
                var popup = _popupStack.Peek();
                return popup != null && popup.Id == uiId ? popup : null;
            }
            
            return _popupStack.FirstOrDefault(p => p.Id == uiId);
        }
        
        private void PushShowUIEvent(string uiId, UILayer layer)
        {
            EventManager.InvokeEvent(UI_SHOW_EVENT, uiId, layer);
        }

        private void PushHideUIEvent(string uiId, UILayer layer)
        {
            EventManager.InvokeEvent(UI_HIDE_EVENT, uiId, layer);
        }

        #endregion

        #region Blocking UI

        private void SetupBlockingUI()
        {
            if (_blockingUIRoots.Count > 0) return;
            
            foreach (UILayer layer in Enum.GetValues(typeof(UILayer)))
            {
                var root = GetLayerRoot(layer);
                if (root != null)
                {
                    var blockingGO = new GameObject($"BlockingUI_{layer}");
                    
                    var rectTransform = blockingGO.GetOrAddComponent<RectTransform>();
                    rectTransform.SetParent(root, false);
                    rectTransform.anchorMin = Vector2.zero;
                    rectTransform.anchorMax = Vector2.one;
                    rectTransform.anchoredPosition = Vector2.zero;
                    rectTransform.sizeDelta = Vector2.zero;
                    rectTransform.localScale = Vector3.one;

                    // Add CanvasGroup to block raycasts
                    var canvasGroup = blockingGO.GetOrAddComponent<CanvasGroup>();
                    canvasGroup.blocksRaycasts = true;
                    canvasGroup.interactable = true;
                    canvasGroup.alpha = 0f; // Invisible but blocks input
                    
                    // Setting Sorting Order to just below next UI layer
                    var canvas = blockingGO.GetOrAddComponent<Canvas>();
                    canvas.overrideSorting = true;
                    canvas.sortingOrder = ((int)layer + 1) * sortingOrderPerLayer - 1;
                    
                    // Add Image to block input
                    var image = blockingGO.GetOrAddComponent<UnityEngine.UI.Image>();
                    image.color = Color.clear;
                    
                    // Add graphic Raycaster
                    blockingGO.GetOrAddComponent<UnityEngine.UI.GraphicRaycaster>();

                    blockingGO.SetActive(false);
                    _blockingUIRoots[layer] = blockingGO;
                }
            }
        }
        
        public void ShowBlockingUI(UILayer layer)
        {
            if (_blockingUIRoots.TryGetValue(layer, out var blockingGO))
            {
                blockingGO.SetActive(true);
            }
        }
        
        public void HideBlockingUI(UILayer layer)
        {
            if (_blockingUIRoots.TryGetValue(layer, out var blockingGO))
            {
                blockingGO.SetActive(false);
            }
        }
        
        public bool IsBlockingUIActive(UILayer layer)
        {
            if (_blockingUIRoots.TryGetValue(layer, out var blockingGO))
            {
                return blockingGO.activeSelf;
            }

            return false;
        }

        #endregion

        public bool IsPointerOverUIObject()
        {
            if (UnityEngine.EventSystems.EventSystem.current == null)
                return false;

            // Use raycast to check if pointer is over UI
            var eventSystem = UnityEngine.EventSystems.EventSystem.current;
            var pointerEventData = new UnityEngine.EventSystems.PointerEventData(eventSystem)
            {
                position = UnityEngine.InputSystem.Mouse.current?.position.ReadValue() ?? Vector2.zero
            };

            var results = new List<UnityEngine.EventSystems.RaycastResult>();
            eventSystem.RaycastAll(pointerEventData, results);
            
            return results.Count > 0;
        }
    }
}
