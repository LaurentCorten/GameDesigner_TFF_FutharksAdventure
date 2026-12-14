using System;
using System.Collections.Generic;

namespace FutharksAdventure.Core
{
    /// <summary>
    /// Extension methods for .NET types (extensions of project types live next to their type).
    /// </summary>
    public static class SystemTypeExtensions
    {
        /// <summary>
        /// Shuffles the list in place (Fisher-Yates).
        /// </summary>
        internal static void Shuffle<T>(this IList<T> list, Random random)
        {
            for (int i = list.Count - 1; i > 0; i--)
            {
                int j = random.Next(i + 1);
                (list[i], list[j]) = (list[j], list[i]);
            }
        }
    }
}
