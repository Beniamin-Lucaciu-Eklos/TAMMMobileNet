using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using RETIAMM.Comm.Dlms.Attributes.UniTS.General;
using RETIAMM.Contracts.Devices;
using RETIAMM.Comm.Dlms.Types.General;

namespace RETIAMM.Comm.Dlms.Attributes.UniTSSamgas.Communication
{
    public class PP3StatusForUniTSSamgasRseNBIoTGen2Attribute : DLMSAttribute<DLMSPP3SamgasNBIoTCustomStatus>
    {
        protected static readonly MicroOperationParam SupportedMicroOpeParam = MicroOperationParam.GSM_STATUS;
        protected static readonly ModelParam[] SupportedModelParams = new ModelParam[] { ModelParam.GSM_STATUS_SAMGAS_NBIOT_GEN2 };

        public PP3StatusForUniTSSamgasRseNBIoTGen2Attribute(IDevice device)
            : this(device, SupportedMicroOpeParam, SupportedModelParams)
        {
        }

        public PP3StatusForUniTSSamgasRseNBIoTGen2Attribute(IDevice device, MicroOperationParam supportedMicroOpeParam, ModelParam[] supportedModelParams)
            : base(new byte[] { 0, 0, 25, 6, 0, 255 }, 47, 3, device, supportedMicroOpeParam, supportedModelParams)
        {
        }

        public static DeviceFieldInfo CreateInfo()
        {
            return new DeviceFieldInfo(typeof(PP3StatusForUniTSSamgasRseNBIoTGen2Attribute), SupportedMicroOpeParam, SupportedModelParams);
        }

        protected override void OnAcquireValue(object value)
        {
            Value = (DLMSPP3SamgasNBIoTCustomStatus) value;
        }

        public DLMSPP3CustomStatus CustomValue
        {
            get
            {
                switch (Value)
                {
                    case DLMSPP3SamgasNBIoTCustomStatus.TransmissionSessionCompletedAndPSMActive:
                        return DLMSPP3CustomStatus.CallSuccessful;

                    case DLMSPP3SamgasNBIoTCustomStatus.TransmissionSessionCompletedAndPSMInactive:
                        return DLMSPP3CustomStatus.NoNetworkConnection;

                    default:
                        return DLMSPP3CustomStatus.CallInProgress;
                }
            }
        }

        public override DLMSPP3SamgasNBIoTCustomStatus Value { get; protected set; }
    }
}
