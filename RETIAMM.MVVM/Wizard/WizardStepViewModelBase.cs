using RETIAMM.Contracts.Events;
using RETIAMM.Contracts.IValue;
using RETIAMM.Contracts.WorkOrder;
using RETIAMM.MVVM.ViewModels;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace RETIAMM.MVVM.Wizard
{
    public abstract class WizardStepViewModelBase<TPerformer> : ViewModelBase, IClearable where TPerformer : IDeviceActivityPerformer
    {
        public WeakActionEventBase<WizardStepViewModelBase<TPerformer>> Completed { get; set; }

        private readonly TPerformer _performer;

        protected WizardStepViewModelBase(WizardViewModel<TPerformer> parent, string propertyName, TPerformer performer, string displayName)
            : base(parent, propertyName, false)
        {
            Parent = parent;
            _performer = performer;
            DisplayName = displayName;
            Completed = new WeakActionEvent<WizardStepViewModelBase<TPerformer>>();
            CreateCommands();
        }

        public new WizardViewModel<TPerformer> Parent { get; protected set; }

        public TPerformer Performer
        {
            get { return _performer; }
        }

        public string DisplayName { get; private set; }

        protected abstract void CreateCommands();

        private bool _isCurrentStep;
        public bool IsCurrentStep
        {
            get { return _isCurrentStep; }
            set
            {
                if (value != _isCurrentStep)
                {
                    _isCurrentStep = value;
                    OnPropertyChanged(() => IsCurrentStep);
                }
            }
        }

        public virtual ViewTypesHolder OnNext()
        {
            return null;
        }

        public virtual void BeforeShow()
        {
        }

        public virtual bool RunOnNextAsyncOperations()
        {
            return false;
        }

        public bool IsValidStep { get; protected set; }

        private bool _isCompleted;
        public bool IsCompleted
        {
            get
            {
                return _isCompleted;
            }
            set
            {
                if (_isCompleted != value)
                {
                    _isCompleted = value;
                    OnPropertyChanged(() => IsCompleted);
                }
            }
        }

        protected virtual void OnCompleted()
        {
            WeakActionEventBase<WizardStepViewModelBase<TPerformer>> handler = Completed;
            if (handler != null)
                handler.Invoke(this);
        }

        public virtual void Clear()
        {
            IsValidStep = false;
            IsCompleted = false;
        }
    }
}