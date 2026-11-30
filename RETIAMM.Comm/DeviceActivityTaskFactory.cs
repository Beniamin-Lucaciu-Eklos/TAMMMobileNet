using RETIAMM.Contracts.Devices;
using RETIAMM.Contracts.WorkOrder;
using System;
using System.Collections.Generic;
using RETIAMM.Comm.Dlms;
using RETIAMM.Contracts.Comm.Layers;
using RETIAMM.Contracts.Apm;
using RETIAMM.Comm.Ctr;
using RETIAMM.Comm.Tasks.Dlms.UniTS;
using RETIAMM.Comm.Tasks.Ctr;
using RETIAMM.Comm.Tasks.Dlms.UniTS.Meter.Samgas;
using RETIAMM.Comm.Tasks.Dlms.UniTS.Meter;
using RETIAMM.Comm.Tasks.Dlms.UniTS.Gateway;
using RETIAMM.Comm.Tasks.Dlms.UniTS.Meter.LandisGyr;
using RETIAMM.Comm.Tasks.IEC21.Metersit;
using RETIAMM.Comm.Tasks.IEC21;
using RETIAMM.Comm.IEC21;
using RETIAMM.Comm.Tasks.Dlms.Meter;
using RETIAMM.Comm.Tasks.Dlms.LLSCP.ItronGallus;
using RETIAMM.Comm.Tasks.Dlms.LLSCP.ItronRF1sVG;
using RETIAMM.Comm.Tasks.Enigma;
using RETIAMM.Comm.Tasks.Enigma.DroneKompact;
using RETIAMM.Comm.Enigma;
using RETIAMM.Comm.Tasks.Ctr.Fiorentini;
using RETIAMM.Comm.Tasks.IEC21.Cewe;
using RETIAMM.Comm.Tasks.Dlms;
using RETIAMM.Comm.Modbus;
using RETIAMM.Comm.Tasks.Modbus.FIO.MiniDL;
using RETIAMM.Comm.Tasks.Modbus.FIO;
using RETIAMM.Comm.Tasks.Modbus.FIO.MiniEVCD;
using RETIAMM.Comm.Tasks.Dlms.LLSCP.Janz;
using RETIAMM.Comm.Tasks.Dlms.UniTS.Meter.MeterItalia;
using RETIAMM.Comm.Tasks.Dlms.UniTS.Meter.Siconia;

namespace RETIAMM.Comm
{
    public static class DeviceActivityTaskFactory
    {
        public static ITask<Exception> CreateForPing(IDeviceAdapter adapter)
        {
            switch (adapter.Protocol)
            {
                case PROTValues.DLMS:
                    return new PingDeviceForDLMSUniTSActivityTask(DeviceAdapterFactory.Unbox<DLMSDeviceAdapter>(adapter));

                case PROTValues.MODBUS:
                    return new PingDeviceForMiniDLActivityTask(DeviceAdapterFactory.Unbox<ModbusDeviceAdapter>(adapter));

                case PROTValues.CTR:
                    return new PingDeviceForCtrActivityTask(DeviceAdapterFactory.Unbox<CtrDeviceAdapter>(adapter));

                case PROTValues.IEC21:
                    return new PingDeviceForIEC21ActivityTask(DeviceAdapterFactory.Unbox<IEC21DeviceAdapter>(adapter));

                case PROTValues.ENIGMA:
                    return new PingDeviceForEnigmaActivityTask(DeviceAdapterFactory.Unbox<EnigmaDeviceAdapter>(adapter));

                default:
                    throw new NotImplementedException("Protocol " + adapter.Protocol.ToString());
            }
        }

        public static ITask<Exception> CreateForIdentifying(IDeviceAdapter adapter)
        {
            switch (adapter.Protocol)
            {
                case PROTValues.DLMS:
                    return new IdentifyDeviceForDLMSUniTSActivityTask(DeviceAdapterFactory.Unbox<DLMSDeviceAdapter>(adapter));

                case PROTValues.MODBUS:
                    return new IdentifyDeviceForFIOActivityTask(DeviceAdapterFactory.Unbox<ModbusDeviceAdapter>(adapter));

                case PROTValues.CTR:
                    return new IdentifyDeviceForCtrActivityTask(DeviceAdapterFactory.Unbox<CtrDeviceAdapter>(adapter));

                case PROTValues.IEC21:
                    return new IdentifyDeviceForIEC21ActivityTask(DeviceAdapterFactory.Unbox<IEC21DeviceAdapter>(adapter));

                case PROTValues.ENIGMA:
                    return new IdentifyDeviceForEnigmaActivityTask(DeviceAdapterFactory.Unbox<EnigmaDeviceAdapter>(adapter));

                default:
                    throw new NotImplementedException("Protocol " + adapter.Protocol.ToString());
            }
        }

