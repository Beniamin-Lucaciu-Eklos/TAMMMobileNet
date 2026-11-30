using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using TSM;
using RETIAMM.Common.Extensions;
using RETIAMM.Contracts.Devices;

namespace RETIAMM.Comm.Dlms.Attributes.DlmsBase.Firmware
{
    public abstract class FirmwareVersionAttribute : DLMSOctetStringAttribute
    {
        public FirmwareVersionAttribute(byte[] obis, int classID, int id, IDevice device, MicroOperationParam microOpeParam, params ModelParam[] modelParams)
            : base(obis, classID, id, device, microOpeParam, modelParams)
        {
        }

        protected override void OnAcquireValue(object value)
        {
            byte[] bytes = (byte[])value;
            this.Value = string.Format("{0:00}{1:00}", bytes[0], bytes[1]);
        }
    }
}
