using RETIAMM.Comm.Dlms.Types.General;
using RETIAMM.Contracts;
using RETIAMM.Contracts.Apm;
using RETIAMM.Contracts.Devices;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using TSM;

namespace RETIAMM.Comm.Dlms.Attributes.DlmsBase.General
{
    public abstract class LdnBaseAttribute : DLMSStringAttribute
    {
        public LdnBaseAttribute(byte[] obis, int classID, int id, IDevice device, MicroOperationParam microOpeParam, params ModelParam[] modelParams)
            : base(obis, classID, id, device, microOpeParam, modelParams)
        {
            SystemTitle = new DLMSSystemTitle();
        }

        protected override void OnAcquireValue(object value)
        {
            base.OnAcquireValue(value);
            SystemTitle.SetValue(Value);
        }

        public override void SetValue(string value)
        {
            SetValue(value, null);
        }

        public override void SetValue(string value, ValueExceptionBase valueException)
        {
            base.SetValue(value, valueException);
            SystemTitle.SetValue(Value);
        }

        protected override void OnAcknowledgeReading(IDeviceValues valuesForReading)
        {
            valuesForReading.SerialNumber.SetValue(Value, ValueException);
        }

        public DLMSSystemTitle SystemTitle { get; private set; }
    }
}
