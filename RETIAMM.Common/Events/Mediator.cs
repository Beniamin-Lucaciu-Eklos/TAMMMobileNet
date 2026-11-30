using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Reflection;
using System.Text;
using System.Windows;
using System.Windows.Threading;

namespace RETIAMM.Common.Events
{
    public class Mediator : IMediator
    {
        private static readonly Mediator _instance = new Mediator();
        private static readonly object _syncLock = new object();
        private readonly Dictionary<object, List<WeakAction>> _registeredHandlers = new Dictionary<object, List<WeakAction>>();

        static Mediator()
        {
        }

        protected Mediator()
        {
        }

        public static Mediator Instance { get { return _instance; } }

        private void RegisterHandler(object key, Type actionType, Delegate handler)
        {
            var action = new WeakAction(handler.Target, actionType, handler.Method);

            lock (_syncLock)
            {
                List<WeakAction> actions;
                if (_registeredHandlers.TryGetValue(key, out actions))
                {
                    if (actions.Count > 0)
                    {
                        WeakAction wa = actions[0];
                        if (wa.ActionType != actionType && !wa.ActionType.IsAssignableFrom(actionType))
                            throw new ArgumentException("Invalid key passed to RegisterHandler - existing handler has incompatible parameter type");
                    }

                    actions.Add(action);
                }
                else
                {
                    actions = new List<WeakAction> { action };
                    _registeredHandlers.Add(key, actions);
                }
            }
        }

        private void UnregisterHandler(object key, Type actionType, Delegate handler)
        {
            lock (_syncLock)
            {
                List<WeakAction> actions;
                if (_registeredHandlers.TryGetValue(key, out actions))
                {
                    actions.RemoveAll(wa => handler == wa.GetMethod() && actionType == wa.ActionType);

                    if (actions.Count == 0)
                        _registeredHandlers.Remove(key);
                }
            }
        }

        public void RegisterIfNotInDesignMode(object view)
        {
            if (!DesignerProperties.GetIsInDesignMode(new DependencyObject()))
            {
                Register(view);
            }
        }

        public void Register(object view)
        {
            foreach (var mi in view.GetType().GetMethods(BindingFlags.Instance | BindingFlags.Static | BindingFlags.NonPublic | BindingFlags.Public))
            {
                foreach (var attribute in mi.GetCustomAttributes(typeof(MediatorMessageSinkAttribute), true))
                {
                    var attrSink = (MediatorMessageSinkAttribute)attribute;
                    var pi = mi.GetParameters();
                    if (pi.Length != 1)
                        throw new InvalidCastException("Cannot cast " + mi.Name + " to Action<T> delegate type");

                    Type actionType = typeof(Action<>).MakeGenericType(pi[0].ParameterType);
                    object key = (attrSink.MessageKey) ?? actionType;

                    if (mi.IsStatic)
                        RegisterHandler(key, actionType, Delegate.CreateDelegate(actionType, mi));
                    else
                        RegisterHandler(key, actionType, Delegate.CreateDelegate(actionType, view, mi.Name));
                }
            }
        }

        public void UnregisterIfNotInDesignMode(object view)
        {
            if (!DesignerProperties.GetIsInDesignMode(new DependencyObject()))
            {
                Unregister(view);
            }
        }

        public void Unregister(object view)
        {
            foreach (var mi in view.GetType().GetMethods(BindingFlags.Instance | BindingFlags.Static | BindingFlags.NonPublic | BindingFlags.Public))
            {
                foreach (var attribute in mi.GetCustomAttributes(typeof(MediatorMessageSinkAttribute), true))
                {
                    var attrSink = (MediatorMessageSinkAttribute)attribute;
                    var pi = mi.GetParameters();
                    if (pi.Length != 1)
                        throw new InvalidCastException("Cannot cast " + mi.Name + " to Action<T> delegate type.");

                    Type typeAction = typeof(Action<>).MakeGenericType(pi[0].ParameterType);
                    object key = (attrSink.MessageKey) ?? typeAction;

                    if (mi.IsStatic)
                        UnregisterHandler(key, typeAction, Delegate.CreateDelegate(typeAction, mi));
                    else
                        UnregisterHandler(key, typeAction, Delegate.CreateDelegate(typeAction, view, mi.Name));
                }
            }
        }

        public void RegisterHandler<T>(string key, Action<T> handler)
        {
            RegisterHandler(key, handler.GetType(), handler);
        }

        public void RegisterHandler<T>(Action<T> handler)
        {
            RegisterHandler(typeof(Action<T>), handler.GetType(), handler);
        }

        public void UnregisterHandler<T>(string key, Action<T> handler)
        {
            UnregisterHandler(key, handler.GetType(), handler);
        }

        public void UnregisterHandler<T>(Action<T> handler)
        {
            UnregisterHandler(typeof(Action<T>), handler.GetType(), handler);
        }

        public bool NotifyColleagues<T>(string key, T message)
        {
            return NotifyColleaguesCore((object)key, message);
        }

        public bool NotifyColleagues<T>(T message)
        {
            Type actionType = typeof(Action<>).MakeGenericType(typeof(T));

            var _handlerKeys = from key in _registeredHandlers.Keys
                               where key is Type && ((Type)key).IsAssignableFrom(actionType)
                               select key;

            bool notified = false;
            foreach (var key in _handlerKeys)
                notified |= NotifyColleaguesCore(key, message);

            return notified;
        }

        public void NotifyColleaguesAsync<T>(string key, T message)
        {
            Func<string, T, bool> fNotify = NotifyColleagues;
            fNotify.BeginInvoke(key, message, ia =>
            {
                try
                {
                    fNotify.EndInvoke(ia);
                }
                catch
                {
                    //intentionally empty
                }
            }, null);
        }

        public void NotifyColleaguesAsync<T>(T message)
        {
            Func<T, bool> fNotify = NotifyColleagues;
            fNotify.BeginInvoke(message, ia =>
            {
                try
                {
                    fNotify.EndInvoke(ia);
                }
                catch
                {
                    //intentionally empty
                }
            }, null);
        }

        protected virtual bool NotifyColleaguesCore(object key, object message)
        {
            List<WeakAction> actions;
            List<WeakAction> copiedActions = new List<WeakAction>();

            lock (_registeredHandlers)
            {
                if (!_registeredHandlers.TryGetValue(key, out actions))
                {
                    return false;
                }
                else
                {
                    foreach (var action in actions)
                    {
                        copiedActions.Add(action);
                    }
                }
            }

            foreach (var cb in copiedActions)
            {
                Delegate action = cb.GetMethod();

                if (action != null)
                    action.DynamicInvoke(message);
            }

            lock (_registeredHandlers)
            {
                actions.RemoveAll(wa => wa.HasBeenCollected);
            }

            return true;
        }
    }
}
