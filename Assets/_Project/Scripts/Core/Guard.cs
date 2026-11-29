using FutharksAdventure.Core;
using System;

namespace FutharksAdventure.Core
{
    internal static class Guard
    {
        public static T NotNull<T>(T value, string paramName) where T : class
            => value ?? throw new ArgumentNullException(paramName);

        public static int InRange(int value, int min, int max, string paramName)
            => value < min || value > max
                ? throw new ArgumentOutOfRangeException(paramName, value, $"Doit être dans [{min}, {max}]")
                : value;
    }
}