        public static ITask<Exception> CreateForReadingFirmwareOrDefault(IDeviceActivity activity, IDeviceAdapter adapter)
        {
            switch (adapter.Protocol)
            {
                case PROTValues.DLMS:
                    return new ReadFirmwareForDlmsTask(DeviceAdapterFactory.Unbox<DLMSDeviceAdapter>(adapter), activity);

                default:
                    return null;
            }
        }

        public static ITask<Exception> CreateForCommunicationTestOrDefault(IDeviceActivity activity, IDeviceAdapter adapter, bool isCritical)
        {
            ITask<Exception> taskActivity = null;

            switch (activity.Device.Model.Protocol)
            {
                case PROTValues.DLMS:
                    if (activity.Device.Model.Supports(SequenceModelParam.SEQUENCE_COMMUNICATION_TEST_SAMGAS_GSM_DIGICOM_GATEWAY_DLMS_UNITS))
                        taskActivity = new SacCommunicationTestForSamgasGSMDigicomGatewayDLMSUniTSActivityTask(DeviceAdapterFactory.Unbox<DLMSDeviceAdapter>(adapter), activity, isCritical);

                    else if (activity.Device.Model.Supports(SequenceModelParam.SEQUENCE_COMMUNICATION_TEST_SAMGAS_NBIOT_GEN2_DLMS_UNITS))
                        taskActivity = new SacCommunicationTestForSamgasNBIoTGen2DLMSUniTSActivityTask(DeviceAdapterFactory.Unbox<DLMSDeviceAdapter>(adapter), activity, isCritical);

                    else if (activity.Device.Model.Supports(SequenceModelParam.SEQUENCE_COMMUNICATION_TEST_SAMGAS_NBIOT_GEN3_DLMS_UNITS))
                        taskActivity = new SacCommunicationTestForSamgasNBIoTGen3DLMSUniTSActivityTask(DeviceAdapterFactory.Unbox<DLMSDeviceAdapter>(adapter), activity, isCritical);

                    else if (activity.Device.Model.Supports(SequenceModelParam.SEQUENCE_COMMUNICATION_TEST_SICONIA_NBIOT_DLMS_UNITS))
                        taskActivity = new SacCommunicationTestForSiconiaNBIoDLMSUniTSActivityTask(DeviceAdapterFactory.Unbox<DLMSDeviceAdapter>(adapter), activity, isCritical);

                    else if (activity.Device.Model.Supports(SequenceModelParam.SEQUENCE_COMMUNICATION_TEST_ITRON_GALLUS_CELL))
                        taskActivity = new SacCommunicationTestForItronGallusCellDLMSLLSCPActivityTask(DeviceAdapterFactory.Unbox<DLMSDeviceAdapter>(adapter), activity, isCritical);

                    else if (activity.Device.Model.Supports(SequenceModelParam.SEQUENCE_COMMUNICATION_TEST_START_DLMS_UNITS))
                        taskActivity = new SacCommunicationTestStartForDLMSUniTSActivityTask(DeviceAdapterFactory.Unbox<DLMSDeviceAdapter>(adapter), activity, isCritical);

                    else if (activity.Device.Model.Supports(SequenceModelParam.SEQUENCE_COMMUNICATION_TEST_METERITALIA_DLMS_UNITS))
                        taskActivity = new SacCommunicationTestForMeterItaliaDLMSUniTSActivityTask(DeviceAdapterFactory.Unbox<DLMSDeviceAdapter>(adapter), activity, isCritical);

                    break;

                case PROTValues.CTR:
                    if (activity.Device.Model.Supports(SequenceModelParam.SEQUENCE_COMMUNICATION_TEST_CTR))
                        taskActivity = new SacCommunicationTestForCtrActivityTask(DeviceAdapterFactory.Unbox<CtrDeviceAdapter>(adapter), activity, isCritical);
                    else if (activity.Device.Model.Supports(SequenceModelParam.SEQUENCE_COMMUNICATION_TEST_FIORENTINI_EXPLORER))
                        taskActivity = new SacCommunicationTestForFiorentiniExplorerActivityTask(DeviceAdapterFactory.Unbox<CtrDeviceAdapter>(adapter), activity, isCritical);
                    else if (activity.Device.Model.Supports(SequenceModelParam.SEQUENCE_COMMUNICATION_TEST_WITH_ONLY_MDM_CHECK_CTR))
                        taskActivity = new SacCommunicationTestWithOnlyMDMCheckForCtrActivityTask(DeviceAdapterFactory.Unbox<CtrDeviceAdapter>(adapter), activity, isCritical);
                    else if (activity.Device.Model.Supports(SequenceModelParam.SEQUENCE_COMMUNICATION_TEST_START_CTR))
                        taskActivity = new SacCommunicationTestStartForCtrActivityTask(DeviceAdapterFactory.Unbox<CtrDeviceAdapter>(adapter), activity, isCritical);

                    break;

                case PROTValues.MODBUS:
                    taskActivity = new SacCommunicationTestForMiniDLActivityTask(DeviceAdapterFactory.Unbox<ModbusDeviceAdapter>(adapter), activity, isCritical);
                    break;
            }

            return taskActivity;
        }

