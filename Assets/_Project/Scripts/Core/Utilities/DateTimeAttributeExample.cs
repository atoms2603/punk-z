using UnityEngine;

namespace Core.Utilities
{
    /// <summary>
    /// Example demonstrating how to use the DateTime attribute to display long values as DateTime in the inspector.
    /// </summary>
    public class DateTimeAttributeExample : MonoBehaviour
    {
        [Header("DateTime Attribute Examples")]
        [Tooltip("Basic usage - auto-detects seconds/milliseconds")]
        [DateTime]
        public long createdAt;
        
        [Tooltip("Custom date format without timestamp")]
        [DateTime(false, "MMM dd, yyyy")]
        public long eventDate;
        
        [Tooltip("With custom format showing time")]
        [DateTime(true, "HH:mm:ss")]
        public long sessionStartTime;
        
        [Tooltip("Unix seconds - typical timestamp")]
        [DateTime]
        public long unixSeconds = 1697260800; // Oct 14, 2023
        
        [Tooltip("Unix milliseconds - automatically detected")]
        [DateTime]
        public long unixMilliseconds = 1697260800000; // Oct 14, 2023
        
        [Header("Manual Timestamp Type")]
        [Tooltip("Force seconds - always treated as Unix seconds")]
        [DateTime(TimestampType.Seconds)]
        public long forceSeconds;
        
        [Tooltip("Force milliseconds - always treated as Unix milliseconds")]
        [DateTime(TimestampType.Milliseconds)]
        public long forceMilliseconds;
        
        [Tooltip("Auto-detect (default behavior)")]
        [DateTime(TimestampType.Auto)]
        public long autoDetect;
        
        [Header("Real-World Use Cases")]
        [DateTime]
        public long lastLoginTime;
        
        [DateTime(TimestampType.Milliseconds)]
        public long purchaseTimestamp;
        
        [DateTime(TimestampType.Seconds)]
        public long nextRewardTime;
        
        private void Start()
        {
            // Example: Set current time in seconds
            createdAt = System.DateTime.UtcNow.ToUnixSeconds();
            
            // Example: Set time in milliseconds
            sessionStartTime = System.DateTime.UtcNow.ToUnixMilliseconds();
            
            // Example: Force seconds
            forceSeconds = System.DateTime.UtcNow.ToUnixSeconds();
            
            // Example: Force milliseconds
            forceMilliseconds = System.DateTime.UtcNow.ToUnixMilliseconds();
            
            Debug.Log($"Created At: {createdAt.FromUnixSeconds()}");
            Debug.Log($"Session Start: {sessionStartTime.FromUnixMilliseconds()}");
        }
        
        public void SetLastLogin()
        {
            lastLoginTime = System.DateTime.UtcNow.ToUnixSeconds();
        }
        
        public void SetNextReward(int hoursFromNow)
        {
            nextRewardTime = System.DateTime.UtcNow.AddHours(hoursFromNow).ToUnixSeconds();
        }
    }
}

