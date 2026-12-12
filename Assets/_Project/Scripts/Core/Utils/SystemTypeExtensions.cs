using System;
using System.Collections.Generic;

namespace FutharksAdventure.Core
{
    public static class SystemTypeExtensions
    {
        // Fisher-Yates algo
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
