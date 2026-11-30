using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Windows.Input;
using RETIAMM.Common.Extensions;
using System.Diagnostics;
using RETIAMM.Common.Events;
using RETIAMM.Contracts.Events;

namespace RETIAMM.MVVM.Commands
{
    public interface ICommpandCompletion<T>
    {
        WeakActionEvent<T> CommandCompleted { get; set; }
    }

    public class RelayCommand<TExecute, TCanExecute, TComplete> : ICommand, ICommpandCompletion<TComplete>
    {
        protected Func<TExecute, TComplete> _fExecute;
        protected Func<TCanExecute, bool> _fCanExecute;

        protected RelayCommand()
            : this(null, x => true)
        {
        }

        public RelayCommand(Action execute)
            : this(execute, () => true)
        {
        }

        public RelayCommand(Func<TExecute, TComplete> fExecute)
            : this(fExecute, x => true)
        {
        }

        public RelayCommand(Func<bool> fCanExecute)
            : this(null, fCanExecute != null ? new Func<TCanExecute, bool>(canExe => fCanExecute()) : null)
        {
        }

        public RelayCommand(Action execute, Func<bool> fCanExecute)
            : this(new Func<TExecute, TComplete>(exe =>
                                                {
                                                    if (execute != null)
                                                        execute();
                                                    return default(TComplete);
                                                }
                                                ),
                    fCanExecute != null ? new Func<TCanExecute, bool>(canExe => fCanExecute()) : null)
        {
        }

        public RelayCommand(Func<TExecute, TComplete> fExecute, Func<TCanExecute, bool> fCanExecute)
            : this(fExecute, fCanExecute, null)
        {
        }

        public RelayCommand(Func<bool> fCanExecute, Action<TComplete> completed)
            : this(null, fCanExecute != null ? new Func<TCanExecute, bool>(canExe => fCanExecute()) : null, completed)
        {
        }

        public RelayCommand(Func<TCanExecute, bool> fCanExecute, Action<TComplete> completed)
            : this(null, fCanExecute, completed)
        {
        }

        public RelayCommand(Func<TExecute, TComplete> fExecute, Func<TCanExecute, bool> fCanExecute, Action<TComplete> completed)
        {
            _fExecute = fExecute.With(x => x, new Func<TExecute, TComplete>(this.OnExecute));
            _fCanExecute = fCanExecute;
            this.CommandCompleted = new WeakActionEvent<TComplete>();
            if (completed != null)
                this.CommandCompleted += completed;
        }

        public virtual WeakActionEvent<TComplete> CommandCompleted { get; set; }

        public event EventHandler CanExecuteChanged
        {
            add
            {
                if (_fCanExecute != null)
                    CommandManager.RequerySuggested += value;
            }

            remove
            {
                if (_fCanExecute != null)
                    CommandManager.RequerySuggested -= value;
            }
        }

        [DebuggerStepThrough]
        public bool CanExecute(object parameter)
        {
            return CanExecute(parameter is TCanExecute ? (TCanExecute)parameter : default(TCanExecute));
        }


        private bool _lastCanExecute = false;

        [DebuggerStepThrough]
        public bool CanExecute(TCanExecute parameter)
        {
            bool canExecute = false;

            if (_fCanExecute == null)
                canExecute = true;
            else
                canExecute = _fCanExecute(parameter);

            if (canExecute != _lastCanExecute)
            {
                _lastCanExecute = canExecute;
                RaiseCanExecuteChanged();
            }

            return canExecute;
        }

        protected virtual TComplete OnExecute(TExecute parameter)
        {
            return default(TComplete);
        }

        public void Execute(object parameter)
        {
            Execute((TExecute)parameter);
        }

        public virtual TComplete Execute()
        {
            return Execute(default(TExecute));
        }

        public virtual TComplete Execute(TExecute parameter)
        {
            TComplete complete;

            if (_fExecute != null)
                complete = _fExecute(parameter);
            else
                complete = default(TComplete);

            OnCompletedAction(complete);

            return complete;
        }

        protected virtual void OnCompletedAction(TComplete complete)
        {
            WeakActionEvent<TComplete> handler = CommandCompleted;
            if (handler != null)
                handler.Invoke(complete);
        }

        public void RaiseCanExecuteChanged()
        {
            CommandManager.InvalidateRequerySuggested();
        }
    }

    public class RelayCommand : RelayCommand<object, object, object>
    {
        protected RelayCommand()
            : this((Func<object, object>)null)
        {
        }

        public RelayCommand(Action execute)
            : base(execute)
        {
        }

        public RelayCommand(Action execute, Func<bool> fCanExecute)
            : base(execute, fCanExecute)
        {
        }

        public RelayCommand(Func<object, object> fExecute)
            : base(fExecute)
        {
        }

        public RelayCommand(Func<bool> fCanExecute)
            : base(fCanExecute)
        {
        }

        public RelayCommand(Func<object, object> fExecute, Func<bool> fCanExecute)
            : base(fExecute, o => fCanExecute.With(x => x()))
        {
        }
    }
}
