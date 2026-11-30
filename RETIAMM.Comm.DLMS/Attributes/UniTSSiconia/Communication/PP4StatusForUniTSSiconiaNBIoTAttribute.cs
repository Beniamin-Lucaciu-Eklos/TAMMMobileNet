using System;
using RETIAMM.Contracts.Devices;
using RETIAMM.Comm.Dlms.Types.General;
using System.Collections;

namespace RETIAMM.Comm.Dlms.Attributes.UniTSSiconia.Communication
{
    public class PP4StatusForUniTSSiconiaNBIoTAttribute : DLMSAttribute<DLMSPP4Status>
    {
        protected static readonly MicroOperationParam SupportedMicroOpeParam = MicroOperationParam.Unassigned;
        protected static readonly ModelParam[] SupportedModelParams = new ModelParam[] { ModelParam.PP4_NETWORK_STATUS };

        public PP4StatusForUniTSSiconiaNBIoTAttribute(IDevice device)
            : this(device, SupportedMicroOpeParam, SupportedModelParams)
        {
        }

        public PP4StatusForUniTSSiconiaNBIoTAttribute(IDevice device, MicroOperationParam supportedMicroOpeParam, ModelParam[] supportedModelParams)
            : base(new byte[] { 0, 1, 96, 5, 4, 255 }, 1, 2, device, supportedMicroOpeParam, supportedModelParams)
        {
        }

        public static DeviceFieldInfo CreateInfo()
        {
            return new DeviceFieldInfo(typeof(PP4StatusForUniTSSiconiaNBIoTAttribute), SupportedMicroOpeParam, SupportedModelParams);
        }

        protected override void OnAcquireValue(object value)
        {
            BitArray ba = new BitArray(new int[] { Convert.ToUInt16(value) });

            DLMSPP4Status pp4Status = new DLMSPP4Status();

            pp4Status.SetPP4StatusValues(Convert.ToUInt16(value));

            this.Value = pp4Status;
        }

        public bool IsSACConnectionTestSuccesful()
        {
            return Value.SACConnection;
        }

        public override DLMSPP4Status Value { get; protected set; }
    }
}
