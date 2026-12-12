using System;



namespace FutharksAdventure.Core
{
    /// <summary>
    /// Argument guards for the Core (no Unity reference). Game side: see GameGuard.
    /// </summary>
    internal static class Guard
    {
        public static T NotNull<T>(T value, string paramName) where T : class
            => value ?? throw new ArgumentNullException(paramName);

        public static int InRange(int value, int min, int max, string paramName)
            => value < min || value > max
                ? throw new ArgumentOutOfRangeException(paramName, value, $"Must be in [{min}, {max}]")
                : value;
    }
}