using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using System.Text;
using System.Windows;

namespace RETIAMM.Common.Events
{
    public static class EventHandlerExtensions
    {
        public static DependencyPropertyChangedEventHandler MakeWeak(this DependencyPropertyChangedEventHandler eventHandler, UnregisterDependencyPropertyChangedCallback unregister)
        {
            if (eventHandler == null)
                throw new ArgumentNullException("eventHandler");

            if (eventHandler.Method.IsStatic || eventHandler.Target == null)
                throw new ArgumentException("Only instance methods are supported.", "eventHandler");

            Type wehType = typeof(WeakEventHandler<,>).MakeGenericType(eventHandler.Method.DeclaringType, typeof(DependencyPropertyChangedEventArgs));

            ConstructorInfo wehConstructor = wehType.GetConstructor(new Type[] { typeof(DependencyPropertyChangedEventHandler), typeof(UnregisterDependencyPropertyChangedCallback) });

            IWeakDependencyPropertyChangedEventHandler weh = (IWeakDependencyPropertyChangedEventHandler)wehConstructor.Invoke(new object[] { eventHandler, unregister });
            return weh.Handler;
        }

        public static EventHandler MakeWeak(this EventHandler eventHandler, UnregisterCallback unregister)
        {
            if (eventHandler == null)
                throw new ArgumentNullException("eventHandler");

            if (eventHandler.Method.IsStatic || eventHandler.Target == null)
                throw new ArgumentException("Only instance methods are supported.", "eventHandler");

            Type wehType = typeof(WeakEventHandler<>).MakeGenericType(eventHandler.Method.DeclaringType);

            ConstructorInfo wehConstructor = wehType.GetConstructor(new Type[] { typeof(EventHandler), typeof(UnregisterCallback) });

            IWeakEventHandler weh = (IWeakEventHandler)wehConstructor.Invoke(new object[] { eventHandler, unregister });

            return weh.Handler;
        }

        public static EventHandler<E> MakeWeak<E>(this EventHandler<E> eventHandler, UnregisterCallback<E> unregister) where E : EventArgs
        {
            if (eventHandler == null)
                throw new ArgumentNullException("eventHandler");

            if (eventHandler.Method.IsStatic || eventHandler.Target == null)
                throw new ArgumentException("Only instance methods are supported.", "eventHandler");

            Type wehType = typeof(WeakEventHandler<,>).MakeGenericType(eventHandler.Method.DeclaringType, typeof(E));

            ConstructorInfo wehConstructor = wehType.GetConstructor(new Type[] { typeof(EventHandler<E>), typeof(UnregisterCallback<E>) });

            IWeakEventHandler<E> weh = (IWeakEventHandler<E>)wehConstructor.Invoke(new object[] { eventHandler, unregister });

            return weh.Handler;
        }
    }
}
