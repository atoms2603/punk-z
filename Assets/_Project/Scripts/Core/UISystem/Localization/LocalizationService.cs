using System;
using System.Collections.Generic;

namespace Core.UIModule
{
    /// <summary>
    /// Minimal localization service stub. Replace with your real implementation or Unity Localization.
    /// </summary>
    public static class LocalizationService
    {
        public static event Action OnLocaleChanged;

        // In-memory map for demo purposes
        private static readonly Dictionary<string, string> _map = new()
        {
            {"ui.delete", "Delete"},
            {"ui.cancel", "Cancel"},
        };

        public static string Get(string key)
        {
            return key != null && _map.TryGetValue(key, out var value) ? value : key;
        }

        public static void SetLocale(string locale)
        {
            // Swap dictionaries or reload bundles as needed
            OnLocaleChanged?.Invoke();
        }
    }
}

