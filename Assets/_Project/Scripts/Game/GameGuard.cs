using System;



namespace FutharksAdventure.Game
{
    internal static class GameGuard
    {
        public static T NotNull<T>(T value, string paramName) where T : class
        {
            if (value is UnityEngine.Object valueUnity)
                if (valueUnity == null) throw new ArgumentNullException(paramName);
                else return value;
            
            return value ?? throw new ArgumentNullException(paramName);
        }
    }
}
