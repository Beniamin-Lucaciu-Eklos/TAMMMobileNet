using RETIAMM.Comm.Dlms.Attributes.UniTS.Clock;
using RETIAMM.Comm.Dlms.Attributes.UniTS.Firmware;
using RETIAMM.Comm.Dlms.Attributes.UniTS.General;
using RETIAMM.Comm.Dlms.Attributes.UniTS.Readings.DailyLoadProfile;
using RETIAMM.Comm.Dlms.Attributes.UniTS.Readings.Enrolling;
using RETIAMM.Comm.Dlms.Methods.UniTS.General;
using RETIAMM.Contracts.Devices;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using RETIAMM.Comm.Dlms.Attributes.UniTS.Readings.Events;
using RETIAMM.Comm.Dlms.Methods.UniTS.Readings.Enrolling;
using RETIAMM.Comm.Dlms.Attributes.UniTS.Communication;
using RETIAMM.Comm.Dlms.Attributes.UniTSGatewayTiesse.Communication;
using RETIAMM.Comm.Dlms.Attributes.UniTSSamgas.Communication;
using RETIAMM.Comm.Dlms.Attributes.UniTS.Batteries;

namespace RETIAMM.Comm.Dlms
{
    public sealed class DLMSUniTSGatewayDeviceOperationMap : DeviceOperationMap
    {
        private static readonly Lazy<DLMSUniTSGatewayDeviceOperationMap> _map = new Lazy<DLMSUniTSGatewayDeviceOperationMap>(() => new DLMSUniTSGatewayDeviceOperationMap());

        public static DLMSUniTSGatewayDeviceOperationMap Instance { get { return _map.Value; } }

