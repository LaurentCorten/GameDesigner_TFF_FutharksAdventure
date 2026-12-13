using System;
using UnityEngine;

namespace FutharksAdventure.Game
{
    /// <summary>
    /// Editor-side validation of the Configs.
    /// </summary>
    internal static class ConfigValidator
    {
        // Reuses the mappers, and so the DTO guards, instead of rewriting the rules
        public static void TryMap(ScriptableObject config, Action mapping, string context = null)
        {
            try
            {
                mapping();
            }
            catch (Exception e)
            {
                string where = context is null ? config.name : $"{config.name} - {context}";
                Debug.LogError($"[{where}] {e.Message}", config);
            }
        }
    }
}