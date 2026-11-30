using RETIAMM.Comm.Dlms.Attributes.LLSCP.Janz.Communication;
using RETIAMM.Comm.Dlms.Attributes.LLSCP.Janz.Firmware;
using RETIAMM.Comm.Dlms.Attributes.LLSCP.Janz.General;
using RETIAMM.Comm.Dlms.Attributes.UniTS.Clock;
using RETIAMM.Comm.Dlms.Attributes.UniTS.General;
using RETIAMM.Comm.Dlms.Attributes.UniTS.Valve;
using RETIAMM.Comm.Dlms.Attributes.UniTS.Firmware;
using RETIAMM.Comm.Dlms.Methods.UniTS.Firmware;
using RETIAMM.Contracts.Devices;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using RETIAMM.Comm.Dlms.Methods.UniTS.Valve;
using RETIAMM.Comm.Dlms.Attributes.LLSCP.Janz.Events;
using RETIAMM.Comm.Dlms.Attributes.LLSCP.Janz.Billing;
using RETIAMM.Comm.Dlms.Attributes.LLSCP.Janz.Clock;
using RETIAMM.Comm.Dlms.Methods.LLSCP.Janz;

namespace RETIAMM.Comm.Dlms
{
    public sealed class DLMSJanzDeviceOperationMap : DeviceOperationMap
    {
        private static readonly Lazy<DLMSJanzDeviceOperationMap> _map = new Lazy<DLMSJanzDeviceOperationMap>(() => new DLMSJanzDeviceOperationMap());

        public static DLMSJanzDeviceOperationMap Instance { get { return _map.Value; } }

