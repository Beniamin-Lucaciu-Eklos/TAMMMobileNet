using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Windows;

namespace RETIAMM.MVVM.ModernUI.Behaviors
{
    public abstract class BehaviorOf<THost> : IBehavior where THost : DependencyObject
    {
        private readonly WeakReference _hostReference;
        private bool _isUpdating;
        private bool _avoidReentrancyOnUpdate;

        protected BehaviorOf(DependencyObject host)
            : this(host, false)
        {
        }

        protected BehaviorOf(DependencyObject host, bool avoidReentrancyOnUpdate)
        {
            _hostReference = new WeakReference(host);
            _avoidReentrancyOnUpdate = avoidReentrancyOnUpdate;
            _isUpdating = false;
        }

        public bool IsApplicable()
        {
            var host = GetHost();

            return host != null && IsApplicable(host);
        }

        protected virtual bool IsApplicable(THost host)
        {
            return true;
        }

        public void Attach()
        {
            var host = GetHost();

            if (host != null)
            {
                Attach(host);
            }
        }

        protected virtual void Attach(THost host)
        {
        }

        public void Detach()
        {
            var host = GetHost();

            if (host != null)
            {
                Detach(host);
            }
        }

        protected virtual void Detach(THost host)
        {
        }

        public void Update()
        {
            if (_isUpdating)
                return;

            _isUpdating = _avoidReentrancyOnUpdate;
            try
            {
                var host = GetHost();

                if (host != null)
                {
                    Update(host);
                }
            }
            finally
            {
                _isUpdating = false;
            }
        }

        protected abstract void Update(THost host);

        protected void TryUpdate(Action<THost> update)
        {
            var host = GetHost();

            if (host != null)
            {
                update(host);
            }
        }

        protected THost GetHost()
        {
            return (THost)_hostReference.Target;
        }
    }
}
