using RETIAMM.Comm.Ctr.Attributes;
using RETIAMM.Comm.Ctr.Attributes.Fiorentini;
using RETIAMM.Comm.Ctr.Methods;
using RETIAMM.Comm.Ctr.Methods.Fiorentini;
using RETIAMM.Comm.Ctr.Methods.MeterItalia;
using RETIAMM.Comm.Ctr.Methods.Tecnosystem;
using RETIAMM.Contracts.Devices;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace RETIAMM.Comm.Ctr
{
    public sealed class CtrDeviceOperationMap : DeviceOperationMap
    {
        private static readonly Lazy<CtrDeviceOperationMap> _map = new Lazy<CtrDeviceOperationMap>(() => new CtrDeviceOperationMap());

        public static CtrDeviceOperationMap Instance { get { return _map.Value; } }

        private CtrDeviceOperationMap()
        {
#if DEBUG_KYKLOS
            AddModelOpeParams(DeviceOperationType.DBG_G, GsmDbAttribute.CreateInfo(), AnContAttribute.CreateInfo(), AnCorrAttribute.CreateInfo());
            AddModelOpeParams(DeviceOperationType.DBG_S, AnContAttribute.CreateInfo());
            ////UTILIZZARE QUESTE OPERAZIONI PER TEST (GET,SET,EXEC)
            //AddModelOpeParams(DeviceOperationType.DBG_G,
            //   PDRAttribute.CreateInfo(),
            //    MeterInfoAttribute.CreateInfo(),
            //    ClassAttribute.CreateInfo(),
            //    BatteriesRemainingUseTimeAttribute.CreateInfo(),
            //    BatteryChangeInfoAttribute.CreateInfo(),
            //    MetrologicalFirmwareVersionAttribute.CreateInfo(),
            //    Tel1Attribute.CreateInfo(),
            //    Tel2Attribute.CreateInfo(),
            //    AutoConnectDestination1ListAttribute.CreateInfo(),
            //    AutoConnectDestination2ListAttribute.CreateInfo(),
            //    MetrologicalLogBookEntriesInUseAttribute.CreateInfo(),
            //    EmSizeAttribute.CreateInfo(),
            //    MetrologicalLogBookAttribute.CreateInfo(),
            //    ClockAndTimeZoneMethodAttribute.CreateInfo(),
            //    ClockDaylightSavingsEnabledAttribute.CreateInfo(),
            //    CurrentIndexOfConvertedVolumeAttribute.CreateInfo(),
            //    CurrentIndexOfConvertedVolumeUnderAlarmAttribute.CreateInfo(),
            //    CurrentIndexOfNonConvertedVolumeAttribute.CreateInfo(),
            //    CurrentIndexOfNonConvertedVolumeUnderAlarmAttribute.CreateInfo(),
            //    RFModuleSecondaryDeviceAddressAttribute.CreateInfo(),
            //    CurrentDiagnosticsAttribute.CreateInfo(),
            //    SNAttribute.CreateInfo(),
            //    StartOfConventionalGasDayAttribute.CreateInfo(),
            //    PinAttribute.CreateInfo(),
            //    APNAndPPPAttribute.CreateInfo(),
            //    WakeUpStrategyAttribute.CreateInfo(),
            //    AutoConnectCallingWindowAttribute.CreateInfo(),
            //    DeviceStatusAttribute.CreateInfo(),
            //    CommunicationStatusAttribute.CreateInfo(),
            //    TraceHourTempAttribute.CreateInfo(),
            //    TraceHourNonConvertedFlowAttribute.CreateInfo(),
            //    TraceHourConvertedFlowAttribute.CreateInfo(),
            //    TraceHourPressureAttribute.CreateInfo(),
            //    QmAttribute.CreateInfo(),
            //    Qm1hAttribute.CreateInfo(),
            //    QbAttribute.CreateInfo(),
            //    QbhAttribute.CreateInfo(),
            //    PAttribute.CreateInfo(),
            //    PhAttribute.CreateInfo(),
            //    TAttribute.CreateInfo(),
            //    ThAttribute.CreateInfo()
            //    );
            //AddModelOpeParams(DeviceOperationType.DBG_S,
            //    PDRAttribute.CreateInfo(),
            //    ClockDaylightSavingsEnabledAttribute.CreateInfo(),
            //    StartOfConventionalGasDayAttribute.CreateInfo(),
            //    PinAttribute.CreateInfo(),
            //    APNAndPPPAttribute.CreateInfo(),
            //    AutoConnectCallingWindowAttribute.CreateInfo(),
            //    RFModuleSecondaryDeviceAddressAttribute.CreateInfo(),
            //    Tel1Attribute.CreateInfo(),
            //    Tel2Attribute.CreateInfo(),
            //    WakeUpStrategyAttribute.CreateInfo(),
            //    AutoConnectDestination1ListAttribute.CreateInfo(),
            //    AutoConnectDestination2ListAttribute.CreateInfo()
            //    );

            //AddModelOpeParams(DeviceOperationType.DBG_A,
            //ResetMetrologicalLogDeviceMethodAttribute.CreateInfo(),
            //   ClockAndTimeZoneMethodAttribute.CreateInfo(),
            //    DeviceStatusMethodAttribute.CreateInfo(),
            //    ForceCallToSacMethodAttribute.CreateInfo()
            //);
            //AddModelOpeParams(DeviceOperationType.DBG_R, PDRAttribute.CreateInfo());
#endif

            //Operazioni standard
            AddModelOpeParams(DeviceOperationType.PDR_G, PDRAttribute.CreateInfo());
            AddModelOpeParams(DeviceOperationType.PDR_S, PDRAttribute.CreateInfo());

            AddModelOpeParams(DeviceOperationType.GDI_G, MeterInfoAttribute.CreateInfo());

            AddModelOpeParams(DeviceOperationType.CLA_G, ClassAttribute.CreateInfo());

            AddModelOpeParams(DeviceOperationType.BTR_G, BatteriesRemainingUseTimeAttribute.CreateInfo());

            AddModelOpeParams(DeviceOperationType.FWV_G, MetrologicalFirmwareVersionAttribute.CreateInfo(), NonMetrologicalFirmwareVersionAttribute.CreateInfo());

            AddModelOpeParams(DeviceOperationType.TEL_G, Tel1Attribute.CreateInfo(), Tel2Attribute.CreateInfo());
            AddModelOpeParams(DeviceOperationType.TEL_S, Tel1Attribute.CreateInfo(), Tel2Attribute.CreateInfo());

            AddModelOpeParams(DeviceOperationType.RCR_G, AutoConnectDestination1ListAttribute.CreateInfo(), AutoConnectDestination2ListAttribute.CreateInfo());
            AddModelOpeParams(DeviceOperationType.RCR_S, AutoConnectDestination1ListAttribute.CreateInfo(), AutoConnectDestination2ListAttribute.CreateInfo());

            AddModelOpeParams(DeviceOperationType.LBM_G, MetrologicalLogBookEntriesInUseAttribute.CreateInfo(), EmSizeAttribute.CreateInfo());
            AddModelOpeParams(DeviceOperationType.DLM_G, MetrologicalLogBookAttribute.CreateInfo());
            AddModelOpeParams(DeviceOperationType.RLM_A, ResetMetrologicalLogDeviceMethod.CreateInfo());

            AddModelOpeParams(DeviceOperationType.CLO_G, ClockAndTimeZoneMethod.CreateInfo());
            AddModelOpeParams(DeviceOperationType.CLO_A, ClockAndTimeZoneMethod.CreateInfo());

            AddModelOpeParams(DeviceOperationType.DST_G, ClockDaylightSavingsEnabledAttribute.CreateInfo());
            AddModelOpeParams(DeviceOperationType.DST_S, ClockDaylightSavingsEnabledAttribute.CreateInfo());

            AddModelOpeParams(DeviceOperationType.TVB_G, CurrentIndexOfConvertedVolumeAttribute.CreateInfo());
            AddModelOpeParams(DeviceOperationType.TVB_S, CurrentIndexOfConvertedVolumeAttribute.CreateInfo());
            AddModelOpeParams(DeviceOperationType.TVA_G, CurrentIndexOfConvertedVolumeUnderAlarmAttribute.CreateInfo(), CurrentIndexOfNonConvertedVolumeUnderAlarmAttribute.CreateInfo());
            AddModelOpeParams(DeviceOperationType.TVM_G, CurrentIndexOfNonConvertedVolumeAttribute.CreateInfo());
            AddModelOpeParams(DeviceOperationType.TVM_S, CurrentIndexOfNonConvertedVolumeAttribute.CreateInfo());

            AddModelOpeParams(DeviceOperationType.DIS_G, DiscoAttribute.CreateInfo());
            AddModelOpeParams(DeviceOperationType.DIS_S, DiscoAttribute.CreateInfo());
            AddModelOpeParams(DeviceOperationType.DCO_G, CurrentDiagnosticsAttribute.CreateInfo());
            AddModelOpeParams(DeviceOperationType.SRN_G, SNFromCCODEAttribute.CreateInfo(), AnCorrAttribute.CreateInfo(), SNFiotecAttribute.CreateInfo());
            AddModelOpeParams(DeviceOperationType.SRC_G, AnContAttribute.CreateInfo());
            AddModelOpeParams(DeviceOperationType.SRC_S, AnContAttribute.CreateInfo());
            AddModelOpeParams(DeviceOperationType.GAS_G, StartOfConventionalGasDayAttribute.CreateInfo());
            AddModelOpeParams(DeviceOperationType.GAS_S, StartOfConventionalGasDayAttribute.CreateInfo());
            AddModelOpeParams(DeviceOperationType.STA_G, DeviceStatusAttribute.CreateInfo());

            AddModelOpeParams(DeviceOperationType.PIN_G, PinAttribute.CreateInfo(), PinNullIs0000Attribute.CreateInfo(), Pin2Attribute.CreateInfo());
            AddModelOpeParams(DeviceOperationType.PIN_S, PinAttribute.CreateInfo(), PinNullIs0000Attribute.CreateInfo(), Pin2Attribute.CreateInfo());

            AddModelOpeParams(DeviceOperationType.APN_G, APNAndPPPAttribute.CreateInfo(), APNAndPPP2Attribute.CreateInfo());
            AddModelOpeParams(DeviceOperationType.APN_S, APNAndPPPAttribute.CreateInfo(), APNAndPPP2Attribute.CreateInfo());

            AddModelOpeParams(DeviceOperationType.ICC_G, ICCIDFiotecAttribute.CreateInfo(), ICCID2FiotecAttribute.CreateInfo());
            AddModelOpeParams(DeviceOperationType.ICC_S, ICCIDFiotecAttribute.CreateInfo(), ICCID2FiotecAttribute.CreateInfo());

            AddModelOpeParams(DeviceOperationType.CAL_G, WakeUpStrategyAttribute.CreateInfo());
            AddModelOpeParams(DeviceOperationType.CAL_S, WakeUpStrategyAttribute.CreateInfo());

            AddModelOpeParams(DeviceOperationType.CST_A, DeviceStatusMethod.CreateInfo());
            AddModelOpeParams(DeviceOperationType.SCN_A, DeviceStatusMethod.CreateInfo());
            AddModelOpeParams(DeviceOperationType.SMN_A, DeviceStatusMethod.CreateInfo());
            AddModelOpeParams(DeviceOperationType.SNM_A, DeviceStatusMethod.CreateInfo());
            AddModelOpeParams(DeviceOperationType.TCO_A, ForceCallToSacMethod.CreateInfo());
            AddModelOpeParams(DeviceOperationType.COM_G, CommunicationStatusAttribute.CreateInfo());
            AddModelOpeParams(DeviceOperationType.SMO_G, ModemStatusAttribute.CreateInfo());
            AddModelOpeParams(DeviceOperationType.GSM_G, GsmDbAttribute.CreateInfo());

            AddModelOpeParams(DeviceOperationType.DTH_G, TraceHourTempAttribute.CreateInfo());
            AddModelOpeParams(DeviceOperationType.DQM_G, TraceHourNonConvertedFlowAttribute.CreateInfo());
            AddModelOpeParams(DeviceOperationType.DQB_G, TraceHourConvertedFlowAttribute.CreateInfo());
            AddModelOpeParams(DeviceOperationType.DPH_G, TraceHourPressureAttribute.CreateInfo());

            AddModelOpeParams(DeviceOperationType.QMI_G, QmAttribute.CreateInfo());
            AddModelOpeParams(DeviceOperationType.QMH_G, QmhAttribute.CreateInfo());

            AddModelOpeParams(DeviceOperationType.QBI_G, QbAttribute.CreateInfo());
            AddModelOpeParams(DeviceOperationType.QBH_G, QbhAttribute.CreateInfo());

            AddModelOpeParams(DeviceOperationType.PRI_G, PAttribute.CreateInfo());
            AddModelOpeParams(DeviceOperationType.PRH_G, PhAttribute.CreateInfo());

            AddModelOpeParams(DeviceOperationType.TEI_G, TAttribute.CreateInfo());
            AddModelOpeParams(DeviceOperationType.TEH_G, ThAttribute.CreateInfo());

            AddModelOpeParams(DeviceOperationType.FBT_T, FirmwareUpdateMethod.CreateInfo());

            AddModelOpeParams(DeviceOperationType.BTC_A, FiorentiniHMBatteryChangeMethod.CreateInfo(), MeterItaliaEcor4BatteryChangeMethod.CreateInfo(), FiorentiniExplorerMiniBatteryChangeMethod.CreateInfo(), TecnosystemPitagoraBatteryChangeMethod.CreateInfo());

            AddModelOpeParams(DeviceOperationType.HMS_A, SbloccaSigilloTaraturaSostituzioneModuliMethod.CreateInfo(), FSostSensDeviceMethodAttribute.CreateInfo(), BloccaSigilloTaraturaSostituzioneModuliMethod.CreateInfo());

            AddModelOpeParams(DeviceOperationType.RSD_A, ResetDiagnosticDeviceMethodAttribute.CreateInfo());

            AddModelOpeParams(DeviceOperationType.DAN_G, CO2Attribute.CreateInfo(), H2Attribute.CreateInfo(),
                                                         PCSAttribute.CreateInfo(), DGASAttribute.CreateInfo());

            AddModelOpeParams(DeviceOperationType.DAN_S, CO2Attribute.CreateInfo(), H2Attribute.CreateInfo(),
                                                         PCSAttribute.CreateInfo(), DGASAttribute.CreateInfo());

            AddModelOpeParams(DeviceOperationType.PIV_G, PulseWeightVMAttribute.CreateInfo());
            AddModelOpeParams(DeviceOperationType.PIV_S, PulseWeightVMAttribute.CreateInfo());

        }
    }
}
