using System;
using System.Collections.Generic;

namespace FutharksAdventure.Core
{
    /// <summary>
    /// Event bus: lets publishers and subscribers communicate without knowing each other; each one only depends on the bus.
    /// A new bus is created for each run, then injected.
    /// An event is a struct: its TYPE is the channel, its FIELDS are the data.
    /// </summary>
    public class EventBus
    {
        private readonly Dictionary<Type, List<Delegate>> _subscribers = new Dictionary<Type, List<Delegate>>();

        /// <summary>Subscribes a method to the events of type T. Subscribing the same method twice has no effect.</summary>
        public void Subscribe<T>(Action<T> handler) where T : struct
        {
            Guard.NotNull(handler, nameof(handler));

            if (!_subscribers.TryGetValue(typeof(T), out List<Delegate> handlers))
            {
                handlers = new List<Delegate>();
                _subscribers.Add(typeof(T), handlers);
            }

            if (handlers.Contains(handler))
                return;

            handlers.Add(handler);
        }

        /// <summary>Sends the event to every subscriber of its type.</summary>
        public void Publish<T>(T evt) where T : struct
        {
            if (_subscribers.TryGetValue(typeof(T), out List<Delegate> handlers))
            {
                // ToArray(): iterate over a copy, so that a subscriber can subscribe or unsubscribe during the publish without breaking the loop.
                // The explicit Action<T> type in the foreach casts each element.
                // This cast is safe: only Subscribe<T> fills the typeof(T) slot, and it only stores Action<T> in it.
                foreach (Action<T> handler in handlers.ToArray())
                {
                    handler(evt);
                }
            }
        }

        /// <summary>Unsubscribes a method from the events of type T.</summary>
        public void Unsubscribe<T>(Action<T> handler) where T : struct
        {
            Guard.NotNull(handler, nameof(handler));

            if (_subscribers.TryGetValue(typeof(T), out List<Delegate> handlers))
            {
                handlers.Remove(handler);
            }
        }
    }
}
