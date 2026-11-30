using RETIAMM.Comm.Dlms.Types.General;
using RETIAMM.Contracts.Devices;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace RETIAMM.Comm.Dlms.Attributes.UniTSMeterItalia.General
{
    public class PP3StatusForUniTSMeterItaliaAttribute : DLMSAttribute<byte>
    {
        protected static readonly MicroOperationParam SupportedMicroOpeParam = MicroOperationParam.GSM_STATUS;
        protected static readonly ModelParam[] SupportedModelParams = new ModelParam[] { ModelParam.GSM_STATUS_METERITALIA };

        public PP3StatusForUniTSMeterItaliaAttribute(IDevice device)
            : base(new byte[] { 0, 0, 96, 55, 0, 255 }, 1, 2, device, SupportedMicroOpeParam, SupportedModelParams)
        {
        }

        public static DeviceFieldInfo CreateInfo()
        {
            return new DeviceFieldInfo(typeof(PP3StatusForUniTSMeterItaliaAttribute), SupportedMicroOpeParam, SupportedModelParams);
        }

        protected override void OnAcquireValue(object value)
        {
            this.Value = (byte) value;
        }

        public override byte Value { get; protected set; }

        public DLMSPP3CustomStatus CustomValue
        {
            get
            {
                return (Value & (byte)(1 << 7)) != 0 ? DLMSPP3CustomStatus.CallSuccessful : DLMSPP3CustomStatus.CallUnsuccessful;
            }
        }
    }
}
