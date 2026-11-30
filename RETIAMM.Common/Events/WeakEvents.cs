using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using System.Text;
using System.Windows;

namespace RETIAMM.Common.Events
{
    public delegate void UnregisterCallback(EventHandler eventHandler);

    public delegate void UnregisterCallback<TEventArgs>(EventHandler<TEventArgs> eventHandler) where TEventArgs : EventArgs;

    public delegate void UnregisterDependencyPropertyChangedCallback(DependencyPropertyChangedEventHandler eventHandler);

    public interface IWeakEventHandler
    {
        EventHandler Handler { get; }
    }

    public interface IWeakEventHandler<TEventArgs> where TEventArgs : EventArgs
    {
        EventHandler<TEventArgs> Handler { get; }
    }

    public interface IWeakDependencyPropertyChangedEventHandler
    {
        DependencyPropertyChangedEventHandler Handler { get; }
    }

    public class WeakEventHandler<T> : IWeakEventHandler
        where T : class
    {
        private delegate void OpenEventHandler(T @this, object sender, EventArgs e);
        private WeakReference _targetReference;
        private OpenEventHandler _dOpenHandler;
        private EventHandler _eventHandler;
        private UnregisterCallback _unregister;

        public WeakEventHandler(EventHandler eventHandler, UnregisterCallback unregister)
        {
            _targetReference = new WeakReference(eventHandler.Target);
            _dOpenHandler = (OpenEventHandler)Delegate.CreateDelegate(typeof(OpenEventHandler), null, eventHandler.Method);
            _eventHandler = Invoke;
            _unregister = unregister;
        }

        public void Invoke(object sender, EventArgs e)
        {
            T target = (T)_targetReference.Target;

            if (target != null)
            {
                _dOpenHandler.Invoke(target, sender, e);
            }
            else if (_unregister != null)
            {
                _unregister(_eventHandler);
                _unregister = null;
            }
        }

        public EventHandler Handler { get { return _eventHandler; } }

        public static implicit operator EventHandler(WeakEventHandler<T> weh)
        {
            return weh._eventHandler;
        }
    }

    public class WeakEventHandler<T, TEventArgs> : IWeakEventHandler<TEventArgs>
        where T : class
        where TEventArgs : EventArgs
    {
        private delegate void OpenEventHandler(T @this, object sender, TEventArgs e);
        private WeakReference _targetReference;
        private OpenEventHandler _dOpenHandler;
        private EventHandler<TEventArgs> _eventHandler;
        private UnregisterCallback<TEventArgs> _unregister;

        public WeakEventHandler(EventHandler<TEventArgs> eventHandler, UnregisterCallback<TEventArgs> unregister)
        {
            _targetReference = new WeakReference(eventHandler.Target);
            _dOpenHandler = (OpenEventHandler)Delegate.CreateDelegate(typeof(OpenEventHandler), null, eventHandler.Method);
            _eventHandler = Invoke;
            _unregister = unregister;
        }

        public void Invoke(object sender, TEventArgs e)
        {
            T target = (T)_targetReference.Target;

            if (target != null)
            {
                _dOpenHandler.Invoke(target, sender, e);
            }
            else if (_unregister != null)
            {
                _unregister(_eventHandler);
                _unregister = null;
            }
        }

        public EventHandler<TEventArgs> Handler { get { return _eventHandler; } }

        public static implicit operator EventHandler<TEventArgs>(WeakEventHandler<T, TEventArgs> weh)
        {
            return weh._eventHandler;
        }
    }
}
