using System;
using UnityEngine;

namespace FutharksAdventure.Game
{
    /// <summary>
    /// Validation des Config dans l'éditeur : on réutilise le mapper (donc les gardes des DTO)
    /// au lieu de réécrire les règles. Une erreur = un message cliquable dans la console, rien n'est bloqué.
    /// </summary>
    internal static class ConfigValidator
    {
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