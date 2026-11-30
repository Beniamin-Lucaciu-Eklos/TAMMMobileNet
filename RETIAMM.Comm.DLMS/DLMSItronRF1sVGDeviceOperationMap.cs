using RETIAMM.Comm.Dlms.Attributes.LLSCP.ItronCommon.Communication;
using RETIAMM.Comm.Dlms.Attributes.LLSCP.ItronCommon.General;
using RETIAMM.Comm.Dlms.Attributes.LLSCP.ItronCommon.Valve;
using RETIAMM.Comm.Dlms.Attributes.LLSCP.ItronGallus.Firmware;
using RETIAMM.Comm.Dlms.Attributes.LLSCP.ItronGallus.General;
using RETIAMM.Comm.Dlms.Attributes.LLSCP.ItronGallus.Valve;
using RETIAMM.Comm.Dlms.Attributes.LLSCP.ItronRF1sVG.Batteries;
using RETIAMM.Comm.Dlms.Attributes.LLSCP.ItronRF1sVG.Firmware;
using RETIAMM.Comm.Dlms.Attributes.LLSCP.ItronRF1sVG.General;
using RETIAMM.Comm.Dlms.Attributes.LLSCP.ItronRF1sVG.Valve;
using RETIAMM.Comm.Dlms.Attributes.LLSCP.Readings.DailyLoadProfile;
using RETIAMM.Comm.Dlms.Attributes.LLSCP.Readings.Events;
using RETIAMM.Comm.Dlms.Attributes.UniTS.Batteries;
using RETIAMM.Comm.Dlms.Attributes.UniTS.Clock;
using RETIAMM.Comm.Dlms.Attributes.UniTS.General;
using RETIAMM.Comm.Dlms.Attributes.UniTS.Readings.DailyLoadProfile;
using RETIAMM.Comm.Dlms.Attributes.UniTS.Readings.Events;
using RETIAMM.Comm.Dlms.Attributes.UniTS.Valve;
using RETIAMM.Comm.Dlms.Methods.LLSCP.Itron.Batteries;
using RETIAMM.Comm.Dlms.Methods.LLSCP.ItronCommon.General;
using RETIAMM.Comm.Dlms.Methods.LLSCP.ItronGallus.General;
using RETIAMM.Comm.Dlms.Methods.UniTS.General;
using RETIAMM.Comm.Dlms.Methods.UniTS.Valve;
using RETIAMM.Contracts.Devices;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace RETIAMM.Comm.Dlms
{
    public sealed class DLMSItronRF1sVGDeviceOperationMap : DeviceOperationMap
    {
        private static readonly Lazy<DLMSItronRF1sVGDeviceOperationMap> _map = new Lazy<DLMSItronRF1sVGDeviceOperationMap>(() => new DLMSItronRF1sVGDeviceOperationMap());

        public static DLMSItronRF1sVGDeviceOperationMap Instance { get { return _map.Value; } }

        private DLMSItronRF1sVGDeviceOperationMap()
        {
            AddModelOpeParams(DeviceOperationType.APN_G, ApnForItronLLSCPAttribute.CreateInfo());
            AddModelOpeParams(DeviceOperationType.APN_S, ApnForItronLLSCPAttribute.CreateInfo());

            AddModelOpeParams(DeviceOperationType.BTR_G, Battery0RemainingUseTimeForItronRF1sVGAttribute.CreateInfo(),
                                                            Battery1RemainingUseTimeForItronRF1sVGAttribute.CreateInfo());
            AddModelOpeParams(DeviceOperationType.BC0_A, Battery0InitializeForItronMethod.CreateInfo());
            AddModelOpeParams(DeviceOperationType.BC1_A, Battery1InitializeForItronMethod.CreateInfo());

            AddModelOpeParams(DeviceOperationType.CAL_G, AutoConnectCallingWindow1ForItronLLSCPAttribute.CreateInfo(),
                                               AutoConnectCallingWindow2ForItronLLSCPAttribute.CreateInfo(),
                                               AutoConnectCallingWindow3ForItronLLSCPAttribute.CreateInfo(),
                                               AutoConnectCallingWindow4ForItronLLSCPAttribute.CreateInfo(),
                                               AutoConnectCallingWindow5ForItronLLSCPAttribute.CreateInfo());
            AddModelOpeParams(DeviceOperationType.CAL_S, AutoConnectCallingWindow1ForItronLLSCPAttribute.CreateInfo(),
                                                           AutoConnectCallingWindow2ForItronLLSCPAttribute.CreateInfo(),
                                                           AutoConnectCallingWindow3ForItronLLSCPAttribute.CreateInfo(),
                                                           AutoConnectCallingWindow4ForItronLLSCPAttribute.CreateInfo(),
                                                           AutoConnectCallingWindow5ForItronLLSCPAttribute.CreateInfo());

            AddModelOpeParams(DeviceOperationType.CLO_G, ClockTimeForUniTSAttribute.CreateInfo());
            AddModelOpeParams(DeviceOperationType.CLO_S, ClockTimeForUniTSAttribute.CreateInfo());

            AddModelOpeParams(DeviceOperationType.DCO_G, CurrentDiagnosticsForItronRF1sVGAttribute.CreateInfo(),
                                                         ModemDiagnosticsForItronRF1sVGAttribute.CreateInfo());

            AddModelOpeParams(DeviceOperationType.COM_G, ModemDiagnosticsForItronRF1sVGAttribute.CreateInfo());

            AddModelOpeParams(DeviceOperationType.TZO_G, ClockTimeZoneForUniTSAttribute.CreateInfo());
            AddModelOpeParams(DeviceOperationType.TZO_S, ClockTimeZoneForUniTSAttribute.CreateInfo());

            AddModelOpeParams(DeviceOperationType.DST_G, ClockDaylightSavingsEnabledForUniTSAttribute.CreateInfo());

            AddModelOpeParams(DeviceOperationType.DST_S, ClockDaylightSavingsEnabledForUniTSAttribute.CreateInfo());

            AddModelOpeParams(DeviceOperationType.DSS_S, ClockDaylightSavingsBeginForUniTSAttribute.CreateInfo(),
                                                                ClockDaylightSavingsEndForUniTSAttribute.CreateInfo());

            AddModelOpeParams(DeviceOperationType.FWV_G, MetrologicalFirmwareVersionForItronRF1sVGAttribute.CreateInfo(),
                                                            NonMetrologicalFirmwareVersionForItronRF1sVGAttribute.CreateInfo());

            AddModelOpeParams(DeviceOperationType.GAS_G, StartOfConventionalGasDayForItronLLSCPAttribute.CreateInfo());
            AddModelOpeParams(DeviceOperationType.GAS_S, StartOfConventionalGasDayForItronLLSCPAttribute.CreateInfo());

            AddModelOpeParams(DeviceOperationType.SRN_G, LdnForUniTSAttribute.CreateInfo());

            AddModelOpeParams(DeviceOperationType.PDR_G, PDRForItronLLSCPAttribute.CreateInfo());
            AddModelOpeParams(DeviceOperationType.PDR_S, PDRForItronLLSCPAttribute.CreateInfo());

            AddModelOpeParams(DeviceOperationType.PIN_G, PinForItronLLSCPAttribute.CreateInfo());
            AddModelOpeParams(DeviceOperationType.PIN_S, PinForItronLLSCPAttribute.CreateInfo());

            AddModelOpeParams(DeviceOperationType.PPP_G, ApnUsernameForItronGallusAttribute.CreateInfo(), 
                                                            ApnPasswordForItronGallusAttribute.CreateInfo());
            AddModelOpeParams(DeviceOperationType.PPP_S, ApnUsernameForItronGallusAttribute.CreateInfo(), 
                                                            ApnPasswordForItronGallusAttribute.CreateInfo());

            // AddModelOpeParams(DeviceOperationType.LBM_G, MetrologicalLogBookEntriesInUseForUniTSAttribute.CreateInfo(),
            //                                                     MetrologicalLogBookProfileEntriesForUniTSAttribute.CreateInfo());
            // AddModelOpeParams(DeviceOperationType.LMC_G, MetrologicalEventCounterForUniTSAttribute.CreateInfo());
            // AddModelOpeParams(DeviceOperationType.LBE_G, EventLogBookEntriesInUseForUniTSAttribute.CreateInfo(),
            //                                                     EventLogBookProfileEntriesForUniTSAttribute.CreateInfo());
            // AddModelOpeParams(DeviceOperationType.LEC_G, EventCounterForUniTSAttribute.CreateInfo());
            // AddModelOpeParams(DeviceOperationType.DLM_R, MetrologicalLogBookCaptureObjectsForItronGallusAttribute.CreateInfo());
            // AddModelOpeParams(DeviceOperationType.DLE_R, EventLogBookCaptureObjectsForItronGallusAttribute.CreateInfo());

            // AddModelOpeParams(DeviceOperationType.DLP_G, DailyLoadProfileEntriesInUseForUniTSAttribute.CreateInfo());
            // AddModelOpeParams(DeviceOperationType.DLP_R, DailyLoadProfileCaptureObjectsForItronGallusAttribute.CreateInfo());

            AddModelOpeParams(DeviceOperationType.RSD_A, ResetCurrentDiagnosticsForItronLLSCPMethod.CreateInfo(),
                                                             ResetModemDiagnosticsForItronLLSCPMethod.CreateInfo());
            //AddModelOpeParams(DeviceOperationType.RLM_A, ResetMetrologicalLogForUniTSMethod.CreateInfo());
            //AddModelOpeParams(DeviceOperationType.RLE_A, ResetEventLogForUniTSMethod.CreateInfo());

            AddModelOpeParams(DeviceOperationType.SAC_G, SacIPForItronLLSCPAttribute.CreateInfo(), SacPortForItronLLSCPAttribute.CreateInfo());
            AddModelOpeParams(DeviceOperationType.SAC_S, SacIPForItronLLSCPAttribute.CreateInfo(), SacPortForItronLLSCPAttribute.CreateInfo());

            AddModelOpeParams(DeviceOperationType.STA_G, DeviceStatusForItronGallusAttribute.CreateInfo());
            AddModelOpeParams(DeviceOperationType.CST_A, DeviceStatusForItronGallusMethod.CreateInfo());
            AddModelOpeParams(DeviceOperationType.SCN_A, DeviceStatusForItronGallusMethod.CreateInfo());
            AddModelOpeParams(DeviceOperationType.SMN_A, DeviceStatusForItronGallusMethod.CreateInfo());
            AddModelOpeParams(DeviceOperationType.SNM_A, DeviceStatusForItronGallusMethod.CreateInfo());

            AddModelOpeParams(DeviceOperationType.TVB_G, VBForItronLLSCPAttribute.CreateInfo());

            AddModelOpeParams(DeviceOperationType.PGV_G, ValveConfigurationAdditionalSettingsForItronAttribute.CreateInfo());
            AddModelOpeParams(DeviceOperationType.PGV_S, ValveConfigurationAdditionalSettingsForItronAttribute.CreateInfo());

            AddModelOpeParams(DeviceOperationType.SVL_G, ValveOutputStateForItronRF1sVGAttribute.CreateInfo());
            AddModelOpeParams(DeviceOperationType.CVL_G, ValveControlStateForUniTSAttribute.CreateInfo());

            AddModelOpeParams(DeviceOperationType.SVL_A, ValveDisconnectForUniTSMethod.CreateInfo());
            AddModelOpeParams(DeviceOperationType.CVL_A, ValveReconnectForUniTSMethod.CreateInfo());

            AddModelOpeParams(DeviceOperationType.LTP_G, LeakageTestParametersForItronRF1sVGAttribute.CreateInfo());
            AddModelOpeParams(DeviceOperationType.LTP_S, LeakageTestParametersForItronRF1sVGAttribute.CreateInfo());
        }
    }
}
