using DBEnum;
using RETIAMM.BL.Devices;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using RETIAMM.Common.Extensions;
using RETIAMM.BL.Security;
using RETIAMM.Contracts.Devices;
using RETIAMM.Contracts.Security;
using RETIAMM.Contracts.WorkOrder;
using RETIAMM.Contracts.Comm;
using RETIAMM.Common.Devices;
using RETIAMM.BL.Devices.Sequences;

namespace RETIAMM.BL.WorkOrder.Activities
{
    public class BLDeviceActivityEx : DeviceActivityBase
    {
        private BLWorkOrder _parent;
        private OrganizerRows _activityDB;
        private Dictionary<SequenceModelParam, IDeviceSequence> _sequences;
        private Dictionary<SequenceModelParam, List<BLDeviceOperation>> _lastPerformedOperations;

        internal BLDeviceActivityEx(BLWorkOrder parent, OrganizerRows activityDB)
            : base(parent, new DeviceValues(parent.Device.Model))
        {
            _parent = parent;
            _activityDB = activityDB;
            _sequences = new Dictionary<SequenceModelParam, IDeviceSequence>();
            _lastPerformedOperations = new Dictionary<SequenceModelParam, List<BLDeviceOperation>>();
        }

        public override long Idt
        {
            get { return DB.IDT; }
            protected set { DB.IDT = value; }
        }

        public override DeviceActivityCauses CAU
        {
            get { return DB.CAU; }
            protected set { DB.CAU = value; }
        }

        public override string Description { get { return DB.CAUDescription; } }

        public override DateTime? StartDate
        {
            get { return DB.SDATE; }
            set { DB.SDATE = value; }
        }

        public override IOrganizerRows DB
        {
            get { return _activityDB; }
        }

        private List<BLDeviceOperation> EnsureLastPerformedOperations(SequenceModelParam sequenceID)
        {
            if (!_lastPerformedOperations.ContainsKey(sequenceID))
                _lastPerformedOperations.Add(sequenceID, new List<BLDeviceOperation>());
            return _lastPerformedOperations[sequenceID];
        }

        public override IEnumerable<IDeviceOperation> LastPerformedOperations(SequenceModelParam sequenceID)
        {
            return EnsureLastPerformedOperations(sequenceID);
        }

        public override bool Executed { get { return DB.EDATE != null; } }

        public override void SaveWorkOrder()
        {
            DB.IDN = _parent.Organizer.IDN;
            DB.KID = _parent.Organizer.IDT;
            OrganizerRowsDB.Save(_activityDB);
        }

        public override IDeviceSequence CreateTemporarySequence()
        {
            return new BLDeviceSequence(this, SequenceModelParam.SEQUENCE_DEFAULT);
        }

        public override IDeviceSequence CreateSequenceIfNeededAndMakeCurrent(SequenceModelParam sequenceID)
        {
            IDeviceSequence sequence = CreateSequenceIfNeeded(sequenceID);
            MakeCurrent(sequenceID);
            return sequence;
        }

        public override IDeviceSequence CreateSequenceIfNeeded(SequenceModelParam sequenceID)
        {
            if (!_sequences.ContainsKey(sequenceID))
                _sequences.Add(sequenceID, new BLDeviceSequence(this, sequenceID));
            return _sequences[sequenceID];
        }

        public override void MakeCurrent(SequenceModelParam sequenceID)
        {
            CurrentSequence = _sequences[sequenceID];
        }

        public override IDeviceSequence CurrentSequence { get; protected set; }

        public override IEnumerable<IDeviceSequence> Sequences { get { return _sequences.Values; } }

        private void SaveSequences()
        {
            foreach (var sequence in Sequences)
            {
                foreach (BLDeviceOperation ope in sequence)
                {
                    ope.AttachParent(sequence);
                    DeviceOperationDB.Insert(ope);
                }
            }
        }

        public override void ReconciliateSequenceResult(SequenceModelParam sequenceID)
        {
            List<BLDeviceOperation> lastPerformedOperations = EnsureLastPerformedOperations(sequenceID);
            lastPerformedOperations.Clear();

            IDeviceSequence performedSequence = _sequences[sequenceID];

            foreach (BLDeviceOperation ope in performedSequence)
            {
                ope.AttachParent(performedSequence);
                lastPerformedOperations.Add(ope);
            }

            DB.EDATE = DateTime.Now;

            bool allSequencesSucceeded = true;

            foreach (var sequence in _sequences.Values)
            {
                if (!sequence.AreAllCriticalOperationsSuccessfulOrUnapplicable)
                {
                    allSequencesSucceeded = false;
                    break;
                }
            }

            DB.EsitoID = allSequencesSucceeded ? ActivityOutcome.Positive : ActivityOutcome.Negative;
        }

        public override void SaveAll()
        {
            SaveWorkOrder();
            SaveSequences();
        }
    }
}