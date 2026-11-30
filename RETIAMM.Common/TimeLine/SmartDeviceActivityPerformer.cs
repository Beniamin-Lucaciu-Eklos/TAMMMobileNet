using RETIAMM.Common.IValue;
using RETIAMM.Contracts.Apm;
using RETIAMM.Contracts.Devices;
using RETIAMM.Contracts.IValue;
using RETIAMM.Contracts.WorkOrder;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace RETIAMM.Common.WorkOrder
{
    public class SmartDeviceActivityPerformer : IDeviceActivityPerformer
    {
        public SmartDeviceActivityPerformer(IWorkOrder workOrder, IDeviceActivity activity)
        {
            WorkOrder = workOrder;
            Activity = activity;
        }

        public IWorkOrder WorkOrder { get; private set; }

        public IDeviceActivity Activity { get; private set; }

        public virtual bool Cancel()
        {
            return true;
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

        public IDeviceSequence PrepareActivitySequenceForWriting()
        {
            IDeviceSequence sequence = Activity.CreateSequenceIfNeededAndMakeCurrent(SequenceModelParam.SEQUENCE_DEFAULT);
            Activity.ClearSequence(sequence.ID, true);
            return sequence;
        }

        public virtual void OnSetupActivityForWriting()
        {
        }

        public virtual ProceedResult Proceed(IDeviceActivityPerformer performer)
        {
            throw new NotImplementedException();
        }

        public virtual void ReconciliateOrganizer()
        {
        }

        public virtual void ReconciliateSequenceResult(SequenceModelParam sequenceID)
        {
            Activity.ReconciliateSequenceResult(sequenceID);
        }

        public virtual IValueInfoValidationStatus Validate()
        {
            return new SuccessfullValidationStatus();
        }

        public virtual void RaiseScrollToFirstElementInError()
        {
        }
    }
}
