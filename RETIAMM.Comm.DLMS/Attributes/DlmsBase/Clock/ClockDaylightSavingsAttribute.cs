using RETIAMM.Contracts.Devices;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace RETIAMM.Comm.Dlms.Attributes.DlmsBase.Clock
{
    public abstract class ClockDaylightSavingsAttribute : DLMSAttribute<byte[]>
    {
        public ClockDaylightSavingsAttribute(byte[] obis, int classID, int id, IDevice device, MicroOperationParam microOpeParam, params ModelParam[] modelParams)
            : base(obis, classID, id, device, microOpeParam, modelParams)
        {
        }

        public override TSM.DLMS.TypedValue TypedValue { get { return TSM.DLMS.TypedValue.CreateOctectString(Value); } }

        protected override void OnAcquireValue(object value)
        {
            this.Value = (byte[])value;
        }

        public override bool IsValid { get { return ValueException == null && Value != null && Value.Length == 12; } }

        public override byte[] Value { get; protected set; }
    }
}