        public static ITask<Exception> CreateForAffiliationOrDefault(IDeviceActivity activity, IDeviceAdapter adapter, bool isCritical)
        {
            ITask<Exception> taskActivity = null;

            switch (activity.Device.Model.Protocol)
            {
                case PROTValues.DLMS:
                    DLMSDeviceAdapter adrDlms = DeviceAdapterFactory.Unbox<DLMSDeviceAdapter>(adapter);

                    if (activity.Device.Model.Supports(SequenceModelParam.SEQUENCE_AFFILIATION_SAMGAS_169_DLMS_UNITS))
                        taskActivity = new DeviceAffiliationForSamgas169DLMSUniTSActivityTask(adrDlms, activity, isCritical);

                    if (activity.Device.Model.Supports(SequenceModelParam.SEQUENCE_AFFILIATION_LANDISGYR_169_DLMS_UNITS))
                        taskActivity = new DeviceAffiliationForLandisGyr169DLMSUniTSActivityTask(adrDlms, activity, isCritical);

                    break;
            }

            return taskActivity;
        }

        public static ITask<Exception> Create(IDeviceActivity activity, IDeviceAdapter adapter)
        {
            ITask<Exception> taskActivity;

            switch (activity.Device.Model.Protocol)
            {
                case PROTValues.DLMS:
                    taskActivity = CreateTaskForDLMS(activity, DeviceAdapterFactory.Unbox<DLMSDeviceAdapter>(adapter));
                    break;

                case PROTValues.MODBUS:
                    taskActivity = CreateTaskForModbus(activity, DeviceAdapterFactory.Unbox<ModbusDeviceAdapter>(adapter));
                    break;

                case PROTValues.CTR:
                    taskActivity = CreateTaskForCtr(activity, DeviceAdapterFactory.Unbox<CtrDeviceAdapter>(adapter));
                    break;

                case PROTValues.IEC21:
                    taskActivity = CreateTaskForIEC21(activity, DeviceAdapterFactory.Unbox<IEC21DeviceAdapter>(adapter));
                    break;

                case PROTValues.ENIGMA:
                    taskActivity = CreateTaskForEnigma(activity, DeviceAdapterFactory.Unbox<EnigmaDeviceAdapter>(adapter));
                    break;

                default:
                    throw new NotImplementedException("Protocol " + activity.Device.Model.Protocol.ToString());
            }

            return taskActivity;
        }

