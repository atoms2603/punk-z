using System;
using UnityEngine;

namespace Core.Utilities
{
    /// <summary>
    /// Timestamp type for DateTime attribute
    /// </summary>
    public enum TimestampType
    {
        Auto,           // Auto-detect based on value
        Seconds,        // Force Unix seconds
        Milliseconds    // Force Unix milliseconds
    }
    
    /// <summary>
    /// Attribute to display a long field as a DateTime in the inspector.
    /// Automatically detects if the value is in Unix seconds or milliseconds.
    /// </summary>
    [AttributeUsage(AttributeTargets.Field, AllowMultiple = false)]
    public class DateTimeAttribute : PropertyAttribute
    {
        public bool ShowTimestamp { get; set; }
        public string DateFormat { get; set; }
        public TimestampType TimestampType { get; set; }
        
        public DateTimeAttribute()
        {
            ShowTimestamp = true;
            DateFormat = "yyyy-MM-dd HH:mm:ss";
            TimestampType = TimestampType.Auto;
        }
        
        public DateTimeAttribute(string dateFormat)
        {
            ShowTimestamp = true;
            DateFormat = dateFormat;
            TimestampType = TimestampType.Auto;
        }
        
        public DateTimeAttribute(bool showTimestamp, string dateFormat = "yyyy-MM-dd HH:mm:ss")
        {
            ShowTimestamp = showTimestamp;
            DateFormat = dateFormat;
            TimestampType = TimestampType.Auto;
        }
        
        public DateTimeAttribute(TimestampType timestampType, string dateFormat = "yyyy-MM-dd HH:mm:ss")
        {
            ShowTimestamp = true;
            DateFormat = dateFormat;
            TimestampType = timestampType;
        }
        
        public DateTimeAttribute(TimestampType timestampType, bool showTimestamp, string dateFormat = "yyyy-MM-dd HH:mm:ss")
        {
            ShowTimestamp = showTimestamp;
            DateFormat = dateFormat;
            TimestampType = timestampType;
        }
    }
}
