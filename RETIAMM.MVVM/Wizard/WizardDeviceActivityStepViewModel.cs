using RETIAMM.Contracts.WorkOrder;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using RETIAMM.Contracts.Apm;
using RETIAMM.Contracts.Devices;

namespace RETIAMM.MVVM.Wizard
{
    public abstract class WizardDeviceActivityStepViewModel : WizardStepViewModelBase<IDeviceActivityPerformer>, IDeviceActivityPerformer
    {
        public WizardDeviceActivityStepViewModel(WizardViewModel<IDeviceActivityPerformer> parent, string propertyName, IDeviceActivityPerformer performer, string displayName)
            : base(parent, propertyName, performer, displayName)
        {
        }

        public IDeviceActivity Activity
        {
            get { return Performer.Activity; }
        }

        public IWorkOrder WorkOrder { get { return Performer.WorkOrder; } }

        public virtual bool Cancel()
        {
            throw new NotImplementedException();
        }

        public virtual bool InterestedToPartialResults()
        {
            return false;
        }

        public virtual void OnBeforeExecute(IDeviceActivityPerformEventArgs e)
        {
        }

        public virtual void OnExecutionResult(IDeviceActivityPerformEventArgs e)
        {
        }

        public virtual void OnAfterExecute()
        {
        }

        public virtual void OnProgressRequestConfirmation(TaskProgressRequestConfirmationEventArgs eProgressRequest)
        {
        }

        public virtual IDeviceSequence PrepareActivitySequenceForWriting()
        {
            IDeviceSequence sequence = Activity.CreateSequenceIfNeededAndMakeCurrent(SequenceModelParam.SEQUENCE_DEFAULT);
            Activity.ClearSequence(sequence.ID, true);
            return sequence;
        }

        public virtual void OnSetupActivityForWriting()
        {
        }

        public ProceedResult Proceed(IDeviceActivityPerformer performer)
        {
            return Performer.Proceed(performer);
        }

        public virtual void ReconciliateSequenceResult(SequenceModelParam sequenceID)
        {
            Activity.ReconciliateSequenceResult(sequenceID);
        }

        public virtual void ReconciliateOrganizer()
        {
        }
    }
}