        private static ITask<Exception> CreateTaskForCtr(IDeviceActivity activity, CtrDeviceAdapter adapter)
        {
            ITask<Exception> taskActivity = null;

            switch (activity.CAU)
            {
                case DeviceActivityCauses.ReadDiagnostics:
                    if (activity.Device.Model.Supports(SequenceModelParam.SEQUENCE_READ_DIAGNOSTICS_CTR))
                        taskActivity = new ReadDeviceContentForCtrActivityTask(adapter, activity);
                    else
                        throw new NotImplementedException();
                    break;

                case DeviceActivityCauses.AdvancedSettings:
                    if (activity.Device.Model.Supports(SequenceModelParam.SEQUENCE_ADVANCED_SETTINGS_CTR))
                        taskActivity = new AdvancedSettingsForCtrActivityTask(adapter, activity);
                    else
                        throw new NotImplementedException();
                    break;

                case DeviceActivityCauses.BatteryChange:
                    if (activity.Device.Model.Supports(SequenceModelParam.SEQUENCE_BATTERY_CHANGE_CTR))
                        taskActivity = new BatteryChangeForCtrActivityTask(adapter, activity);
                    else
                        throw new NotImplementedException();
                    break;

                case DeviceActivityCauses.CommunicationManagement:
                    if (activity.Device.Model.Supports(SequenceModelParam.SEQUENCE_COMM_MANAGEMENT_CTR))
                        taskActivity = new CommunicationManagementForCtrActivityTask(adapter, activity);
                    else
                        throw new NotImplementedException();
                    break;

                case DeviceActivityCauses.FirmwareUpdate:
                    if (activity.Device.Model.Supports(SequenceModelParam.SEQUENCE_UPDATE_FIRMWARE_CTR))
                        taskActivity = new FirmwareUpdateForCtrActivityTask(adapter, activity);
                    else
                        throw new NotImplementedException();
                    break;

                case DeviceActivityCauses.DataReadings:
                    if (activity.Device.Model.Supports(SequenceModelParam.SEQUENCE_HISTORICAL_DATA_DOWNLOAD_CTR))
                        taskActivity = new HistoricalDataDownloadForCtrActivityTask(adapter, activity);
                    else
                        throw new NotImplementedException();
                    break;

                case DeviceActivityCauses.Installation:
                    if (activity.Device.Model.Supports(SequenceModelParam.SEQUENCE_INSTALLATION_CTR))
                        taskActivity = new InstallationForCtrActivityTask(adapter, activity);
                    else
                        throw new NotImplementedException();
                    break;

                case DeviceActivityCauses.CommunicationTest:
                    taskActivity = CreateForCommunicationTestOrDefault(activity, adapter, false);
                    if (taskActivity == null)
                        throw new NotImplementedException("DeviceActivityCauses.CommunicationTest not implemented");
                    break;

                case DeviceActivityCauses.ResetCurrentDiagnostics:
                    if (activity.Device.Model.Supports(SequenceModelParam.SEQUENCE_DIAGNOSTICS_RESET_CTR))
                        taskActivity = new ResetDiagnosticsForCtrActivityTask(adapter, activity);
                    else
                        throw new NotImplementedException();
                    break;

                case DeviceActivityCauses.VolumesAlignment:
                    if (activity.Device.Model.Supports(SequenceModelParam.SEQUENCE_VOLUMES_ALIGNMENT_CTR))
                        taskActivity = new VolumesAlignmentForCtrActivityTask(adapter, activity);
                    else
                        throw new NotImplementedException();
                    break;

                default:
                    throw new NotImplementedException("Not implemented CAU: " + activity.CAU.ToString());
            }

            return taskActivity;
        }

