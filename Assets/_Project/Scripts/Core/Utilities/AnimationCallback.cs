using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Events;

namespace Core.Utilities
{
    public class AnimationCallback : MonoBehaviour
    {
        public List<string> animationEvents = new List<string>();
        
        public UnityEvent<string> OnEventTriggered = new();

        public void TriggerEventString(string eventName)
        {
            OnEventTriggered?.Invoke(eventName);
        }
        
        public void TriggerEvent(int eventIndex)
        {
            if (eventIndex < 0 || eventIndex >= animationEvents.Count)
            {
                Debug.LogError($"AnimationCallback: Event index {eventIndex} is out of range.");
                return;
            }
            OnEventTriggered?.Invoke(animationEvents[eventIndex]);
        }
    }
}