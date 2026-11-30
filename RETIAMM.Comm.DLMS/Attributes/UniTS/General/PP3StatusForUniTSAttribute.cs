using RETIAMM.Comm.Dlms.Types.General;
using RETIAMM.Contracts.Devices;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace RETIAMM.Comm.Dlms.Attributes.UniTS.General
{
    public class PP3StatusForUniTSAttribute : DLMSAttribute<DLMSPP3Status>
    {
        protected static readonly MicroOperationParam SupportedMicroOpeParam = MicroOperationParam.GSM_STATUS;
        protected static readonly ModelParam[] SupportedModelParams = new ModelParam[] { ModelParam.GSM_STATUS };

        public PP3StatusForUniTSAttribute(IDevice device)
            : this(device, SupportedMicroOpeParam, SupportedModelParams)
        {
        }

        public PP3StatusForUniTSAttribute(IDevice device, MicroOperationParam supportedMicroOpeParam, ModelParam[] supportedModelParams)
            : base(new byte[] { 0, 0, 25, 6, 0, 255 }, 47, 3, device, supportedMicroOpeParam, supportedModelParams)
        {
        }

        public static DeviceFieldInfo CreateInfo()
        {
            return new DeviceFieldInfo(typeof(PP3StatusForUniTSAttribute), SupportedMicroOpeParam, SupportedModelParams);
        }

        protected override void OnAcquireValue(object value)
        {
            this.Value = (DLMSPP3Status)value;
        }

        public override DLMSPP3Status Value { get; protected set; }

        public DLMSPP3CustomStatus CustomValue
        {
            get
            {
                byte customValue = (byte)(((byte)this.Value) >> 4);
                return (DLMSPP3CustomStatus)customValue;
            }
        }
    }
}