        private static ITask<Exception> CreateTaskForDLMS(IDeviceActivity activity, DLMSDeviceAdapter adapter)
        {
            ITask<Exception> taskActivity = null;

            switch (activity.CAU)
            {
                case DeviceActivityCauses.Installation:
                    if (activity.Device.Model.Supports(SequenceModelParam.SEQUENCE_INSTALLATION_DLMS_UNITS))
                        taskActivity = new InstallationForDLMSUniTSActivityTask(adapter, activity);
                    else if (activity.Device.Model.Supports(SequenceModelParam.SEQUENCE_INSTALLATION_METER_DLMS))
                        taskActivity = new InstallationForMeterDLMSActivityTask(adapter, activity);
                    else if (activity.Device.Model.Supports(SequenceModelParam.SEQUENCE_INSTALLATION_ITRON_GALLUS_CELL_DLMS))
                        taskActivity = new InstallationForItronGallusCellDLMSLLSCPActivityTask(adapter, activity);
                    else if (activity.Device.Model.Supports(SequenceModelParam.SEQUENCE_INSTALLATION_ITRON_RF1sVG_DLMS))
                        taskActivity = new InstallationForItronRF1sVGDLMSLLSCPActivityTask(adapter, activity);
                    else if (activity.Device.Model.Supports(SequenceModelParam.SEQUENCE_INSTALLATION_METER_EE_DLMS))
                        taskActivity = new InstallationForMeterEEDLMSActivityTask(adapter, activity);
                    else
                        throw new NotImplementedException();
                    break;

                case DeviceActivityCauses.PushData:
                    if (activity.Device.Model.Supports(SequenceModelParam.SEQUENCE_PUSH_DATA_DLMS_UNITS))
                        taskActivity = new PM1PushSetupForDLMSUniTSActivityTask(adapter, activity);
                    else
                        throw new NotImplementedException();
                    break;

                case DeviceActivityCauses.CommunicationManagement:
                    if (activity.Device.Model.Supports(SequenceModelParam.SEQUENCE_COMM_MANAGEMENT_DLMS_UNITS))
                        taskActivity = new CommunicationManagementForDLMSUniTSActivityTask(adapter, activity);
                    else if (activity.Device.Model.Supports(SequenceModelParam.SEQUENCE_COMM_MANAGEMENT_METER_DLMS))
                        taskActivity = new CommunicationManagementForMeterDLMSActivityTask(adapter, activity);
                    else if (activity.Device.Model.Supports(SequenceModelParam.SEQUENCE_COMM_MANAGEMENT_METER_EE_DLMS))
                        taskActivity = new CommunicationManagementForMeterEEDLMSActivityTask(adapter, activity);
                    else
                        throw new NotImplementedException();
                    break;

                case DeviceActivityCauses.ValveConfiguration:
                    if (activity.Device.Model.Supports(SequenceModelParam.SEQUENCE_VALVE_CONFIGURATION_DLMS_UNITS))
                        taskActivity = new ValveConfigurationForDLMSUniTSActivityTask(adapter, activity);
                    else if (activity.Device.Model.Supports(SequenceModelParam.SEQUENCE_VALVE_CONFIGURATION_METER_DLMS))
                        taskActivity = new ValveConfigurationForMeterDLMSActivityTask(adapter, activity);
                    else
                        throw new NotImplementedException();
                    break;

                case DeviceActivityCauses.ValveStateManagement:
                    if (activity.Device.Model.Supports(SequenceModelParam.SEQUENCE_VALVE_STATE_MANAGEMENT_DLMS_UNITS))
                        taskActivity = new ValveStateManagementForDLMSUniTSActivityTask(adapter, activity);
                    else if (activity.Device.Model.Supports(SequenceModelParam.SEQUENCE_VALVE_STATE_MANAGEMENT_METER_DLMS))
                        taskActivity = new ValveStateManagementForMeterDLMSActivityTask(adapter, activity);
                    else if (activity.Device.Model.Supports(SequenceModelParam.SEQUENCE_VALVE_STATE_MANAGEMENT_METER_EE_DLMS))
                        taskActivity = new ValveStateManagementForMeterEEDLMSActivityTask(adapter, activity);
                    else
                        throw new NotImplementedException("DeviceActivityCauses.ValveStateManagement not implemented");
                    break;

                case DeviceActivityCauses.ReadDiagnostics:
                    if (activity.Device.Model.Supports(SequenceModelParam.SEQUENCE_READ_DIAGNOSTICS_DLMS_UNITS))
                        taskActivity = new ReadDeviceContentForDLMSUniTSActivityTask(adapter, activity);
                    else if (activity.Device.Model.Supports(SequenceModelParam.SEQUENCE_READ_DIAGNOSTICS_METER_DLMS))
                        taskActivity = new ReadDeviceContentForMeterDLMSActivityTask(adapter, activity);
                    else if (activity.Device.Model.Supports(SequenceModelParam.SEQUENCE_READ_DIAGNOSTICS_METER_EE_DLMS))
                        taskActivity = new ReadDeviceContentForMeterEEDLMSActivityTask(adapter, activity);
                    else
                        throw new NotImplementedException();
                    break;

                case DeviceActivityCauses.ResetCurrentDiagnostics:
                    if (activity.Device.Model.Supports(SequenceModelParam.SEQUENCE_DIAGNOSTICS_RESET_DLMS_UNITS))
                        taskActivity = new ResetDiagnosticsForDLMSUniTSActivityTask(adapter, activity);
                    else if (activity.Device.Model.Supports(SequenceModelParam.SEQUENCE_DIAGNOSTICS_RESET_METER_DLMS))
                        taskActivity = new ResetDiagnosticsForMeterDLMSActivityTask(adapter, activity);
                    else
                        throw new NotImplementedException();
                    break;

                case DeviceActivityCauses.FirmwareUpdate:
                    if (activity.Device.Model.Supports(SequenceModelParam.SEQUENCE_UPDATE_FIRMWARE_SAMGAS_169_DLMS_UNITS))
                        taskActivity = new FirmwareUpdateForSamgas169DLMSUniTSActivityTask(adapter, activity);
                    else if (activity.Device.Model.Supports(SequenceModelParam.SEQUENCE_UPDATE_FIRMWARE_SAMGAS_GSM_DLMS_UNITS))
                        taskActivity = new FirmwareUpdateForSamgasGSMDLMSUniTSActivityTask(adapter, activity);
                    else if (activity.Device.Model.Supports(SequenceModelParam.SEQUENCE_UPDATE_FIRMWARE_SAMGAS_NBIOT_DLMS_UNITS))
                        taskActivity = new FirmwareUpdateForSamgaNBIoTDLMSUniTSActivityTask(adapter, activity);
                    else if (activity.Device.Model.Supports(SequenceModelParam.SEQUENCE_UPDATE_FIRMWARE_LANDISGYR_169_DLMS_UNITS))
                        taskActivity = new FirmwareUpdateForLandisGyr169DLMSUniTSActivityTask(adapter, activity);
                    else if (activity.Device.Model.Supports(SequenceModelParam.SEQUENCE_UPDATE_FIRMWARE_STANDARD_GATEWAY_DLMS_UNITS))
                        taskActivity = new FirmwareUpdateForStandardGatewayDLMSUniTSActivityTask(adapter, activity);
                    else if (activity.Device.Model.Supports(SequenceModelParam.SEQUENCE_UPDATE_FIRMWARE_STANDARD_METER_GSM_OR_NBIoT_DLMS_UNITS))
                        taskActivity = new FirmwareUpdateForGSMOrNBIoTMeterDLMSUniTSActivityTask(adapter, activity);
                    else if (activity.Device.Model.Supports(SequenceModelParam.SEQUENCE_UPDATE_FIRMWARE_JANZ_EE_DLMS))
                        taskActivity = new FirmwareUpdateForJanzActivityTask(adapter, activity);
                    else
                        throw new NotImplementedException();
                    break;

                case DeviceActivityCauses.DataReadings:
                    if (activity.Device.Model.Supports(SequenceModelParam.SEQUENCE_HISTORICAL_DATA_DOWNLOAD_METER_DLMS_UNITS))
                        taskActivity = new HistoricalDataDownloadForMeterDLMSUniTSActivityTask(adapter, activity);
                    else if (activity.Device.Model.Supports(SequenceModelParam.SEQUENCE_HISTORICAL_DATA_DOWNLOAD_GATEWAY_DLMS_UNITS))
                        taskActivity = new HistoricalDataDownloadForGatewayDLMSUniTSActivityTask(adapter, activity);
                    else if (activity.Device.Model.Supports(SequenceModelParam.SEQUENCE_HISTORICAL_DATA_DOWNLOAD_METER_EE_DLMS))
                        taskActivity = new HistoricalDataDownloadForMeterEEDLMSActivityTask(adapter, activity);
                    else
                        throw new NotImplementedException();
                    break;

                case DeviceActivityCauses.CommunicationTest:
                    taskActivity = CreateForCommunicationTestOrDefault(activity, adapter, false);
                    if (taskActivity == null)
                        throw new NotImplementedException("DeviceActivityCauses.CommunicationTest not implemented");
                    break;

                case DeviceActivityCauses.PM1Affiliation:
                    taskActivity = CreateForAffiliationOrDefault(activity, adapter, false);
                    if (taskActivity == null)
                        throw new NotImplementedException("DeviceActivityCauses.PM1Affiliation not implemented");
                    break;

                case DeviceActivityCauses.AdvancedSettings:
                    if (activity.Device.Model.Supports(SequenceModelParam.SEQUENCE_ADVANCED_SETTINGS_DLMS_UNITS))
                        taskActivity = new AdvancedSettingsForDLMSUniTSActivityTask(adapter, activity);
                    else if (activity.Device.Model.Supports(SequenceModelParam.SEQUENCE_ADVANCED_SETTINGS_METER_DLMS))
                        taskActivity = new AdvancedSettingsForMeterDLMSActivityTask(adapter, activity);
                    else
                        throw new NotImplementedException();
                    break;

                case DeviceActivityCauses.BatteryChange:
                    if (activity.Device.Model.Supports(SequenceModelParam.SEQUENCE_BATTERY_CHANGE_DLMS_UNITS))
                        taskActivity = new BatteryChangeForMeterDLMSUniTSActivityTask(adapter, activity);

                    else if (activity.Device.Model.Supports(SequenceModelParam.SEQUENCE_BATTERY_CHANGE_ITRON_GALLUS_CELL_DLMS))
                        taskActivity = new BatteryChangeForItronGallusCellDLMSLLSCPActivityTask(adapter, activity);

                    else if (activity.Device.Model.Supports(SequenceModelParam.SEQUENCE_BATTERY_CHANGE_ITRON_RF1sVG_DLMS))
                        taskActivity = new BatteryChangeForItronRF1sVGDLMSLLSCPActivityTask(adapter, activity);

                    else if (activity.Device.Model.Supports(SequenceModelParam.SEQUENCE_BATTERY_CHANGE_SICONIA_NBIOT_DLMS_UNITS))
                        taskActivity = new BatteryChangeForSiconiaNBIoTDLMSUniTSActivityTask(adapter, activity);

                    else
                        throw new NotImplementedException();
                    break;

                default:
                    throw new NotImplementedException("Not implemented CAU: " + activity.CAU.ToString());
            }

            return taskActivity;
        }

