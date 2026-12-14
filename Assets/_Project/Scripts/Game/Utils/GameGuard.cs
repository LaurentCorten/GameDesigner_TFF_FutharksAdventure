using System;



namespace FutharksAdventure.Game
{
    /// <summary>
    /// Argument guards for the Game side. NotNull also catches destroyed or unassigned Unity objects, which are not truly null.
    /// </summary>
    internal static class GameGuard
    {
        public static T NotNull<T>(T value, string paramName) where T : class
        {
            if (value is UnityEngine.Object valueUnity)
                if (valueUnity == null) throw new ArgumentNullException(paramName);
                else return value;

            return value ?? throw new ArgumentNullException(paramName);
        }

        public static int InRange(int value, int min, int max, string paramName)
        {
            if (value < min || value > max)
                throw new ArgumentOutOfRangeException(paramName, value, $"Must be in [{min}, {max}]");
            else
                return value;
        }
    }
}