        private DLMSJanzDeviceOperationMap()
        {
            AddModelOpeParams(DeviceOperationType.SRN_G, LdnForUniTSAttribute.CreateInfo());

            AddModelOpeParams(DeviceOperationType.GDI_G, DeviceID9ForJanzAttribute.CreateInfo());

            AddModelOpeParams(DeviceOperationType.CLO_G, ClockTimeForJanzSAttribute.CreateInfo());
            AddModelOpeParams(DeviceOperationType.CLO_S, ClockTimeForJanzSAttribute.CreateInfo());

            AddModelOpeParams(DeviceOperationType.TZO_G, ClockTimeZoneForUniTSAttribute.CreateInfo());
            AddModelOpeParams(DeviceOperationType.TZO_S, ClockTimeZoneForUniTSAttribute.CreateInfo());

            AddModelOpeParams(DeviceOperationType.DST_G, ClockDaylightSavingsEnabledForUniTSAttribute.CreateInfo());
            AddModelOpeParams(DeviceOperationType.DST_S, ClockDaylightSavingsEnabledForUniTSAttribute.CreateInfo());

            AddModelOpeParams(DeviceOperationType.DSS_S, ClockDaylightSavingsBeginForUniTSAttribute.CreateInfo(), ClockDaylightSavingsEndForUniTSAttribute.CreateInfo());

            AddModelOpeParams(DeviceOperationType.SPS_G, ValveOutputStateForUniTSAttribute.CreateInfo(), ValveControlStateForUniTSAttribute.CreateInfo());

            AddModelOpeParams(DeviceOperationType.CSP_A, ValveDisconnectForUniTSMethod.CreateInfo());
            AddModelOpeParams(DeviceOperationType.OSP_A, ValveReconnectForJanzMethod.CreateInfo());
            AddModelOpeParams(DeviceOperationType.SPC_S, ValveDisconnectControlSingleActionScheduleExecutedScriptForUniTSAttribute.CreateInfo(), ValveDisconnectControlSingleActionScheduleExecutionTimeForUniTSAttribute.CreateInfo());

            AddModelOpeParams(DeviceOperationType.MPI_G, MeteringPointIDForJanzAttribute.CreateInfo());
            AddModelOpeParams(DeviceOperationType.MPI_S, MeteringPointIDForJanzAttribute.CreateInfo());

            AddModelOpeParams(DeviceOperationType.FWV_G, ActiveApplicationFirmwareVersionForJanzAttribute.CreateInfo(), ActiveCoreFirmwareVersionForJanzAttribute.CreateInfo());

            AddModelOpeParams(DeviceOperationType.TEN_G, ActiveEnergyImportTotForJanzAttribute.CreateInfo(),
                ActiveEnergyExportTotForJanzAttribute.CreateInfo(),
                ReactiveEnergyQITotForJanzAttribute.CreateInfo(),
                ReactiveEnergyQIITotForJanzAttribute.CreateInfo(),
                ReactiveEnergyQIIITotForJanzAttribute.CreateInfo(),
                ReactiveEnergyQIVTotForJanzAttribute.CreateInfo(),
                MaxDemandActivePowerImportTotForJanzAttribute.CreateInfo(),
                MaxDemandActivePowerImportTimestampForJanzAttribute.CreateInfo(),
                MaxDemandActivePowerExportTotForJanzAttribute.CreateInfo(),
                MaxDemandActivePowerExportTimestampForJanzAttribute.CreateInfo());

            AddModelOpeParams(DeviceOperationType.SMO_G, ModemRadioStatusForJanzAttribute.CreateInfo());
            AddModelOpeParams(DeviceOperationType.SMO_S, ModemRadioStatusForJanzAttribute.CreateInfo());

            AddModelOpeParams(DeviceOperationType.FAT_G, ImageTransferEnabledForUniTSAttribute.CreateInfo());
            AddModelOpeParams(DeviceOperationType.FAT_S, ImageTransferEnabledForUniTSAttribute.CreateInfo());
            AddModelOpeParams(DeviceOperationType.FIT_A, ImageTransferInitiateForUniTSMethod.CreateInfo());
            AddModelOpeParams(DeviceOperationType.FBT_T, ImageTransferBlockForUniTSMethod.CreateInfo());
            AddModelOpeParams(DeviceOperationType.FAI_A, ImageActivationForUniTSMethod.CreateInfo());
            AddModelOpeParams(DeviceOperationType.FVI_A, ImageVerifyForUniTSMethod.CreateInfo());
            AddModelOpeParams(DeviceOperationType.FST_G, ImageTransferStatusForUniTSAttribute.CreateInfo());

            AddModelOpeParams(DeviceOperationType.PPP_G, PPPAuthenticationForUniTSAttribute.CreateInfo());
            AddModelOpeParams(DeviceOperationType.PPP_S, PPPAuthenticationForUniTSAttribute.CreateInfo());
            AddModelOpeParams(DeviceOperationType.APN_G, ApnForUniTSAttribute.CreateInfo());
            AddModelOpeParams(DeviceOperationType.APN_S, ApnForUniTSAttribute.CreateInfo());
            AddModelOpeParams(DeviceOperationType.PIN_G, PinForUniTSAttribute.CreateInfo());
            AddModelOpeParams(DeviceOperationType.PIN_S, PinForUniTSAttribute.CreateInfo());
            AddModelOpeParams(DeviceOperationType.SAC_G, GPRSParametersForJanzAttribute.CreateInfo());
            AddModelOpeParams(DeviceOperationType.SAC_S, GPRSParametersForJanzAttribute.CreateInfo());
            AddModelOpeParams(DeviceOperationType.CAL_G, PushFrequency1ForJanzAttribute.CreateInfo(), PushFrequency2ForJanzAttribute.CreateInfo());
            AddModelOpeParams(DeviceOperationType.CAL_S, PushFrequency1ForJanzAttribute.CreateInfo(), PushFrequency2ForJanzAttribute.CreateInfo());
            AddModelOpeParams(DeviceOperationType.INR_G, TcpUdpPortForJanzAttribute.CreateInfo(), IPReferenceForJanzAttribute.CreateInfo());
            AddModelOpeParams(DeviceOperationType.INR_S, TcpUdpPortForJanzAttribute.CreateInfo());

            AddModelOpeParams(DeviceOperationType.VGI_G, InstantaneousActivePowerExportForJanzAttribute.CreateInfo(),
                InstantaneousActivePowerImportForJanzAttribute.CreateInfo());

            AddModelOpeParams(DeviceOperationType.LPS_G, LoadProfilePeriod1CapturePeriodForJanzAttribute.CreateInfo());
            AddModelOpeParams(DeviceOperationType.LPS_S, LoadProfilePeriod1CapturePeriodForJanzAttribute.CreateInfo());


            AddModelOpeParams(DeviceOperationType.DSE_R, StandardEventLogCaptureObjectsForJanzAttribute.CreateInfo());
            AddModelOpeParams(DeviceOperationType.DPC_R, PowerContractEventLogCaptureObjectsForJanzAttribute.CreateInfo());
            AddModelOpeParams(DeviceOperationType.DFE_R, FirmwareEventLogCaptureObjectsForJanzAttribute.CreateInfo());
            AddModelOpeParams(DeviceOperationType.DSY_R, SynchronizationEventLogCaptureObjectsForJanzAttribute.CreateInfo());
            AddModelOpeParams(DeviceOperationType.DCO_R, ConfigurationEventLogCaptureObjectsForJanzAttribute.CreateInfo());
            AddModelOpeParams(DeviceOperationType.DDC_R, DisconnectControlEventLogCaptureObjectsForJanzAttribute.CreateInfo());
            AddModelOpeParams(DeviceOperationType.DPQ_R, PowerQualityEventLogCaptureObjectsForJanzAttribute.CreateInfo());
            AddModelOpeParams(DeviceOperationType.DFQ_R, FinishedPowerQualityEventLogCaptureObjectsForJanzAttribute.CreateInfo());
            AddModelOpeParams(DeviceOperationType.DFD_R, FraudDetectionEventLogCaptureObjectsForJanzAttribute.CreateInfo());
            AddModelOpeParams(DeviceOperationType.DDM_R, DemandManagementEventLogCaptureObjectsForJanzAttribute.CreateInfo());
            AddModelOpeParams(DeviceOperationType.DCM_R, CommonEventLogCaptureObjectsForJanzAttribute.CreateInfo());

            AddModelOpeParams(DeviceOperationType.DML_R, DataOfBillingPeriod1CaptureObjectsForJanzAttribute.CreateInfo());
            AddModelOpeParams(DeviceOperationType.DLP_R, DataOfBillingPeriod2CaptureObjectsForJanzAttribute.CreateInfo());
            AddModelOpeParams(DeviceOperationType.DTL_R, LoadProfilePeriod1CaptureObjectsForJanzAttribute.CreateInfo());
        }
    }
}