        private static ITask<Exception> CreateTaskForModbus(IDeviceActivity activity, ModbusDeviceAdapter adapter)
        {
            ITask<Exception> taskActivity = null;

            switch (activity.Device.Model.Name)
            {
                case DeviceModelNames.FIORENTINI_EXPLORER_MINIDL:
                case DeviceModelNames.FIORENTINI_EXPLORER_MINIEVCD:
                    taskActivity = CreateTaskForModbusMiniDL(activity, adapter);
                    break;

                default:
                    throw new NotImplementedException("Not implemented model: " + activity.Device.Model.Name.ToString());

            }

            return taskActivity;
        }

        private static ITask<Exception> CreateTaskForModbusMiniDL(IDeviceActivity activity, ModbusDeviceAdapter adapter)
        {
            ITask<Exception> taskActivity = null;

            switch (activity.CAU)
            {
                case DeviceActivityCauses.Installation:
                    taskActivity = new InstallationForMiniDLActivityTask(adapter, activity);
                    break;

                case DeviceActivityCauses.ReadDiagnostics:
                    taskActivity = new ReadDeviceContentForMiniDLActivityTask(adapter, activity);
                    break;

                case DeviceActivityCauses.DataReadings:
                    taskActivity = new ReadingsForMiniDLActivityTask(adapter, activity);
                    break;

                case DeviceActivityCauses.FirmwareUpdate:
                    taskActivity = new FirmwareUpdateForMiniDLActivityTask(adapter, activity);
                    break;

                case DeviceActivityCauses.BatteryChange:
                    taskActivity = new BatteryChangeForMiniDLActivityTask(adapter, activity);
                    break;

                case DeviceActivityCauses.CommunicationManagement:
                    taskActivity = new CommunicationManagementForMiniDLActivityTask(adapter, activity);
                    break;

                case DeviceActivityCauses.CommunicationTest:
                    taskActivity = new SacCommunicationTestForMiniDLActivityTask(adapter, activity, false);
                    break;

                case DeviceActivityCauses.AdvancedSettings:
                    taskActivity = new AdvancedSettingsForMiniDLActivityTask(adapter, activity);
                    break;

                case DeviceActivityCauses.VolumesAlignment:
                    if (activity.Device.Model.Supports(SequenceModelParam.SEQUENCE_VOLUMES_ALIGNMENT_MINIEVCD))
                        taskActivity = new VolumesAlignmentForMiniEVCDActivityTask(adapter, activity);
                    else
                        throw new NotImplementedException("Not implemented CAU: " + activity.CAU.ToString());
                    break;

                default:
                    throw new NotImplementedException("Not implemented CAU: " + activity.CAU.ToString());
            }

            return taskActivity;
        }

