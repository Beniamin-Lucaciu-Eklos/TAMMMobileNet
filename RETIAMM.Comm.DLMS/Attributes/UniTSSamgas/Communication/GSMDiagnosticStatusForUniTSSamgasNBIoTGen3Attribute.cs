using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using RETIAMM.Comm.Dlms.Attributes.UniTS.General;
using RETIAMM.Contracts.Devices;
using RETIAMM.Comm.Dlms.Types.General;

namespace RETIAMM.Comm.Dlms.Attributes.UniTSSamgas.Communication
{
    public class GSMDiagnosticStatusForUniTSSamgasNBIoTGen3Attribute : DLMSAttribute<DLMSSamgasGSMDiasticCustomStatus>
    {
        protected static readonly MicroOperationParam SupportedMicroOpeParam = MicroOperationParam.GSM_STATUS;
        protected static readonly ModelParam[] SupportedModelParams = new ModelParam[] { ModelParam.GSM_STATUS_SAMGAS_NBIOT_GEN3 };

        public GSMDiagnosticStatusForUniTSSamgasNBIoTGen3Attribute(IDevice device)
            : this(device, SupportedMicroOpeParam, SupportedModelParams)
        {
        }

        public GSMDiagnosticStatusForUniTSSamgasNBIoTGen3Attribute(IDevice device, MicroOperationParam supportedMicroOpeParam, ModelParam[] supportedModelParams)
            : base(new byte[] { 0, 0, 25, 6, 0, 255 }, 47, 3, device, supportedMicroOpeParam, supportedModelParams)
        {
        }

        public static DeviceFieldInfo CreateInfo()
        {
            return new DeviceFieldInfo(typeof(GSMDiagnosticStatusForUniTSSamgasNBIoTGen3Attribute), SupportedMicroOpeParam, SupportedModelParams);
        }

        protected override void OnAcquireValue(object value)
        {
            Value = (DLMSSamgasGSMDiasticCustomStatus)value;
        }

        protected override void OnAcknowledgeReading(IDeviceValues valuesForReading)
        {
            valuesForReading.GsmStatusComTestDetailResult.SetValue(Convert.ToUInt32(Value));
        }

        public DLMSPP3CustomStatus CustomValue
        {
            get
            {
                switch (Value)
                {
                    case DLMSSamgasGSMDiasticCustomStatus.TransmissionSessionCompletedAndPSMActive:
                        return DLMSPP3CustomStatus.CallSuccessful;

                    case DLMSSamgasGSMDiasticCustomStatus.ErrorOfAccessCommunicationModule:
                        return DLMSPP3CustomStatus.ErrorOfAccessCommunicationModule;

                    case DLMSSamgasGSMDiasticCustomStatus.ErrorCommunicationModuleConfiguration:
                        return DLMSPP3CustomStatus.ErrorCommunicationModuleConfiguration;

                    case DLMSSamgasGSMDiasticCustomStatus.WrongSIMPIN:
                        return DLMSPP3CustomStatus.WrongSIMPIN;

                    case DLMSSamgasGSMDiasticCustomStatus.NBIoTNetworkAttached:
                    case DLMSSamgasGSMDiasticCustomStatus.CommunicationAttemptDenied:
                    case DLMSSamgasGSMDiasticCustomStatus.TransmissionSessionCompletedAndPSMInactive:
                    case DLMSSamgasGSMDiasticCustomStatus.TransmissionSessionCompletedAndPDPContextLoss:
                        return DLMSPP3CustomStatus.CallUnsuccessful;

                    default:
                        return DLMSPP3CustomStatus.CallInProgress;
                }
            }
        }

        public override DLMSSamgasGSMDiasticCustomStatus Value { get; protected set; }
    }
}
