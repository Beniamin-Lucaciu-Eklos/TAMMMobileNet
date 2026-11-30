using RETIAMM.Contracts.WorkOrder;
using RETIAMM.MVVM.Commands;
using RETIAMM.MVVM.ViewModels;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using System.Text;
using System.Windows.Input;

namespace RETIAMM.MVVM.Wizard
{
    public delegate void NextEventHandler(object currentStep);

    public class WizardViewModel<TExecutionController> : ViewModelBase, IWizardViewModel where TExecutionController : IDeviceActivityPerformer
    {
        private TExecutionController _executionController;
        private readonly StepManager<TExecutionController> _stepManager;
        private RelayCommand _cmdMoveNext;
        private RelayCommand _cmdMovePrevious;
        private RelayCommand _cmdFinishWizard;
        private RelayCommand _cmdCancel;

        public WizardViewModel(ViewModelBase parent, string propertyName, TExecutionController executionController)
            : base(parent, propertyName, false)
        {
            _stepManager = new StepManager<TExecutionController>();
            _executionController = executionController;
            _isFinishCommandAvailable = true;
        }

        public ReadOnlyCollection<WizardStep<TExecutionController>> Steps
        {
            get
            {
                return new ReadOnlyCollection<WizardStep<TExecutionController>>(_stepManager.Steps);
            }
        }

        public TExecutionController ExecutionController
        {
            get { return _executionController; }
            private set { _executionController = value; }
        }

        public LinkedListNode<WizardStep<TExecutionController>> CurrentLinkedListStep
        {
            get { return _stepManager.CurrentLinkedListStep; }
            private set
            {
                if (value == _stepManager.CurrentLinkedListStep)
                    return;

                PerformActionsOnCurrentLinkedListStep(value);

                OnPropertyChanged(() => CurrentLinkedListStep);
                OnPropertyChanged(() => IsOnLastStep);
            }
        }

        public void ProvideSteps(List<WizardStep<TExecutionController>> steps)
        {
            _stepManager.ProvideSteps(steps);
            PerformActionsOnCurrentLinkedListStep(_stepManager.FirstStep);
        }

        public virtual bool Cancel()
        {
            ClearStepsStatus();
            MoveToStep(_stepManager.FirstStep);
            return true;
        }

        public ICommand CancelCommand
        {
            get
            {
                if (_cmdCancel == null)
                    _cmdCancel = new RelayCommand(() => { Cancel(); });

                return _cmdCancel;
            }
        }

        private bool _isCancelCommandAvailable;
        public bool IsCancelCommandAvailable
        {
            get { return _isCancelCommandAvailable; }
            set
            {
                if (_isCancelCommandAvailable != value)
                {
                    _isCancelCommandAvailable = value;
                    OnPropertyChanged(() => IsCancelCommandAvailable);
                }
            }
        }

        public ICommand MovePreviousCommand
        {
            get
            {
                if (_cmdMovePrevious == null)
                    _cmdMovePrevious = new RelayCommand(() => MoveToPreviousStep(), () => CanMoveToPreviousStep);

                return _cmdMovePrevious;
            }
        }

        public ICommand MoveNextCommand
        {
            get
            {
                if (_cmdMoveNext == null)
                    _cmdMoveNext = new RelayCommand(() => MoveToNextStep(), () => CanMoveToNextStep);

                return _cmdMoveNext;
            }
        }

        private bool CanMoveToPreviousStep
        {
            get { return CurrentLinkedListStep.Previous != null; }
        }

        protected virtual void MoveToPreviousStep()
        {
            if (CanMoveToPreviousStep)
            {
                CurrentLinkedListStep = CurrentLinkedListStep.Previous;
            }
        }

        private bool CanMoveToNextStep
        {
            get
            {
                var step = CurrentLinkedListStep;
                return (step != null) && (step.Value.ViewModel.IsValidStep) && (step.Next != null);
            }
        }

        protected virtual void MoveToNextStep()
        {
            if (CanMoveToNextStep)
            {
                if (CurrentLinkedListStep.Value.ViewModel.RunOnNextAsyncOperations())
                    return;

                MoveToNextStepSyncOperations();
            }
        }

        private void MoveToStep(LinkedListNode<WizardStep<TExecutionController>> step)
        {
            CurrentLinkedListStep = step;
        }

        public void MoveToNextStepSyncOperations()
        {
            _stepManager.ReworkListBasedOn(CurrentLinkedListStep.Value.ViewModel.OnNext());
            MoveToStep(CurrentLinkedListStep.Next);
        }

        private void PerformActionsOnCurrentLinkedListStep(LinkedListNode<WizardStep<TExecutionController>> step)
        {
            if (CurrentLinkedListStep != null)
                CurrentLinkedListStep.Value.ViewModel.IsCurrentStep = false;

            _stepManager.CurrentLinkedListStep = step;

            if (step != null)
            {
                step.Value.ViewModel.IsCurrentStep = true;
                step.Value.ViewModel.BeforeShow();
            }
        }

        public bool IsOnLastStep
        {
            get { return CurrentLinkedListStep.Next == null; }
        }

        private bool CanFinishWizard
        {
            get
            {
                if (IsOnLastStep && CurrentLinkedListStep.Value.ViewModel.IsValidStep)
                    return true;
                else
                    return false;
            }
        }

        public ICommand FinishWizardCommand
        {
            get
            {
                if (_cmdFinishWizard == null)
                {
                    _cmdFinishWizard = new RelayCommand(() => FinishWizard(), () => CanFinishWizard);
                }
                return _cmdFinishWizard;
            }
        }

        private bool _isFinishCommandAvailable;
        public bool IsFinishCommandAvailable
        {
            get { return _isFinishCommandAvailable; }
            set
            {
                if (_isFinishCommandAvailable != value)
                {
                    _isFinishCommandAvailable = value;
                    OnPropertyChanged(() => IsFinishCommandAvailable);
                }
            }
        }

        protected virtual void FinishWizard()
        {
            if (CanFinishWizard)
            {
                ClearStepsStatus();
                MoveToStep(_stepManager.FirstStep);
            }
        }

        protected virtual void ClearStepsStatus()
        {
            foreach (var step in _stepManager.Steps)
                step.ViewModel.Clear();
        }
    }
}