        private static ITask<Exception> CreateTaskForIEC21(IDeviceActivity activity, IEC21DeviceAdapter adapter)
        {
            ITask<Exception> taskActivity = null;

            switch (activity.CAU)
            {
                case DeviceActivityCauses.ReadDiagnostics:
                    taskActivity = new ReadDeviceContentForIEC21ActivityTask(adapter, activity);
                    break;

                case DeviceActivityCauses.AdvancedSettings:
                    if (activity.Device.Model.Supports(SequenceModelParam.SEQUENCE_ADVANCED_SETTINGS_METERSIT_IEC))
                        taskActivity = new AdvancedSettingsForIEC21MetersitActivityTask(adapter, activity);
                    else
                        throw new NotImplementedException();
                    break;

                case DeviceActivityCauses.CommunicationManagement:
                    if (activity.Device.Model.Supports(SequenceModelParam.SEQUENCE_COMMUNICATION_MANAGEMENT_METERSIT_IEC))
                        taskActivity = new CommunicationManagementForIEC21MetersitActivityTask(adapter, activity);
                    else
                        throw new NotImplementedException();
                    break;

                case DeviceActivityCauses.Installation:
                    if (activity.Device.Model.Supports(SequenceModelParam.SEQUENCE_INSTALLATION_METERSIT_IEC))
                        taskActivity = new InstallationForIEC21MetersitActivityTask(adapter, activity);
                    else if (activity.Device.Model.Supports(SequenceModelParam.SEQUENCE_INSTALLATION_CEWE_PROMETER_IEC))
                        taskActivity = new InstallationForIEC21CeweActivityTask(adapter, activity);
                    else
                        throw new NotImplementedException();
                    break;

                case DeviceActivityCauses.ValveConfiguration:
                    if (activity.Device.Model.Supports(SequenceModelParam.SEQUENCE_VALVE_CONFIGURATION_METERSIT_IEC))
                        taskActivity = new ValveConfigurationForIEC21MetersitActivityTask(adapter, activity);
                    else
                        throw new NotImplementedException();
                    break;

                case DeviceActivityCauses.ValveStateManagement:
                    if (activity.Device.Model.Supports(SequenceModelParam.SEQUENCE_VALVE_STATE_MANAGEMENT_METERSIT_IEC))
                        taskActivity = new ValveStateManagementForIEC21MetersitActivityTask(adapter, activity);
                    else
                        throw new NotImplementedException();
                    break;

                default:
                    throw new NotImplementedException("Not implemented CAU: " + activity.CAU.ToString());
            }

            return taskActivity;
        }