        private DLMSUniTSGatewayDeviceOperationMap()
        {
            AddModelOpeParams(DeviceOperationType.IMS_G, IMSetupForUniTSAttribute.CreateInfo());

            AddModelOpeParams(DeviceOperationType.APN_G, ApnForUniTSAttribute.CreateInfo());
            AddModelOpeParams(DeviceOperationType.APN_S, ApnForUniTSAttribute.CreateInfo());

            AddModelOpeParams(DeviceOperationType.CHP_G,
                PhysicalChannelInformationPlanForUniTSAttribute.CreateInfo(),
                PhysicalChannelInformationPlan2ForUniTSGatewayTiesseAttribute.CreateInfo(),
                PhysicalChannelInformationPlan3ForUniTSGatewayTiesseAttribute.CreateInfo(),
                PhysicalChannelInformationPlan4ForUniTSGatewayTiesseAttribute.CreateInfo(),
                PhysicalChannelInformationPlan5ForUniTSGatewayTiesseAttribute.CreateInfo(),
                PhysicalChannelInformationPlan6ForUniTSGatewayTiesseAttribute.CreateInfo());
            AddModelOpeParams(DeviceOperationType.CHP_S,
                PhysicalChannelInformationPlanForUniTSAttribute.CreateInfo(),
                PhysicalChannelInformationPlan2ForUniTSGatewayTiesseAttribute.CreateInfo(),
                PhysicalChannelInformationPlan3ForUniTSGatewayTiesseAttribute.CreateInfo(),
                PhysicalChannelInformationPlan4ForUniTSGatewayTiesseAttribute.CreateInfo(),
                PhysicalChannelInformationPlan5ForUniTSGatewayTiesseAttribute.CreateInfo(),
                PhysicalChannelInformationPlan6ForUniTSGatewayTiesseAttribute.CreateInfo());

            AddModelOpeParams(DeviceOperationType.BTR_G, Battery0RemainingUseTimeForUniTSAttribute.CreateInfo());
            //, DLMSUniTSBattery0InitialCapacityDeviceField.CreateInfo());
            //AddModelOpeParams(DeviceOperationType.BTA_G, DLMSUniTSGatewayBatteryChangeAuthorizationDeviceField.CreateInfo(), DLMSUniTSGatewayDigicomBatteryChangeAuthorizationDeviceField.CreateInfo());
            //addmodelopeparams(deviceoperationtype.bta_s, dlmsunitsgatewaybatterychangeauthorizationdevicefield.createinfo(), dlmsunitsgatewaydigicombatterychangeauthorizationdevicefield.createinfo());
            //addmodelopeparams(deviceoperationtype.bic_g, dlmsunitsbattery0initialcapacitydevicefield.createinfo());
            //addmodelopeparams(deviceoperationtype.bi0_s, dlmsunitsbattery0initialcapacitydevicefield.createinfo());
            //addmodelopeparams(deviceoperationtype.bcr_a, dlmsunitsgatewaybatterychangeauthorizationresetdevicefieldmethod.createinfo());

            AddModelOpeParams(DeviceOperationType.CAL_G, AutoConnectCallingWindowForUniTSAttribute.CreateInfo(), AutoConnectCallingWindowForUniTSDigicomFWAttribute.CreateInfo());
            AddModelOpeParams(DeviceOperationType.CAL_S, AutoConnectCallingWindowForUniTSAttribute.CreateInfo(), AutoConnectCallingWindowForUniTSDigicomFWAttribute.CreateInfo());

            AddModelOpeParams(DeviceOperationType.CLO_G, ClockTimeForUniTSAttribute.CreateInfo());
            AddModelOpeParams(DeviceOperationType.CLO_S, UnixTimeForUniTSAttribute.CreateInfo());

            AddModelOpeParams(DeviceOperationType.DCO_G, CurrentDiagnosticsForUniTSGatewaysAttribute.CreateInfo(), CurrentDiagnosticsForUniTSDigicomGatewayAttribute.CreateInfo());

            AddModelOpeParams(DeviceOperationType.TZO_G, ClockTimeZoneForUniTSAttribute.CreateInfo());
            AddModelOpeParams(DeviceOperationType.TZO_S, ClockTimeZoneForUniTSAttribute.CreateInfo());

            AddModelOpeParams(DeviceOperationType.DST_G, ClockDaylightSavingsEnabledForUniTSAttribute.CreateInfo());
            AddModelOpeParams(DeviceOperationType.DST_S, ClockDaylightSavingsEnabledForUniTSAttribute.CreateInfo());

            AddModelOpeParams(DeviceOperationType.DSS_S, ClockDaylightSavingsBeginForUniTSAttribute.CreateInfo(), ClockDaylightSavingsEndForUniTSAttribute.CreateInfo());

            AddModelOpeParams(DeviceOperationType.FRC_G, IMFrameCounterForUniTSAttribute.CreateInfo(), MGOfflineFrameCounterForUniTSAttribute.CreateInfo());

            AddModelOpeParams(DeviceOperationType.FWV_G, ActivePackageForUniTSDigicomGatewaysAttribute.CreateInfo(), ActivePackageForUniTSTiesseGatewayAttribute.CreateInfo(), ActivePackageForUniTSMenowattGatewayAttribute.CreateInfo());

            AddModelOpeParams(DeviceOperationType.GSM_G, PP3CellInfoForUniTSAttribute.CreateInfo());
            AddModelOpeParams(DeviceOperationType.COM_G, PP3StatusForUniTSAttribute.CreateInfo());

            AddModelOpeParams(DeviceOperationType.TXP_G, PhyTransmittingERPowerForUniTSAttribute.CreateInfo(),
                PhyTransmittingERPower2ForUniTSGatewayTiesseAttribute.CreateInfo(),
                PhyTransmittingERPower3ForUniTSGatewayTiesseAttribute.CreateInfo(),
                PhyTransmittingERPower4ForUniTSGatewayTiesseAttribute.CreateInfo(),
                PhyTransmittingERPower5ForUniTSGatewayTiesseAttribute.CreateInfo(),
                PhyTransmittingERPower6ForUniTSGatewayTiesseAttribute.CreateInfo());

            AddModelOpeParams(DeviceOperationType.SRN_G, LdnForUniTSAttribute.CreateInfo());

            AddModelOpeParams(DeviceOperationType.PIN_G, PinForUniTSAttribute.CreateInfo());
            AddModelOpeParams(DeviceOperationType.PIN_S, PinForUniTSAttribute.CreateInfo());

            AddModelOpeParams(DeviceOperationType.PPP_G, PPPAuthenticationForUniTSAttribute.CreateInfo(), PPPAuthenticationForUniTSSamgasWithDigicomFwAttribute.CreateInfo());
            AddModelOpeParams(DeviceOperationType.PPP_S, PPPAuthenticationForUniTSAttribute.CreateInfo(), PPPAuthenticationForUniTSSamgasWithDigicomFwAttribute.CreateInfo());

            AddModelOpeParams(DeviceOperationType.LBE_G, EventLogBookEntriesInUseForUniTSGatewayAttribute.CreateInfo(), EventLogBookProfileEntriesForUniTSGatewayAttribute.CreateInfo());
            AddModelOpeParams(DeviceOperationType.LEC_G, EventCounterForUniTSGatewayAttribute.CreateInfo());
            AddModelOpeParams(DeviceOperationType.DLE_R, EventLogBookCaptureObjectsForUniTSGatewayAttribute.CreateInfo());

            AddModelOpeParams(DeviceOperationType.RSD_A, ResetCurrentDiagnosticsForUniTSMethod.CreateInfo());
            AddModelOpeParams(DeviceOperationType.RLE_A, ResetEventLogForUniTSMethod.CreateInfo());

            AddModelOpeParams(DeviceOperationType.SAC_G, AutoConnectDestinationListForUniTSAttribute.CreateInfo());
            AddModelOpeParams(DeviceOperationType.SAC_S, AutoConnectDestinationListForUniTSAttribute.CreateInfo(),
                                                               AutoConnectRepetitionDelayForUniTSAttribute.CreateInfo(),
                                                               AutoConnectRepetitionsForUniTSAttribute.CreateInfo());

            AddModelOpeParams(DeviceOperationType.CAS_G, AutoConnectModeForUniTSAttribute.CreateInfo(),
                                                             AutoConnectModeModeDependentForDLMSUniTSSamgasDeviceField.CreateInfo(),
                                                             AutoConnectModeCallingWindowDependentForUniTSSamgasWithDigicomFwAttribute.CreateInfo());
            AddModelOpeParams(DeviceOperationType.CAS_S, AutoConnectModeForUniTSAttribute.CreateInfo(),
                                                            AutoConnectModeCallingWindowDependentForUniTSSamgasWithDigicomFwAttribute.CreateInfo());

            AddModelOpeParams(DeviceOperationType.STA_G, DeviceStatusForUniTSAttribute.CreateInfo());
            AddModelOpeParams(DeviceOperationType.CST_A, DeviceStatusForUniTSMethod.CreateInfo());
            AddModelOpeParams(DeviceOperationType.SCN_A, DeviceStatusForUniTSMethod.CreateInfo());
            AddModelOpeParams(DeviceOperationType.SMN_A, DeviceStatusForUniTSMethod.CreateInfo());
            AddModelOpeParams(DeviceOperationType.SNM_A, DeviceStatusForUniTSMethod.CreateInfo());

            AddModelOpeParams(DeviceOperationType.TCO_A, AutoConnectForUniTSMethod.CreateInfo());

            AddModelOpeParams(DeviceOperationType.NED_R, NotEnrolledDetectedListCaptureObjectsForUniTSAttribute.CreateInfo());
            AddModelOpeParams(DeviceOperationType.NED_G, NotEnrolledDetectedListEntriesInUseForUniTSAttribute.CreateInfo(), NotEnrolledDetectedListProfileEntriesForUniTSAttribute.CreateInfo());
            AddModelOpeParams(DeviceOperationType.RNE_A, NotEnrolledDetectedListResetMethod.CreateInfo());

            AddModelOpeParams(DeviceOperationType.EDL_R, EnrolledDetectedListCaptureObjectsForUniTSAttribute.CreateInfo());
            AddModelOpeParams(DeviceOperationType.EDL_G, EnrolledDetectedListEntriesInUseForUniTSAttribute.CreateInfo(), EnrolledDetectedListProfileEntriesForUniTSAttribute.CreateInfo());
            AddModelOpeParams(DeviceOperationType.RED_A, EnrolledDetectedListResetMethod.CreateInfo());

            AddModelOpeParams(DeviceOperationType.WHL_R, WhiteListCaptureObjectsForUniTSAttribute.CreateInfo());
            AddModelOpeParams(DeviceOperationType.WHL_G, WhiteListEntriesInUseForUniTSAttribute.CreateInfo(), WhiteListProfileEntriesForUniTSAttribute.CreateInfo());
            AddModelOpeParams(DeviceOperationType.RWH_A, WhiteListResetMethod.CreateInfo());

            AddModelOpeParams(DeviceOperationType.BLL_R, BlackListCaptureObjectsForUniTSAttribute.CreateInfo());
            AddModelOpeParams(DeviceOperationType.BLL_G, BlackListEntriesInUseForUniTSAttribute.CreateInfo(), BlackListProfileEntriesForUniTSAttribute.CreateInfo());
            AddModelOpeParams(DeviceOperationType.RBL_A, BlackListResetMethod.CreateInfo());

            AddModelOpeParams(DeviceOperationType.DLP_G, DailyLoadProfileEntriesInUseForUniTSAttribute.CreateInfo(), DailyLoadProfileProfileEntriesForUniTSAttribute.CreateInfo());
            AddModelOpeParams(DeviceOperationType.DLP_R, DailyLoadProfileCaptureObjectsForUniTSAttribute.CreateInfo());
        }
    }
}
