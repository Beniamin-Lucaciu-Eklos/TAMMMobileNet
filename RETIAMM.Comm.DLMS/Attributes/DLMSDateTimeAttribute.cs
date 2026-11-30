using RETIAMM.Contracts.Devices;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace RETIAMM.Comm.Dlms.Attributes
{
    public class DLMSDateTimeAttribute : DLMSAttribute<TSM.DLMS.DateTime>
    {
        public DLMSDateTimeAttribute(byte[] obis, int classID, int id, IDevice device)
            : base(obis, classID, id, device)
        {
        }

        public DLMSDateTimeAttribute(byte[] obis, int classID, int id, IDevice device, MicroOperationParam microOpeParam, params ModelParam[] modelParams)
            : base(obis, classID, id, device, microOpeParam, modelParams)
        {
        }

        public override TSM.DLMS.TypedValue TypedValue
        {
            get
            {
                return TSM.DLMS.TypedValue.CreateDateTime(this.Value.Year, this.Value.Month, this.Value.DayOfMonth, this.Value.DayOfWeek,
                                                         this.Value.Hour, this.Value.Minute, this.Value.Second, this.Value.Hundredths,
                                                         this.Value.Deviation, this.Value.Status);
            }
        }

        protected override void OnAcquireValue(object value)
        {
            byte[] content = (byte[])value;
            this.Value = new TSM.DLMS.DateTime(content);
        }

        public override TSM.DLMS.DateTime Value { get; protected set; }
    }
}