        private static ITask<Exception> CreateTaskForEnigma(IDeviceActivity activity, EnigmaDeviceAdapter adapter)
        {
            ITask<Exception> taskActivity = null;

            switch (activity.CAU)
            {
                case DeviceActivityCauses.ReadDiagnostics:
                    if (activity.Device.Model.Supports(SequenceModelParam.SEQUENCE_READ_DIAGNOSTICS_ENIGMA))
                        taskActivity = new ReadDeviceContentForEnigmaActivityTask(adapter, activity);
                    else
                        throw new NotImplementedException();
                    break;

                case DeviceActivityCauses.Installation:
                    if (activity.Device.Model.Supports(SequenceModelParam.SEQUENCE_INSTALLATION_ENIGMA))
                        taskActivity = new InstallationForEnigmaActivityTask(adapter, activity);
                    else
                        throw new NotImplementedException();
                    break;

                case DeviceActivityCauses.CommunicationManagement:
                    if (activity.Device.Model.Supports(SequenceModelParam.SEQUENCE_COMMUNICATION_MANAGEMENT_DRONE_KOMPACT))
                        taskActivity = new CommunicationManagementForDroneKompactActivityTask(adapter, activity);
                    else
                        throw new NotImplementedException();
                    break;

                case DeviceActivityCauses.RealTime:
                    taskActivity = new RealTimeForDroneKompactActivityTask(adapter, activity);
                    break;

                case DeviceActivityCauses.ModemDiagnosticsRealTime:
                    taskActivity = new ModemDiagnosticsRealTimeForEnigmaActivityTask(adapter, activity);
                    break;

                case DeviceActivityCauses.PostcardSMS:
                    if (activity.Device.Model.Supports(SequenceModelParam.SEQUENCE_POSTCARD_SMS_ENIGMA))
                        taskActivity = new PostcardSMSForDroneKompactActivityTask(adapter, activity);
                    else
                        throw new NotImplementedException();
                    break;

                case DeviceActivityCauses.AdvancedSettings:
                    taskActivity = new AdvancedSettingsForEnigmaActivityTask(adapter, activity);
                    break;

                case DeviceActivityCauses.FirmwareUpdate:
                    taskActivity = new FirmwareUpdateForEnigmaActivityTask(adapter, activity);
                    break;

                default:
                    throw new NotImplementedException("Not implemented CAU: " + activity.CAU.ToString());

            }

            return taskActivity;
        }
    }
}