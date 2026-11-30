using RETIAMM.Comm.Dlms.Types.General;
using RETIAMM.Comm.Dlms.Types.Readings.DailyLoadProfile;
using RETIAMM.Comm.Dlms.Types.Readings.Events;
using RETIAMM.Common.Devices;
using RETIAMM.Common.Extensions;
using RETIAMM.Contracts;
using RETIAMM.Contracts.Devices;
using RETIAMM.Contracts.Devices.Readings;
using RETIAMM.Contracts.Devices.Readings.Billing;
using RETIAMM.Contracts.Devices.Readings.Enrolling;
using RETIAMM.Contracts.Devices.Readings.Events;
using System;
using System.Collections.Generic;

namespace RETIAMM.Comm.Dlms.Layers
{
    public class DLMSDemoValuesStore : DemoValuesStore
    {
        private static readonly Lazy<DLMSDemoValuesStore> _instance = new Lazy<DLMSDemoValuesStore>(() => new DLMSDemoValuesStore());

        public static DLMSDemoValuesStore Instance { get { return _instance.Value; } }

        private DLMSDemoValuesStore()
        {
            SetupAllValues();
        }

        public void SetupIdentityValues(DeviceModelNames modelName)
        {
            switch (modelName)
            {
                case DeviceModelNames.SAMGAS_RSE_169:
                    Values.SerialNumber.SetValue(DLMSDeviceAdapter.LdnForSamgas169Demo);
                    break;

                case DeviceModelNames.SAMGAS_RSE_GSM:
                    Values.SerialNumber.SetValue(DLMSDeviceAdapter.LdnForSamgasGsmDemo);
                    break;

                case DeviceModelNames.SAMGAS_RSE_NBIOT:
                    Values.SerialNumber.SetValue(DLMSDeviceAdapter.LdnForSamgasNBIOTDemo);
                    break;

                case DeviceModelNames.ITRON_GALLUS_CELL:
                    Values.SerialNumber.SetValue(DLMSDeviceAdapter.LdnForItronCellDemo);
                    break;

                case DeviceModelNames.ITRON_RF1_SVG:
                    Values.SerialNumber.SetValue(DLMSDeviceAdapter.LdnForItronRF1sVGDemo);
                    break;

                case DeviceModelNames.LANDISGYR_169:
                    Values.SerialNumber.SetValue(DLMSDeviceAdapter.LdnForLANDISGYR169Demo);
                    break;

                case DeviceModelNames.DIGICOM_GATEWAY:
                    Values.SerialNumber.SetValue(DLMSDeviceAdapter.LdnForDigicomGatewayDemo);
                    break;

                case DeviceModelNames.TIESSE_GATEWAY:
                    Values.SerialNumber.SetValue(DLMSDeviceAdapter.LdnForTiesseGatewayDemo);
                    break;

                case DeviceModelNames.TERRANOVA_169:
                    Values.SerialNumber.SetValue(DLMSDeviceAdapter.LdnForTERRANOVA169Demo);
                    break;

                case DeviceModelNames.TERRANOVA_GATEWAY:
                    Values.SerialNumber.SetValue(DLMSDeviceAdapter.LdnForTERRANOVAGatewayDemo);
                    break;

                case DeviceModelNames.MENOWATT_GATEWAY:
                    Values.SerialNumber.SetValue(DLMSDeviceAdapter.LdnForMenoWattGatewayDemo);
                    break;

                case DeviceModelNames.JANZ_C3801R4LRF_NBIOT:
                    Values.DeviceID.SetValue(DLMSDeviceAdapter.DeviceIDForJanz3801Demo);
                    Values.SerialNumber.SetValue(DLMSDeviceAdapter.LdnForJanz3801Demo);
                    break;

                case DeviceModelNames.SICONIA_NBIOT:
                    Values.SerialNumber.SetValue(DLMSDeviceAdapter.LdnForSiconiaNBIoTDemo);
                    break;

                default:
                    Values.DeviceID.SetValue(null, new MissingValueException());
                    Values.SerialNumber.SetValue(null, new MissingValueException());
                    break;
            }

            Values.MeteringPointID.SetValue(DLMSDeviceAdapter.MeteringPointIDForDemo);
        }

        private void SetupAllValues()
        {
            SetupIdentityValues(Values.Model.Name);

            var battery0 = new BatteryInfo(new EstimatedSeconds(500));
            battery0.InitialCapacity = 50;
            var battery1 = new BatteryInfo(new EstimatedSeconds(6600));
            battery1.InitialCapacity = 80;
            Values.Battery0.SetValue(battery0);
            Values.Battery1.SetValue(battery1);
            Values.BatteryChangeSettings.SetValue(new BatteryChangeSettings());
            Values.BatteryChangeSettings.Value.Add(Batteries.First, new BatteryInfo(4, true));
            Values.BatteryChangeSettings.Value.Add(Batteries.Second, new BatteryInfo(10, true));
            Values.BatteryChangeSettings.Value.Add(Batteries.M1, new BatteryInfo(true));
            Values.BatteryChangeSettings.Value.Add(Batteries.M2, new BatteryInfo(true));
            Values.BatteryChangeSettings.Value.Add(Batteries.M3, new BatteryInfo(true));
            Values.BatteryChangeSettings.Value.Add(Batteries.M4, new BatteryInfo(true));

            Values.Client1.SetValue(new RemoteClient("127.0.0.0.1", "80"));
            Values.Client2.SetValue(new RemoteClient("+0123456789"));

            AssignDemoCurrentDiagnostics();

            Values.Disco.SetValue("5536");

            AssignDemoFirmware();

            Values.LocalTime.SetValue(DateTime.Now);
            Values.Status.SetValue(RETIAMM.Contracts.Devices.DeviceStatus.Normal);
            Values.TimeZone.SetValue(KnownTimeZoneValues.WEuropeStandardTime);
            Values.DaylightSavingsEnabled.SetValue(false);
            Values.IMFrameCounter.SetValue(10);

            Values.VB.SetValue(324);
            Values.VE.SetValue(130);
            Values.VM.SetValue(800);

            Values.ActiveEnergyImport.SetValue(22);
            Values.ActiveEnergyExport.SetValue(42);
            Values.ReactiveEnergyQI.SetValue(67);
            Values.ReactiveEnergyQII.SetValue(46);
            Values.ReactiveEnergyQIII.SetValue(23);
            Values.ReactiveEnergyQIV.SetValue(788);
            Values.MaximumDemandActivePowerImport.SetValue(100);
            Values.MaximumDemandActivePowerImport.Timestamp = DateTime.Now;
            Values.MaximumDemandActivePowerExport.SetValue(17);
            Values.InstantaneousActivePowerExport.SetValue(33);
            Values.InstantaneousActivePowerImport.SetValue(44);

            var standardSearchResult = new DeviceEventsSearchResult();
            standardSearchResult.SearchCriteria.From = DateTime.Now;
            standardSearchResult.SearchCriteria.To = DateTime.Now.AddDays(1);
            standardSearchResult.Events.Add(new DeviceEvent(DeviceEventKind.Standard) { ID = "1", Code = "99", Timestamp = DateTime.Now });
            standardSearchResult.Events.Add(new DeviceEvent(DeviceEventKind.Standard) { ID = "2", Code = "2", Timestamp = DateTime.Now });

            Values.StandardEventLogEntriesCount.SetValue((uint)standardSearchResult.Events.Count);
            Values.StandardEventsSearchResult.SetValue(standardSearchResult);

            var powerContractSearchResult = new DeviceEventsSearchResult();
            powerContractSearchResult.SearchCriteria.From = DateTime.Now;
            powerContractSearchResult.SearchCriteria.To = DateTime.Now.AddDays(2);
            powerContractSearchResult.Events.Add(new DeviceEvent(DeviceEventKind.PowerContract) { ID = "3", Code = "255", Timestamp = DateTime.Now });
            powerContractSearchResult.Events.Add(new DeviceEvent(DeviceEventKind.PowerContract) { ID = "4", Code = "45", Timestamp = DateTime.Now });

            Values.PowerContractEventEntriesCount.SetValue((uint)powerContractSearchResult.Events.Count);
            Values.PowerContractEventsSearchResult.SetValue(powerContractSearchResult);

            var firmwareSearchResult = new DeviceEventsSearchResult();
            firmwareSearchResult.SearchCriteria.From = DateTime.Now;
            firmwareSearchResult.SearchCriteria.To = DateTime.Now.AddDays(3);
            firmwareSearchResult.Events.Add(new DeviceEvent(DeviceEventKind.Firmware) { ID = "5", Code = "97", Timestamp = DateTime.Now });
            firmwareSearchResult.Events.Add(new DeviceEvent(DeviceEventKind.Firmware) { ID = "6", Code = "119", Timestamp = DateTime.Now });

            Values.FirmwareEventEntriesCount.SetValue((uint)firmwareSearchResult.Events.Count);
            Values.FirmwareEventsSearchResult.SetValue(firmwareSearchResult);

            var synchronizationSearchResult = new DeviceEventsSearchResult();
            synchronizationSearchResult.SearchCriteria.From = DateTime.Now;
            synchronizationSearchResult.SearchCriteria.To = DateTime.Now.AddDays(4);
            synchronizationSearchResult.Events.Add(new DeviceEvent(DeviceEventKind.Synchronization) { ID = "7", Code = "98", Timestamp = DateTime.Now });
            synchronizationSearchResult.Events.Add(new DeviceEvent(DeviceEventKind.Synchronization) { ID = "8", Code = "255", Timestamp = DateTime.Now });

            Values.SynchronizationEventEntriesCount.SetValue((uint)synchronizationSearchResult.Events.Count);
            Values.SynchronizationEventsSearchResult.SetValue(synchronizationSearchResult);

            var configurationSearchResult = new DeviceEventsSearchResult();
            configurationSearchResult.SearchCriteria.From = DateTime.Now;
            configurationSearchResult.SearchCriteria.To = DateTime.Now.AddDays(5);
            configurationSearchResult.Events.Add(new DeviceEvent(DeviceEventKind.Configuration) { ID = "9", Code = "122", Timestamp = DateTime.Now });
            configurationSearchResult.Events.Add(new DeviceEvent(DeviceEventKind.Configuration) { ID = "10", Code = "123", Timestamp = DateTime.Now });

            Values.ConfigurationEventEntriesCount.SetValue((uint)configurationSearchResult.Events.Count);
            Values.ConfigurationEventsSearchResult.SetValue(configurationSearchResult);

            var disconnectControlSearchResult = new DeviceEventsSearchResult();
            disconnectControlSearchResult.SearchCriteria.From = DateTime.Now;
            disconnectControlSearchResult.SearchCriteria.To = DateTime.Now.AddDays(6);
            disconnectControlSearchResult.Events.Add(new DeviceEvent(DeviceEventKind.DisconnectControl) { ID = "11", Code = "1", Timestamp = DateTime.Now });
            disconnectControlSearchResult.Events.Add(new DeviceEvent(DeviceEventKind.DisconnectControl) { ID = "12", Code = "12", Timestamp = DateTime.Now });

            Values.DisconnectControlEventEntriesCount.SetValue((uint)disconnectControlSearchResult.Events.Count);
            Values.DisconnectControlEventsSearchResult.SetValue(disconnectControlSearchResult);

            var powerFailuresSearchResult = new DeviceEventsSearchResult();
            powerFailuresSearchResult.SearchCriteria.From = DateTime.Now;
            powerFailuresSearchResult.SearchCriteria.To = DateTime.Now.AddDays(7);
            string powerFailuresSearchResultUnkownEventCode = "55";
            powerFailuresSearchResult.Events.Add(new DeviceEvent(DeviceEventKind.PowerFailures) { ID = "89", Code = powerFailuresSearchResultUnkownEventCode, Timestamp = DateTime.Now });
            powerFailuresSearchResult.Events.Add(new DeviceEvent(DeviceEventKind.PowerFailures) { ID = "77", Code = "9", Timestamp = DateTime.Now });
            powerFailuresSearchResult.Events.Add(new DeviceEvent(DeviceEventKind.PowerFailures) { ID = "12", Code = "1", Timestamp = DateTime.Now });
            powerFailuresSearchResult.Events.Add(new DeviceEvent(DeviceEventKind.PowerFailures) { ID = "14", Code = "255", Timestamp = DateTime.Now });

            Values.PowerQualityEventEntriesCount.SetValue((uint)powerFailuresSearchResult.Events.Count);
            Values.PowerQualityEventsSearchResult.SetValue(powerFailuresSearchResult);

            var qualityOfServiceSearchResult = new DeviceEventsSearchResult();
            qualityOfServiceSearchResult.SearchCriteria.From = DateTime.Now;
            qualityOfServiceSearchResult.SearchCriteria.To = DateTime.Now.AddDays(8);
            qualityOfServiceSearchResult.Events.Add(new DeviceEvent(DeviceEventKind.QualityOfService) { ID = "14", Code = "13", Timestamp = DateTime.Now });
            qualityOfServiceSearchResult.Events.Add(new DeviceEvent(DeviceEventKind.QualityOfService) { ID = "15", Code = "17", Timestamp = DateTime.Now });

            Values.FinishedPowerEventQualityEntriesCount.SetValue((uint)qualityOfServiceSearchResult.Events.Count);
            Values.FinishedPowerQualityEventsSearchResult.SetValue(qualityOfServiceSearchResult);

            var fraudSearchResult = new DeviceEventsSearchResult();
            fraudSearchResult.SearchCriteria.From = DateTime.Now;
            fraudSearchResult.SearchCriteria.To = DateTime.Now.AddDays(9);
            fraudSearchResult.Events.Add(new DeviceEvent(DeviceEventKind.Fraud) { ID = "16", Code = "1", Timestamp = DateTime.Now });
            fraudSearchResult.Events.Add(new DeviceEvent(DeviceEventKind.Fraud) { ID = "17", Code = "2", Timestamp = DateTime.Now });

            Values.FraudDetectionEventEntriesCount.SetValue((uint)fraudSearchResult.Events.Count);
            Values.FraudDetectionEventsSearchResult.SetValue(fraudSearchResult);

            var dailyEnergySearchResult = new DeviceReadingsSearchResult();
            dailyEnergySearchResult.SearchCriteria.From = DateTime.Now;
            dailyEnergySearchResult.SearchCriteria.To = DateTime.Now.AddDays(9);
            DeviceReading dailyReading = new DeviceReading() { Timestamp = DateTime.Now, Validity = DeviceReadingValidity.Ok };
            dailyReading.Data.Add(new DeviceReadingSample(DeviceReadingKind.ActiveEnergyImport) { Value = 23.33, Tariff = DeviceReadingTariff.T2, Representation = DeviceReadingRepresentation.Demand, Timestamp = DateTime.Now, UnitMeasure = UnitMeasures.Density_lbm_ft3 });
            dailyReading.Data.Add(new DeviceReadingSample(DeviceReadingKind.ActiveEnergyExport) { Value = 22.33 });
            dailyReading.Data.Add(new DeviceReadingSample(DeviceReadingKind.ReactiveEnergyQI) { Value = 10 });
            dailyReading.Data.Add(new DeviceReadingSample(DeviceReadingKind.ReactiveEnergyQII) { Value = 256 });
            dailyReading.Data.Add(new DeviceReadingSample(DeviceReadingKind.ReactiveEnergyQIII) { Value = 128 });
            dailyReading.Data.Add(new DeviceReadingSample(DeviceReadingKind.ReactiveEnergyQIV) { Value = 800 });
            dailyReading.Data.Add(new DeviceReadingSample(DeviceReadingKind.ApparentEnergyImport) { Value = 200 });
            dailyReading.Data.Add(new DeviceReadingSample(DeviceReadingKind.ApparentEnergyExport) { Value = 200 });
            dailyReading.Data.Add(new DeviceReadingSample(DeviceReadingKind.ReactiveEnergyImport) { Value = 10 });
            dailyReading.Data.Add(new DeviceReadingSample(DeviceReadingKind.ReactiveEnergyExport) { Value = 200 });
            dailyReading.Data.Add(new DeviceReadingSample(DeviceReadingKind.ReactiveEnergyInductive) { Value = 10 });
            dailyReading.Data.Add(new DeviceReadingSample(DeviceReadingKind.ReactiveEnergyCapacitive) { Value = 10 });
            dailyReading.Data.Add(new DeviceReadingSample(DeviceReadingKind.PhaseVoltage) { Value = 10 });
            dailyReading.Data.Add(new DeviceReadingSample(DeviceReadingKind.LineToLineVoltage) { Value = 10 });
            dailyReading.Data.Add(new DeviceReadingSample(DeviceReadingKind.Current) { Value = 10 });
            dailyReading.Data.Add(new DeviceReadingSample(DeviceReadingKind.ActivePower) { Value = 10 });
            dailyReading.Data.Add(new DeviceReadingSample(DeviceReadingKind.ReactivePower) { Value = 10 });
            dailyReading.Data.Add(new DeviceReadingSample(DeviceReadingKind.ApparentPower) { Value = 10 });
            dailyReading.Data.Add(new DeviceReadingSample(DeviceReadingKind.Frequency) { Value = 10 });
            dailyReading.Data.Add(new DeviceReadingSample(DeviceReadingKind.PhaseAngle) { Value = 33.4 });
            dailyReading.Data.Add(new DeviceReadingSample(DeviceReadingKind.PowerFactor) { Value = 310 });
            dailyReading.Data.Add(new DeviceReadingSample(DeviceReadingKind.THDV) { Value = 310 });
            dailyReading.Data.Add(new DeviceReadingSample(DeviceReadingKind.THDI) { Value = 610 });
            dailyReading.Data.Add(new DeviceReadingSample(DeviceReadingKind.ActivePowerImport) { Value = 510 });
            dailyReading.Data.Add(new DeviceReadingSample(DeviceReadingKind.ActivePowerExport) { Value = 410 });
            dailyReading.Data.Add(new DeviceReadingSample(DeviceReadingKind.ReactivePowerImport) { Value = 610 });
            dailyReading.Data.Add(new DeviceReadingSample(DeviceReadingKind.ReactivePowerExport) { Value = 510 });
            dailyReading.Data.Add(new DeviceReadingSample(DeviceReadingKind.ReactivePowerInductive) { Value = 410 });
            dailyReading.Data.Add(new DeviceReadingSample(DeviceReadingKind.ReactivePowerCapacitive) { Value = 310 });
            dailyReading.Data.Add(new DeviceReadingSample(DeviceReadingKind.ReactivePowerQI) { Value = 10 });
            dailyReading.Data.Add(new DeviceReadingSample(DeviceReadingKind.ReactivePowerQII) { Value = 510 });
            dailyReading.Data.Add(new DeviceReadingSample(DeviceReadingKind.ReactivePowerQIII) { Value = 140 });
            dailyReading.Data.Add(new DeviceReadingSample(DeviceReadingKind.ReactivePowerQIV) { Value = 11 });
            dailyReading.Data.Add(new DeviceReadingSample(DeviceReadingKind.ApparentPowerImport) { Value = 12 });
            dailyReading.Data.Add(new DeviceReadingSample(DeviceReadingKind.ApparentPowerExport) { Value = 13, });

            dailyEnergySearchResult.Readings.Add(dailyReading);
            dailyEnergySearchResult.Readings.Add(new DeviceReading() { Timestamp = DateTime.Now.AddMinutes(11) });

            Values.DailyLoadProfileCount.SetValue((uint)dailyEnergySearchResult.Readings.Count);
            Values.DailyEnergySamples.SetValue(dailyEnergySearchResult);

            var demandManagementSearchResult = new DeviceEventsSearchResult();
            demandManagementSearchResult.SearchCriteria.From = DateTime.Now;
            demandManagementSearchResult.SearchCriteria.To = DateTime.Now.AddDays(10);
            demandManagementSearchResult.Events.Add(new DeviceEvent(DeviceEventKind.DemandManagement) { ID = "18", Code = "95", Timestamp = DateTime.Now });
            demandManagementSearchResult.Events.Add(new DeviceEvent(DeviceEventKind.DemandManagement) { ID = "19", Code = "96", Timestamp = DateTime.Now });

            Values.DemandManagementEventEntriesCount.SetValue((uint)demandManagementSearchResult.Events.Count);
            Values.DemandManagementEventsSearchResult.SetValue(demandManagementSearchResult);

            var commonSearchResult = new DeviceEventsSearchResult();
            commonSearchResult.SearchCriteria.From = DateTime.Now;
            commonSearchResult.SearchCriteria.To = DateTime.Now.AddDays(10);
            commonSearchResult.Events.Add(new DeviceEvent(DeviceEventKind.Common) { ID = "22", Code = "1", Timestamp = DateTime.Now });
            commonSearchResult.Events.Add(new DeviceEvent(DeviceEventKind.Common) { ID = "25", Code = "2", Timestamp = DateTime.Now });

            Values.CommonEventEntriesCount.SetValue((uint)commonSearchResult.Events.Count);
            Values.CommonEventsSearchResult.SetValue(commonSearchResult);

            Values.StartOfConventionalGasDay.SetValue(null);

            Values.ValveOutputState.SetValue(false);
            Values.ValveControlState.SetValue(ValveControlStateValues.Disconnected);
            Values.ValveClosedDueToCommunicationAbsenceForFewDays.SetValue(false);
            Values.ValveClosedDueToFewTamperingAttempts.SetValue(false);
            Values.ValveClosedDueToBatteryLevelBelowDefinedValue.SetValue(false);
            Values.ValveClosedDueToUnauthorizedBatteryChange.SetValue(false);
            Values.ValveClosedDueToBatteryChangeTimeExceededMaximumLimit.SetValue(false);
            Values.ValveClosedDueToMeasuringSystemFault.SetValue(false);
            Values.ValveClosedDueToRemoteOrLocalCommand.SetValue(false);

            Values.ValveMustBeClosedWhenCommAbsenceForAConfigurableTime.SetValue(true);
            Values.ValveNumberOfDaysWithoutCommsThreshold.SetValue(100);
            Values.ValveMustBeClosedWhenTamperingAttemptsAboveThreshold.SetValue(true);
            Values.ValveTamperingAttemptsThreshold.SetValue(150);
            Values.ValveMustBeClosedWhenCriticalBatteryLevel.SetValue(true);
            Values.ValveMustBeClosedWhenUnauthorizedBatteryChange.SetValue(true);
            Values.ValveMustBeClosedWhenTooLongBatteryChange.SetValue(true);
            Values.ValveMustBeClosedWhenMeasuringSystemFault.SetValue(true);
            Values.ValveCannotBeClosedOnSpecialDays.SetValue(true);
            Values.ValvePINNeededForOpening.SetValue(true);
            Values.ValveEnablePin.SetValue(2200);
            Values.ValveMandatoryTestOnLossInOpening.SetValue(true);
            Values.ValveMustBeClosedWhenTamperingEvent.SetValue(true);
            Values.ValveMustBeClosedWhenOverflowEvent.SetValue(false);
            Values.ValveMustBeClosedWhenBackflowEvent.SetValue(true);
            Values.ValveMustBeClosedWhenBatteryLowEvent.SetValue(false);

            Values.LeakageTestDuration.SetValue(10);
            Values.LeakageGasFlow.SetValue(3);

            Values.SACCommunicationEnabled.SetValue(true);
            Values.PushFrequency1.SetValue(1800);
            Values.PushFrequency2.SetValue(3300);
            object janzRawGPRSParameters = new object[] { 0, 1, 2, (uint)1380761448, (ushort)80, 5, (ushort)6, (ushort)25000, 8, 9, 10 };
            Values.Janz.RawGRPSParameters.SetValue(janzRawGPRSParameters);
            Values.AwakeningTime1.SetValue(new TimeSpan(5, 7, 0));
            Values.AwakeningTime2.SetValue(new TimeSpan(4, 7, 0));
            Values.AwakeningTime3.SetValue(new TimeSpan(4, 5, 0));
            Values.AwakeningTime4.SetValue(new TimeSpan(7, 7, 0));
            Values.AwakeningTime5.SetValue(new TimeSpan(10, 27, 0));
            Values.WakeUpDurationMinutes.SetValue(10);

            Values.PM1RandomAwakeningTime.SetValue(new TimeSpan(10, 0, 0));

            Values.IPAddress.SetValue("255.255.255.5");

            Values.Port.SetValue("10");

            Values.Apn.SetValue("Apn Sample 2");
            Values.SimPin.SetValue("111");

            Values.Username.SetValue("Username sample");
            Values.Password.SetValue("Password sample");

            Values.Battery0.Value.RemainingUseTime.Content = 23;
            Values.Battery1.Value.RemainingUseTime.Content = 50;

            Values.MGFrameCounter.SetValue(24);
            Values.PP3CellInfo.SetValue("234234");

            Values.IMSetupPermissions.SetValue(DeviceIMSetupPermissions.DatabaseResetAllowed | DeviceIMSetupPermissions.MetrologicaParametersChangeAllowed | DeviceIMSetupPermissions.SetAndActionsAllowed);


            PhysicalChannelInformationPlanFlags physicalChannelsflags = PhysicalChannelInformationPlanFlags.Channel_1a_4800Bps
                                                                        | PhysicalChannelInformationPlanFlags.Channel_1b_4800Bps
                                                                        | PhysicalChannelInformationPlanFlags.Channel_2a_2400Bps
                                                                        | PhysicalChannelInformationPlanFlags.Channel_2b_2400Bps
                                                                        | PhysicalChannelInformationPlanFlags.Channel_3a_4800Bps
                                                                        | PhysicalChannelInformationPlanFlags.Channel_3b_4800Bps;

            PhysicalChannelInformationPlan channelPlan = new PhysicalChannelInformationPlan(physicalChannelsflags);
            Values.PhysicalChannelInformationPlan.SetValue(channelPlan);
            Values.PhysicalChannelInformationPlan2.SetValue(new PhysicalChannelInformationPlan(PhysicalChannelInformationPlanFlags.Channel_1a_4800Bps));
            Values.PhysicalChannelInformationPlan3.SetValue(new PhysicalChannelInformationPlan(PhysicalChannelInformationPlanFlags.Channel_1b_4800Bps));
            Values.PhysicalChannelInformationPlan4.SetValue(new PhysicalChannelInformationPlan(PhysicalChannelInformationPlanFlags.Channel_2b_2400Bps));
            Values.PhysicalChannelInformationPlan5.SetValue(new PhysicalChannelInformationPlan(PhysicalChannelInformationPlanFlags.Channel_1a_4800Bps));
            Values.PhysicalChannelInformationPlan6.SetValue(new PhysicalChannelInformationPlan(PhysicalChannelInformationPlanFlags.Channel_2b_4800Bps));

            InitializeHistoricalDataDownloads();

            Values.PM1TransmittingERPower.SetValue(new PM1RSSI(10));
            Values.PM1TransmittingERPower2.SetValue(new PM1RSSI(20));
            Values.PM1TransmittingERPower3.SetValue(new PM1RSSI(40));
            Values.PM1TransmittingERPower4.SetValue(new PM1RSSI(60));
            Values.PM1TransmittingERPower5.SetValue(new PM1RSSI(80));
            Values.PM1TransmittingERPower6.SetValue(new PM1RSSI(100));

            Values.MaxDurationMinutes.SetValue(40);
            Values.PM1AffiliationModality.SetValue(PM1AffiliationModality.ModoNC);

            var networkFlags = new UniTSPM1NetworkStatusModeFlags();
            networkFlags.SetFlag(DLMSPM1NetworkStatusMode.RFMode, true);
            networkFlags.SetFlag(DLMSPM1NetworkStatusMode.Orfano, true);
            Values.PM1NetworkStatus.SetValue(networkFlags);

            Values.IsDiagnosticsToBeReset.SetValue(true);
            Values.IsMetrologicalLogToBeReset.SetValue(false);
            Values.IsEventLogToBeReset.SetValue(false);
            Values.IsNotEnrolledListToBeReset.SetValue(false);
            Values.IsEnrolledListToBeReset.SetValue(false);
            Values.IsWhiteListToBeReset.SetValue(false);

            Values.FirmwareUpdateModality.SetValue(DeviceAssociationType.InstallerMaintainer);
            Values.FirmwareInitiatePreProtectedMessages.SetValue(new List<PreProtectedInfo>());
            Values.FirmwareImagePathFileName.SetValue(@"C:\RETIAMM\Data\Firmware\0AF\SAMGAS_RSE_GSM\GSM_9E6A_0136_KernKsysPlug.fwr");
            Values.FirmwareOperation.SetValue(FirmwareOperations.FullUpgrade);
            Values.FirmwareVersion.SetValue("FWVersion");

            Values.FirmwareImageKDL.SetValue(new byte[] { 0x07, 0xDF, 0x01, 0x01, 0xFF });
            Values.FirmwareImageHashTag.SetValue(new byte[] { 0x30, 0x30, 0x30, 0x30, 0x30, 0x30, 0x30, 0x30 });
            Values.FirmwareKeyC.SetValue(new byte[] { 0x07, 0xDF, 0x01, 0x01, 0xFF });

            Values.PulseWeightVM.SetValue(20.20f);
            Values.AssociatedMeterSize.SetValue(Calibro.G2500);
            Values.CO2CTR.SetValue(9000);
            Values.H2CTR.SetValue(100);
            Values.PCSCTR.SetValue(0);
            Values.DGasCTR.SetValue(1);

            Values.TraceLoadProfilePeriod.SetValue((uint)TraceLoadProfilePeriod.Period3600);

            Values.ModemNetworkStatus.SetValue(ModemNetworkStatus.SetupCompleted);

            Values.InternalIPAddress.SetValue("126.128.33.5");
            Values.InternalPort.SetValue("94");

            Values.PushSchedulerSettings1OnClosedValve.SetValue(
                new PushSchedulerExecutionTime { Year = 0, Month = 0, DayOfMonth = 1, DayOfWeek = 8, AwakeningTime = new TimeSpan(0, 9, 0) });
            Values.PushSchedulerSettings3OnClosedValve.SetValue(new PushSchedulerExecutionTime()
            {
                Year = 0,
                Month = 0,
                DayOfMonth = 3,
                DayOfWeek = 4,
                AwakeningTime = new TimeSpan(11, 11, 10)
            });
            Values.PushSetupRandomisationStartIntervalOnClosedValve.SetValue(new TimeSpan(6, 20, 20));
            Values.PushSetupRandomisationStartIntervalOnOpenedValve.SetValue(new TimeSpan(1, 0, 0));
            Values.PushSetupRandomisationStartIntervalOnOrphanState.SetValue(new TimeSpan(7, 0, 0));
            Values.PushSetupRandomisationStartIntervalOnBillingState.SetValue(new TimeSpan(5, 12, 20));

            Values.NumberOfActivations.SetValue(363);
            Values.TotalTimeOfActivity.SetValue(2675);
            Values.NumberOfNetworkRegistrations.SetValue(1);
            Values.TotalTimeSpentInNetworkRegistration.SetValue(565);
            Values.NumberOfSentBytes.SetValue(73);
            Values.NumberOfReceivedBytes.SetValue(0);
            Values.NumberOfReceivedFirmwarePacket.SetValue(0);
            Values.TotalTimeSpentInPaging.SetValue(0);
            Values.TotalTimeSpentInDeepSleep.SetValue(0);

            Values.GsmStatusComTestDetailResult.SetValue(0xD0);

            var pp4NetworkFlags = new UniTSPP4NetworkStatusModeFlags();
            pp4NetworkFlags.SetFlag(UniTSPP4NetworkStatusMode.CommunicationTimeout, true);
            pp4NetworkFlags.SetFlag(UniTSPP4NetworkStatusMode.LocalCommunication, true);
            pp4NetworkFlags.SetFlag(UniTSPP4NetworkStatusMode.NetworkAttachError, false);
            pp4NetworkFlags.SetFlag(UniTSPP4NetworkStatusMode.Orphan, true);
            pp4NetworkFlags.SetFlag(UniTSPP4NetworkStatusMode.RfMode, true);
            pp4NetworkFlags.SetFlag(UniTSPP4NetworkStatusMode.SacConnection, true);
            //S02 Strategy (Orphan)...
            pp4NetworkFlags.SetFlag(UniTSPP4NetworkStatusMode.StrategyBit4, true);
            pp4NetworkFlags.SetFlag(UniTSPP4NetworkStatusMode.StrategyBit5, false);

            Values.PP4NetworkStatus.SetValue(pp4NetworkFlags);

            Values.LteEcl.SetValue(10);
            Values.LteQualityOfService.SetValue(new LTEQualityOfService(new object[] { (byte)0x01, (byte)0x00, (byte)0x01, (byte)0x40 }));

            Values.SacCommunicationTestWithCommunicationParameterManualDelay.SetValue(10);
            Values.SacCommunicationTestWithCommunicationParameterManualPushIndex.SetValue(2);
        }

        private void InitializeHistoricalDataDownloads()
        {
            Values.IsMetrologicalLogToBeDownloaded.SetValue(true);
            Values.IsEventLogToBeDownloaded.SetValue(true);
            Values.IsDailyLoadProfileToBeDownloaded.SetValue(true);
            Values.IsTraceHourPressureToBeDownloaded.SetValue(true);
            Values.IsTraceHourTempToBeDownloaded.SetValue(true);
            Values.IsTraceHourNonConvertedFlowToBeDownloaded.SetValue(true);
            Values.IsTraceHourConvertedFlowToBeDownloaded.SetValue(true);
            Values.IsEnrolledListToBeDownloaded.SetValue(true);
            Values.IsNotEnrolledListToBeDownloaded.SetValue(true);
            Values.IsWhiteListToBeDownloaded.SetValue(true);
            Values.IsBlackListToBeDownloaded.SetValue(true);

            AssignDemoCaptureObjects(Values);
        }

        private void AssignDemoCaptureObjects(IDeviceValues deviceValues)
        {
            object[] metrologicalEventLogBookCaptureObjectrawValues = { DateTime.Now.AddHours(1).ToUnixSeconds(), (byte)189, (ushort)1 };
            object[] metrologicalEventLogBookCaptureObjectraw1Values = { DateTime.Now.AddMinutes(40).ToUnixSeconds(), (byte)199, (ushort)1 };
            object[] metrologicalEventLogBookCaptureObjectraw2Values = { DateTime.Now.AddMinutes(80).ToUnixSeconds(), (byte)201, (ushort)1 };
            object[] metrologicalEventLogBookCaptureObjectraw3Values = { DateTime.Now.AddMinutes(40).ToUnixSeconds(), (byte)111, (ushort)1 };
            object[] metrologicalEventLogBookCaptureObjectraw4Values = { DateTime.Now.AddMinutes(60).ToUnixSeconds(), (byte)222, (ushort)190 };
            object[] metrologicalEventLogBookCaptureObjectraw5Values = { DateTime.Now.AddMinutes(120).ToUnixSeconds(), (byte)231, (ushort)189 };

            DateTime dtForDemo = DateTime.Now.AddMinutes(-11);
            object[] eventLogBookCaptureObjectrawValues = { dtForDemo.ToUnixSeconds(), (ushort)82, (byte)1 };
            object[] eventLogBookCaptureObjectraw2Values = { dtForDemo.AddMinutes(1).ToUnixSeconds(), (ushort)3, (byte)26 };
            object[] eventLogBookCaptureObjectraw3Values = { dtForDemo.AddMinutes(2).ToUnixSeconds(), (ushort)7, (byte)2 };
            object[] eventLogBookCaptureObjectraw4Values = { dtForDemo.AddMinutes(3).ToUnixSeconds(), (ushort)44, (byte)10 };
            object[] eventLogBookCaptureObjectraw5Values = { dtForDemo.AddMinutes(4).ToUnixSeconds(), (ushort)21, (byte)2 };
            object[] eventLogBookCaptureObjectraw6Values = { dtForDemo.AddMinutes(5).ToUnixSeconds(), (ushort)12, (byte)203 };
            object[] eventLogBookCaptureObjectraw7Values = { dtForDemo.AddMinutes(6).ToUnixSeconds(), (ushort)24, (byte)181 };
            object[] eventLogBookCaptureObjectraw8Values = { dtForDemo.AddMinutes(7).ToUnixSeconds(), (ushort)52, (byte)204 };
            object[] eventLogBookCaptureObjectraw9Values = { dtForDemo.AddMinutes(8).ToUnixSeconds(), (ushort)72, (byte)201 };
            object[] eventLogBookCaptureObjectraw10Values = { dtForDemo.AddMinutes(9).ToUnixSeconds(), (ushort)62, (byte)190 };
            object[] eventLogBookCaptureObjectraw11Values = { dtForDemo.AddMinutes(10).ToUnixSeconds(), (ushort)72, (byte)10 };

            object[] dailyLoadProfileCaptureObjectsrawValues = { DateTime.Now.AddMinutes(1).ToUnixSeconds(), (byte)12, (uint)10, (uint)40 };
            object[] dailyLoadProfileCaptureObjectsraw2Values = { DateTime.Now.AddMinutes(2).ToUnixSeconds(), (byte)12, (uint)4, (uint)100 };
            object[] dailyLoadProfileCaptureObjectsraw3Values = { DateTime.Now.AddMinutes(40).ToUnixSeconds(), (byte)12, (uint)6, (uint)140 };

            List<DLMSDailyLoadProfileCaptureObjects> dailyLoadProfileCaptureObject = new List<DLMSDailyLoadProfileCaptureObjects>
            {
                new DLMSDailyLoadProfileCaptureObjects(dailyLoadProfileCaptureObjectsrawValues),
                new DLMSDailyLoadProfileCaptureObjects(dailyLoadProfileCaptureObjectsraw2Values),
                new DLMSDailyLoadProfileCaptureObjects(dailyLoadProfileCaptureObjectsraw3Values)
            };
            deviceValues.DailyLoadProfileCaptureObjects.Value = new List<DailyLoadProfileCaptureObjects>();

            if (deviceValues.IsDailyLoadProfileToBeDownloaded.Value)
            {
                deviceValues.DailyLoadProfileCaptureObjects.Value.AddRange(dailyLoadProfileCaptureObject);
                deviceValues.DailyLoadProfileCount.SetValue((uint)dailyLoadProfileCaptureObject.Count);
            }

            List<DLMSMetrologicalEventLogBookCaptureObject> metrologicalEventLogBookCaptureObjects = new List<DLMSMetrologicalEventLogBookCaptureObject>()
            {
                new DLMSMetrologicalEventLogBookCaptureObject(metrologicalEventLogBookCaptureObjectrawValues),
                new DLMSMetrologicalEventLogBookCaptureObject(metrologicalEventLogBookCaptureObjectraw1Values),
                new DLMSMetrologicalEventLogBookCaptureObject(metrologicalEventLogBookCaptureObjectraw2Values),
                new DLMSMetrologicalEventLogBookCaptureObject(metrologicalEventLogBookCaptureObjectraw3Values),
                new DLMSMetrologicalEventLogBookCaptureObject(metrologicalEventLogBookCaptureObjectraw4Values),
                new DLMSMetrologicalEventLogBookCaptureObject(metrologicalEventLogBookCaptureObjectraw5Values),
            };
            deviceValues.MetrologicalEventLogBookCaptureObjects.Value = new List<MetrologicalEventLogBookCaptureObjects>();

            if (deviceValues.IsMetrologicalLogToBeDownloaded.Value)
            {
                deviceValues.MetrologicalEventLogBookCaptureObjects.Value.AddRange(metrologicalEventLogBookCaptureObjects);
                deviceValues.MetrologicalEventLogBookEntriesInUse.SetValue((uint)metrologicalEventLogBookCaptureObjects.Count);
            }

            List<EventLogBookCaptureObjects> eventLogBookCaptureObjects = new List<EventLogBookCaptureObjects>()
            {
                new DLMSEventLogBookCaptureObjects(eventLogBookCaptureObjectrawValues),
                new DLMSEventLogBookCaptureObjects(eventLogBookCaptureObjectraw2Values),
                new DLMSEventLogBookCaptureObjects(eventLogBookCaptureObjectraw3Values),
                new DLMSEventLogBookCaptureObjects(eventLogBookCaptureObjectraw4Values),
                new DLMSEventLogBookCaptureObjects(eventLogBookCaptureObjectraw5Values),
                new DLMSEventLogBookCaptureObjects(eventLogBookCaptureObjectraw6Values),
                new DLMSEventLogBookCaptureObjects(eventLogBookCaptureObjectraw7Values),
                new DLMSEventLogBookCaptureObjects(eventLogBookCaptureObjectraw8Values),
            };
            deviceValues.EventLogBookCaptureObjects.Value = new List<EventLogBookCaptureObjects>();
            if (deviceValues.IsEventLogToBeDownloaded.Value)
            {
                deviceValues.EventLogBookCaptureObjects.Value.AddRange(eventLogBookCaptureObjects);
                deviceValues.EventLogBookEntriesInUse.SetValue((uint)eventLogBookCaptureObjects.Count);
            }

            object[] notEnrolledDetectedListCaptureObjectsRawValues = { dtForDemo.AddHours(2).AddMinutes(20).ToUnixSeconds(), dtForDemo.AddHours(3).AddMinutes(20).ToUnixSeconds(), new byte[] { 22, 40, 70, 40, 30, 40, 10, 55 } };
            object[] notEnrolledDetectedListCaptureObjects2RawValues = { dtForDemo.AddMinutes(4).ToUnixSeconds(), dtForDemo.AddMinutes(41).ToUnixSeconds(), new byte[] { 15, 63, 8, 5, 30, 40, 52, 4 } };
            object[] notEnrolledDetectedListCaptureObjects3RawValues = { dtForDemo.AddMinutes(1).ToUnixSeconds(), dtForDemo.AddMinutes(71).ToUnixSeconds(), new byte[] { 15, 62, 78, 5, 30, 43, 5, 25 } };
            object[] notEnrolledDetectedListCaptureObjects4RawValues = { dtForDemo.AddMinutes(6).ToUnixSeconds(), dtForDemo.AddMinutes(8).ToUnixSeconds(), new byte[] { 15, 60, 37, 39, 30, 43, 7, 8 } };
            object[] notEnrolledDetectedListCaptureObjects5RawValues = { dtForDemo.AddMinutes(1).ToUnixSeconds(), dtForDemo.AddMinutes(6).ToUnixSeconds(), new byte[] { 15, 24, 56, 39, 30, 43, 52, 25 } };

            List<EnrollingCaptureObjects> notEnrolledDetectedListCaptureObjects = new List<EnrollingCaptureObjects>
            {
                new DLMSDemoEnrollingCaptureObjects(notEnrolledDetectedListCaptureObjectsRawValues),
                new DLMSDemoEnrollingCaptureObjects(notEnrolledDetectedListCaptureObjects2RawValues),
                new DLMSDemoEnrollingCaptureObjects(notEnrolledDetectedListCaptureObjects3RawValues),
                new DLMSDemoEnrollingCaptureObjects(notEnrolledDetectedListCaptureObjects4RawValues),
                new DLMSDemoEnrollingCaptureObjects(notEnrolledDetectedListCaptureObjects5RawValues),
            };

            deviceValues.NotEnrolledDetectedListCaptureObjects.Value = new List<EnrollingCaptureObjects>();
            if (deviceValues.IsNotEnrolledListToBeDownloaded.Value)
            {
                deviceValues.NotEnrolledDetectedListCaptureObjects.Value.AddRange(notEnrolledDetectedListCaptureObjects);
                deviceValues.NotEnrolledDetectedListEntriesCount.SetValue((uint)notEnrolledDetectedListCaptureObjects.Count);
            }

            object[] enrolledDetectedListCaptureObjectsRawValues = { dtForDemo.AddMinutes(1).ToUnixSeconds(), dtForDemo.AddMinutes(1).ToUnixSeconds(), new byte[] { 22, 40, 70, 40, 30, 40, 10, 55 } };
            object[] enrolledDetectedListCaptureObjectsRaw2Values = { dtForDemo.AddMinutes(20).ToUnixSeconds(), dtForDemo.AddMinutes(30).ToUnixSeconds(), new byte[] { 15, 63, 10, 30, 30, 40, 56, 25 } };

            List<EnrollingCaptureObjects> enrolledDetectedListCaptureObjects = new List<EnrollingCaptureObjects>
            {
                new DLMSDemoEnrollingCaptureObjects(enrolledDetectedListCaptureObjectsRawValues),
                new DLMSDemoEnrollingCaptureObjects(enrolledDetectedListCaptureObjectsRaw2Values),
            };

            deviceValues.EnrolledDetectedListCaptureObjects.Value = new List<EnrollingCaptureObjects>();
            if (deviceValues.IsEnrolledListToBeDownloaded.Value)
            {
                deviceValues.EnrolledDetectedListCaptureObjects.Value.AddRange(enrolledDetectedListCaptureObjects);
                deviceValues.EnrolledDetectedListEntriesCount.SetValue((uint)enrolledDetectedListCaptureObjects.Count);
            }

            object[] whiteListCaptureObjectsRawValues = { dtForDemo.AddMinutes(200).ToUnixSeconds(), dtForDemo.AddMinutes(1).ToUnixSeconds(), new byte[] { 10, 20, 10, 20, 30, 40, 10, 55 } };
            object[] whiteListCaptureObjectsRaw2Values = { dtForDemo.AddMinutes(300).ToUnixSeconds(), dtForDemo.AddMinutes(25).ToUnixSeconds(), new byte[] { 10, 20, 10, 20, 30, 40, 10, 55 } };

            List<EnrollingCaptureObjects> whiteListCaptureObjects = new List<EnrollingCaptureObjects>
            {
                new DLMSDemoEnrollingCaptureObjects(whiteListCaptureObjectsRawValues),
                new DLMSDemoEnrollingCaptureObjects(whiteListCaptureObjectsRaw2Values),
            };

            deviceValues.WhiteListCaptureObjects.Value = new List<EnrollingCaptureObjects>();
            if (deviceValues.IsWhiteListToBeDownloaded.Value)
            {
                deviceValues.WhiteListCaptureObjects.Value.AddRange(whiteListCaptureObjects);
                deviceValues.WhiteListEntriesCount.SetValue((uint)whiteListCaptureObjects.Count);
            }

            object[] blackListCaptureObjectsRawValues = { dtForDemo.AddMinutes(3000).ToUnixSeconds(), dtForDemo.AddMinutes(129).ToUnixSeconds(), new byte[] { 10, 20, 10, 20, 30, 40, 10, 55 } };

            List<EnrollingCaptureObjects> blackListCaptureObjects = new List<EnrollingCaptureObjects>
            {
                new DLMSDemoEnrollingCaptureObjects(blackListCaptureObjectsRawValues),
            };

            deviceValues.BlackListCaptureObjects.Value = new List<EnrollingCaptureObjects>();
            if (deviceValues.IsBlackListToBeDownloaded.Value)
            {
                deviceValues.BlackListCaptureObjects.Value.AddRange(blackListCaptureObjects);
                deviceValues.BlackListEntriesCount.SetValue((uint)blackListCaptureObjects.Count);
            }
        }

        private void AssignDemoFirmware()
        {
            if (Values.Model.CommProfile.Value == CommunicationProfile.NBIoT)
            {
                var metrological = "302";
                var nonMetrological = "1004";
                Values.MetrologicalFirmwareVersion.SetValue(metrological);
                Values.NonMetrologicalFirmwareVersion.SetValue(nonMetrological);
            }
            else
            {
                Values.MetrologicalFirmwareVersion.SetValue("MetrologicalFirmwareVersion");
                Values.NonMetrologicalFirmwareVersion.SetValue("NonMetrologicalFirmwareVersion");
            }
        }

        private void AssignDemoCurrentDiagnostics()
        {
            CurrentDiagnosticsFlags currentdiagnosticsFlags = new CurrentDiagnosticsFlags();

            currentdiagnosticsFlags.SetFlag(CurrentDiagnosticsValues.BatteryLevelLessThan10Percent, true);
            currentdiagnosticsFlags.SetFlag(CurrentDiagnosticsValues.BatteryLevelCritical, true);
            currentdiagnosticsFlags.SetFlag(CurrentDiagnosticsValues.SocketOpeningError, true);
            currentdiagnosticsFlags.SetFlag(CurrentDiagnosticsValues.SIMCardLock, true);
            currentdiagnosticsFlags.SetFlag(CurrentDiagnosticsValues.IncorrectPIN, true);
            currentdiagnosticsFlags.SetFlag(CurrentDiagnosticsValues.NetworkNotFound, true);
            currentdiagnosticsFlags.SetFlag(CurrentDiagnosticsValues.ClockSynchronizationFailed, true);
            currentdiagnosticsFlags.SetFlag(CurrentDiagnosticsValues.EventLogComplete, true);
            currentdiagnosticsFlags.SetFlag(CurrentDiagnosticsValues.EventLogEqualOrMoreThan90Percent, true);

            Values.CurrentDiagnostics.SetValue(currentdiagnosticsFlags);

            CurrentDiagnosticsFlags modemDiagnosticsFlags = new CurrentDiagnosticsFlags();
            modemDiagnosticsFlags.SetFlag(CurrentDiagnosticsValues.NetworkNotFound, true);
            modemDiagnosticsFlags.SetFlag(CurrentDiagnosticsValues.SIMCardLock, true);
            modemDiagnosticsFlags.SetFlag(CurrentDiagnosticsValues.IncorrectPIN, true);
            modemDiagnosticsFlags.SetFlag(CurrentDiagnosticsValues.ModemClockSynchronizationFailed, true);
            modemDiagnosticsFlags.SetFlag(CurrentDiagnosticsValues.EventLogComplete, true);
            modemDiagnosticsFlags.SetFlag(CurrentDiagnosticsValues.EventLogEqualOrMoreThan90Percent, true);
            modemDiagnosticsFlags.SetFlag(CurrentDiagnosticsValues.FCFWCRCError, true);
            modemDiagnosticsFlags.SetFlag(CurrentDiagnosticsValues.FCParametersCRCError, true);
            modemDiagnosticsFlags.SetFlag(CurrentDiagnosticsValues.ParamLogFull, true);
            modemDiagnosticsFlags.SetFlag(CurrentDiagnosticsValues.ParamLog90Percent, true);
            modemDiagnosticsFlags.SetFlag(CurrentDiagnosticsValues.DatabaseCorrupt, true);
            modemDiagnosticsFlags.SetFlag(CurrentDiagnosticsValues.IncorrectRemoteIP, true);
            modemDiagnosticsFlags.SetFlag(CurrentDiagnosticsValues.GSMGPRSRegistrationFailure, true);
            modemDiagnosticsFlags.SetFlag(CurrentDiagnosticsValues.IncorrectRemotePort, true);
            modemDiagnosticsFlags.SetFlag(CurrentDiagnosticsValues.NoRegistration, true);
            modemDiagnosticsFlags.SetFlag(CurrentDiagnosticsValues.OtherSIMCardError, true);
            modemDiagnosticsFlags.SetFlag(CurrentDiagnosticsValues.IncorrectPassword, true);
            modemDiagnosticsFlags.SetFlag(CurrentDiagnosticsValues.CCMBTimeSyncError, true);
            modemDiagnosticsFlags.SetFlag(CurrentDiagnosticsValues.OtherNetworkFailures, true);
            modemDiagnosticsFlags.SetFlag(CurrentDiagnosticsValues.NetworkNoConnection, true);
            modemDiagnosticsFlags.SetFlag(CurrentDiagnosticsValues.BlinkaAuthenticationFailure, true);
            modemDiagnosticsFlags.SetFlag(CurrentDiagnosticsValues.BlinkaError, true);
            modemDiagnosticsFlags.SetFlag(CurrentDiagnosticsValues.ExternalMemoryError, true);
            modemDiagnosticsFlags.SetFlag(CurrentDiagnosticsValues.SelfCheckWDT, true);
            modemDiagnosticsFlags.SetFlag(CurrentDiagnosticsValues.StackError, true);
            modemDiagnosticsFlags.SetFlag(CurrentDiagnosticsValues.NoExternalPower, true);
            modemDiagnosticsFlags.SetFlag(CurrentDiagnosticsValues.AccessRightsSyncError, true);
            modemDiagnosticsFlags.SetFlag(CurrentDiagnosticsValues.PasswordSyncError, true);

            Values.ModemCurrentDiagnostics.SetValue(modemDiagnosticsFlags);
        }

        public class DLMSDemoEnrollingCaptureObjects : EnrollingCaptureObjects
        {
            public DLMSDemoEnrollingCaptureObjects(object[] rawValues)
                : base(rawValues)
            {
            }

            protected override void OnAcquireRawValues()
            {
                uint seconds;

                seconds = (uint)RawValues[0];
                LastDetectedUnixTime = seconds.UnixSecondsToUtcTime();

                seconds = (uint)RawValues[1];
                FirstDetectedUnixTime = seconds.UnixSecondsToUtcTime();

                PeerLdn = DLMSSystemTitle.ToLDN((byte[])RawValues[2]);
            }
        }

        public override void AcknowledgeReading(IDeviceValues valuesForReading)
        {
            Values.Model.GetValuesFrom(valuesForReading.Model);

            SetupIdentityValues(valuesForReading.Model.Name);

            valuesForReading.MeteringPointID.SetValue(Values.MeteringPointID.Value, Values.MeteringPointID.ValueException);
            valuesForReading.SerialNumber.SetValue(Values.SerialNumber.Value, Values.SerialNumber.ValueException);

            AssignDemoFirmware();

            valuesForReading.Battery0.SetValue(Values.Battery0.Value, Values.Battery0.ValueException);
            valuesForReading.Battery1.SetValue(Values.Battery1.Value, Values.Battery1.ValueException);
            valuesForReading.BatteryChangeSettings.SetValue(Values.BatteryChangeSettings.Value, Values.BatteryChangeSettings.ValueException);

            valuesForReading.Client1.SetValue(Values.Client1.Value, Values.Client1.ValueException);
            valuesForReading.Client2.SetValue(Values.Client2.Value, Values.Client2.ValueException);
            valuesForReading.CurrentDiagnostics.SetValue(Values.CurrentDiagnostics.Value, Values.CurrentDiagnostics.ValueException);
            valuesForReading.ModemCurrentDiagnostics.SetValue(Values.ModemCurrentDiagnostics.Value, Values.ModemCurrentDiagnostics.ValueException);

            valuesForReading.Disco.SetValue(Values.Disco.Value, Values.Disco.ValueException);
            valuesForReading.MetrologicalFirmwareVersion.SetValue(Values.MetrologicalFirmwareVersion.Value, Values.MetrologicalFirmwareVersion.ValueException);
            valuesForReading.NonMetrologicalFirmwareVersion.SetValue(Values.NonMetrologicalFirmwareVersion.Value, Values.NonMetrologicalFirmwareVersion.ValueException);
            valuesForReading.LocalTime.SetValue(Values.LocalTime.Value, Values.LocalTime.ValueException);
            valuesForReading.Status.SetValue(Values.Status.Value, Values.Status.ValueException);
            valuesForReading.IMFrameCounter.SetValue(Values.IMFrameCounter.Value, Values.IMFrameCounter.ValueException);
            valuesForReading.TimeZone.SetValue(Values.TimeZone.Value, Values.TimeZone.ValueException);
            valuesForReading.DaylightSavingsEnabled.SetValue(Values.DaylightSavingsEnabled.Value, Values.DaylightSavingsEnabled.ValueException);

            valuesForReading.VB.SetValue(Values.VB.Value, Values.VB.ValueException);
            valuesForReading.VE.SetValue(Values.VE.Value, Values.VE.ValueException);
            valuesForReading.VM.SetValue(Values.VM.Value, Values.VM.ValueException);

            valuesForReading.ActiveEnergyImport.SetValue(Values.ActiveEnergyImport.Value, Values.ActiveEnergyImport.ValueException);
            valuesForReading.ActiveEnergyExport.SetValue(Values.ActiveEnergyExport.Value, Values.ActiveEnergyExport.ValueException);
            valuesForReading.ReactiveEnergyQI.SetValue(Values.ReactiveEnergyQI.Value, Values.ReactiveEnergyQI.ValueException);
            valuesForReading.ReactiveEnergyQII.SetValue(Values.ReactiveEnergyQII.Value, Values.ReactiveEnergyQII.ValueException);
            valuesForReading.ReactiveEnergyQIII.SetValue(Values.ReactiveEnergyQIII.Value, Values.ReactiveEnergyQIII.ValueException);
            valuesForReading.ReactiveEnergyQIV.SetValue(Values.ReactiveEnergyQIV.Value, Values.ReactiveEnergyQIV.ValueException);
            valuesForReading.MaximumDemandActivePowerImport.SetValue(Values.MaximumDemandActivePowerImport.Value, Values.MaximumDemandActivePowerImport.ValueException);
            valuesForReading.MaximumDemandActivePowerExport.SetValue(Values.MaximumDemandActivePowerExport.Value, Values.MaximumDemandActivePowerExport.ValueException);
            valuesForReading.InstantaneousActivePowerExport.SetValue(Values.InstantaneousActivePowerExport.Value, Values.InstantaneousActivePowerExport.ValueException);
            valuesForReading.InstantaneousActivePowerImport.SetValue(Values.InstantaneousActivePowerImport.Value, Values.InstantaneousActivePowerImport.ValueException);

            valuesForReading.StandardEventLogEntriesCount.SetValue(Values.StandardEventLogEntriesCount.Value, Values.StandardEventLogEntriesCount.ValueException);
            valuesForReading.StandardEventsSearchResult.SetValue(Values.StandardEventsSearchResult.Value, Values.StandardEventsSearchResult.ValueException);
            valuesForReading.PowerContractEventEntriesCount.SetValue(Values.PowerContractEventEntriesCount.Value, Values.PowerContractEventEntriesCount.ValueException);
            valuesForReading.PowerContractEventsSearchResult.SetValue(Values.PowerContractEventsSearchResult.Value, Values.PowerContractEventsSearchResult.ValueException);
            valuesForReading.FirmwareEventEntriesCount.SetValue(Values.FirmwareEventEntriesCount.Value, Values.FirmwareEventEntriesCount.ValueException);
            valuesForReading.FirmwareEventsSearchResult.SetValue(Values.FirmwareEventsSearchResult.Value, Values.FirmwareEventsSearchResult.ValueException);
            valuesForReading.SynchronizationEventEntriesCount.SetValue(Values.SynchronizationEventEntriesCount.Value, Values.SynchronizationEventEntriesCount.ValueException);
            valuesForReading.SynchronizationEventsSearchResult.SetValue(Values.SynchronizationEventsSearchResult.Value, Values.SynchronizationEventsSearchResult.ValueException);
            valuesForReading.ConfigurationEventEntriesCount.SetValue(Values.ConfigurationEventEntriesCount.Value, Values.ConfigurationEventEntriesCount.ValueException);
            valuesForReading.ConfigurationEventsSearchResult.SetValue(Values.ConfigurationEventsSearchResult.Value, Values.ConfigurationEventsSearchResult.ValueException);
            valuesForReading.DisconnectControlEventEntriesCount.SetValue(Values.DisconnectControlEventEntriesCount.Value, Values.DisconnectControlEventEntriesCount.ValueException);
            valuesForReading.DisconnectControlEventsSearchResult.SetValue(Values.DisconnectControlEventsSearchResult.Value, Values.DisconnectControlEventsSearchResult.ValueException);
            valuesForReading.PowerQualityEventEntriesCount.SetValue(Values.PowerQualityEventEntriesCount.Value, Values.PowerQualityEventEntriesCount.ValueException);
            valuesForReading.PowerQualityEventsSearchResult.SetValue(Values.PowerQualityEventsSearchResult.Value, Values.PowerQualityEventsSearchResult.ValueException);
            valuesForReading.FinishedPowerEventQualityEntriesCount.SetValue(Values.FinishedPowerEventQualityEntriesCount.Value, Values.FinishedPowerEventQualityEntriesCount.ValueException);
            valuesForReading.FinishedPowerQualityEventsSearchResult.SetValue(Values.FinishedPowerQualityEventsSearchResult.Value, Values.FinishedPowerQualityEventsSearchResult.ValueException);
            valuesForReading.FraudDetectionEventEntriesCount.SetValue(Values.FraudDetectionEventEntriesCount.Value, Values.FraudDetectionEventEntriesCount.ValueException);
            valuesForReading.FraudDetectionEventsSearchResult.SetValue(Values.FraudDetectionEventsSearchResult.Value, Values.FraudDetectionEventsSearchResult.ValueException);

            valuesForReading.DailyLoadProfileCount.SetValue(Values.DailyLoadProfileCount.Value, Values.DailyLoadProfileCount.ValueException);
            valuesForReading.DailyEnergySamples.SetValue(Values.DailyEnergySamples.Value, Values.DailyEnergySamples.ValueException);

            valuesForReading.DemandManagementEventEntriesCount.SetValue(Values.DemandManagementEventEntriesCount.Value, Values.DemandManagementEventEntriesCount.ValueException);
            valuesForReading.DemandManagementEventsSearchResult.SetValue(Values.DemandManagementEventsSearchResult.Value, Values.DemandManagementEventsSearchResult.ValueException);
            valuesForReading.CommonEventEntriesCount.SetValue(Values.CommonEventEntriesCount.Value, Values.CommonEventEntriesCount.ValueException);
            valuesForReading.CommonEventsSearchResult.SetValue(Values.CommonEventsSearchResult.Value, Values.CommonEventsSearchResult.ValueException);

            valuesForReading.StartOfConventionalGasDay.SetValue(Values.StartOfConventionalGasDay.Value, Values.StartOfConventionalGasDay.ValueException);

            valuesForReading.ValveOutputState.SetValue(Values.ValveOutputState.Value, Values.ValveOutputState.ValueException);
            valuesForReading.ValveControlState.SetValue(Values.ValveControlState.Value, Values.ValveControlState.ValueException);
            valuesForReading.ValveClosedDueToCommunicationAbsenceForFewDays.SetValue(Values.ValveClosedDueToCommunicationAbsenceForFewDays.Value, Values.ValveClosedDueToCommunicationAbsenceForFewDays.ValueException);
            valuesForReading.ValveClosedDueToFewTamperingAttempts.SetValue(Values.ValveClosedDueToFewTamperingAttempts.Value, Values.ValveClosedDueToFewTamperingAttempts.ValueException);
            valuesForReading.ValveClosedDueToBatteryLevelBelowDefinedValue.SetValue(Values.ValveClosedDueToBatteryLevelBelowDefinedValue.Value, Values.ValveClosedDueToBatteryLevelBelowDefinedValue.ValueException);
            valuesForReading.ValveClosedDueToUnauthorizedBatteryChange.SetValue(Values.ValveClosedDueToUnauthorizedBatteryChange.Value, Values.ValveClosedDueToUnauthorizedBatteryChange.ValueException);
            valuesForReading.ValveClosedDueToBatteryChangeTimeExceededMaximumLimit.SetValue(Values.ValveClosedDueToBatteryChangeTimeExceededMaximumLimit.Value, Values.ValveClosedDueToBatteryChangeTimeExceededMaximumLimit.ValueException);
            valuesForReading.ValveClosedDueToMeasuringSystemFault.SetValue(Values.ValveClosedDueToMeasuringSystemFault.Value, Values.ValveClosedDueToMeasuringSystemFault.ValueException);
            valuesForReading.ValveClosedDueToRemoteOrLocalCommand.SetValue(Values.ValveClosedDueToRemoteOrLocalCommand.Value, Values.ValveClosedDueToRemoteOrLocalCommand.ValueException);

            valuesForReading.ValveMustBeClosedWhenCommAbsenceForAConfigurableTime.SetValue(Values.ValveMustBeClosedWhenCommAbsenceForAConfigurableTime.Value, Values.ValveMustBeClosedWhenCommAbsenceForAConfigurableTime.ValueException);
            valuesForReading.ValveNumberOfDaysWithoutCommsThreshold.SetValue(Values.ValveNumberOfDaysWithoutCommsThreshold.Value, Values.ValveNumberOfDaysWithoutCommsThreshold.ValueException);
            valuesForReading.ValveMustBeClosedWhenTamperingAttemptsAboveThreshold.SetValue(Values.ValveMustBeClosedWhenTamperingAttemptsAboveThreshold.Value, Values.ValveMustBeClosedWhenTamperingAttemptsAboveThreshold.ValueException);
            valuesForReading.ValveTamperingAttemptsThreshold.SetValue(Values.ValveTamperingAttemptsThreshold.Value, Values.ValveTamperingAttemptsThreshold.ValueException);
            valuesForReading.ValveMustBeClosedWhenCriticalBatteryLevel.SetValue(Values.ValveMustBeClosedWhenCriticalBatteryLevel.Value, Values.ValveMustBeClosedWhenCriticalBatteryLevel.ValueException);
            valuesForReading.ValveMustBeClosedWhenUnauthorizedBatteryChange.SetValue(Values.ValveMustBeClosedWhenUnauthorizedBatteryChange.Value, Values.ValveMustBeClosedWhenUnauthorizedBatteryChange.ValueException);
            valuesForReading.ValveMustBeClosedWhenTooLongBatteryChange.SetValue(Values.ValveMustBeClosedWhenTooLongBatteryChange.Value, Values.ValveMustBeClosedWhenTooLongBatteryChange.ValueException);
            valuesForReading.ValveMustBeClosedWhenMeasuringSystemFault.SetValue(Values.ValveMustBeClosedWhenMeasuringSystemFault.Value, Values.ValveMustBeClosedWhenMeasuringSystemFault.ValueException);
            valuesForReading.ValveCannotBeClosedOnSpecialDays.SetValue(Values.ValveCannotBeClosedOnSpecialDays.Value, Values.ValveCannotBeClosedOnSpecialDays.ValueException);
            valuesForReading.ValvePINNeededForOpening.SetValue(Values.ValvePINNeededForOpening.Value, Values.ValvePINNeededForOpening.ValueException);
            valuesForReading.ValveEnablePin.SetValue(Values.ValveEnablePin.Value, Values.ValveEnablePin.ValueException);
            valuesForReading.ValveMandatoryTestOnLossInOpening.SetValue(Values.ValveMandatoryTestOnLossInOpening.Value, Values.ValveMandatoryTestOnLossInOpening.ValueException);

            valuesForReading.ValveMustBeClosedWhenTamperingEvent.SetValue(Values.ValveMustBeClosedWhenTamperingEvent.Value, Values.ValveMustBeClosedWhenTamperingEvent.ValueException);
            valuesForReading.ValveMustBeClosedWhenOverflowEvent.SetValue(Values.ValveMustBeClosedWhenOverflowEvent.Value, Values.ValveMustBeClosedWhenOverflowEvent.ValueException);
            valuesForReading.ValveMustBeClosedWhenBackflowEvent.SetValue(Values.ValveMustBeClosedWhenBackflowEvent.Value, Values.ValveMustBeClosedWhenBackflowEvent.ValueException);
            valuesForReading.ValveMustBeClosedWhenBatteryLowEvent.SetValue(Values.ValveMustBeClosedWhenBatteryLowEvent.Value, Values.ValveMustBeClosedWhenBatteryLowEvent.ValueException);

            valuesForReading.LeakageTestDuration.SetValue(Values.LeakageTestDuration.Value, Values.LeakageTestDuration.ValueException);
            valuesForReading.LeakageGasFlow.SetValue(Values.LeakageGasFlow.Value, Values.LeakageGasFlow.ValueException);

            valuesForReading.SACCommunicationEnabled.SetValue(Values.SACCommunicationEnabled.Value, Values.SACCommunicationEnabled.ValueException);
            valuesForReading.PushFrequency1.SetValue(Values.PushFrequency1.Value, Values.PushFrequency1.ValueException);
            valuesForReading.PushFrequency2.SetValue(Values.PushFrequency2.Value, Values.PushFrequency2.ValueException);
            valuesForReading.Janz.RawGRPSParameters.SetValue(Values.Janz.RawGRPSParameters.Value, Values.Janz.RawGRPSParameters.ValueException);
            valuesForReading.AwakeningTime1.SetValue(Values.AwakeningTime1.Value, Values.AwakeningTime1.ValueException);
            valuesForReading.AwakeningTime2.SetValue(Values.AwakeningTime2.Value, Values.AwakeningTime2.ValueException);
            valuesForReading.AwakeningTime3.SetValue(Values.AwakeningTime3.Value, Values.AwakeningTime3.ValueException);
            valuesForReading.AwakeningTime4.SetValue(Values.AwakeningTime4.Value, Values.AwakeningTime4.ValueException);
            valuesForReading.AwakeningTime5.SetValue(Values.AwakeningTime5.Value, Values.AwakeningTime5.ValueException);
            valuesForReading.WakeUpDurationMinutes.SetValue(Values.WakeUpDurationMinutes.Value, Values.WakeUpDurationMinutes.ValueException);
            valuesForReading.PM1RandomAwakeningTime.SetValue(Values.PM1RandomAwakeningTime.Value, Values.PM1RandomAwakeningTime.ValueException);

            valuesForReading.IPAddress.SetValue(Values.IPAddress.Value, Values.IPAddress.ValueException);
            valuesForReading.Port.SetValue(Values.Port.Value, Values.Port.ValueException);

            valuesForReading.Apn.SetValue(Values.Apn.Value, Values.Apn.ValueException);
            valuesForReading.Username.SetValue(Values.Username.Value, Values.Username.ValueException);
            valuesForReading.Password.SetValue(Values.Password.Value, Values.Password.ValueException);

            valuesForReading.SimPin.SetValue(Values.SimPin.Value, Values.SimPin.ValueException);

            valuesForReading.PP3CellInfo.SetValue(Values.PP3CellInfo.Value, Values.PP3CellInfo.ValueException);
            valuesForReading.IMSetupPermissions.SetValue(Values.IMSetupPermissions.Value, Values.IMSetupPermissions.ValueException);
            valuesForReading.MGFrameCounter.SetValue(Values.MGFrameCounter.Value, Values.MGFrameCounter.ValueException);

            valuesForReading.PhysicalChannelInformationPlan.SetValue(Values.PhysicalChannelInformationPlan.Value, Values.PhysicalChannelInformationPlan.ValueException);
            valuesForReading.PhysicalChannelInformationPlan2.SetValue(Values.PhysicalChannelInformationPlan2.Value, Values.PhysicalChannelInformationPlan2.ValueException);
            valuesForReading.PhysicalChannelInformationPlan3.SetValue(Values.PhysicalChannelInformationPlan3.Value, Values.PhysicalChannelInformationPlan3.ValueException);
            valuesForReading.PhysicalChannelInformationPlan4.SetValue(Values.PhysicalChannelInformationPlan4.Value, Values.PhysicalChannelInformationPlan4.ValueException);
            valuesForReading.PhysicalChannelInformationPlan5.SetValue(Values.PhysicalChannelInformationPlan5.Value, Values.PhysicalChannelInformationPlan5.ValueException);
            valuesForReading.PhysicalChannelInformationPlan6.SetValue(Values.PhysicalChannelInformationPlan6.Value, Values.PhysicalChannelInformationPlan6.ValueException);

            AcknowledgeReadingHistoricalDataDownloads(valuesForReading);

            valuesForReading.PM1TransmittingERPower.SetValue(Values.PM1TransmittingERPower.Value, Values.PM1TransmittingERPower.ValueException);
            valuesForReading.PM1TransmittingERPower2.SetValue(Values.PM1TransmittingERPower2.Value, Values.PM1TransmittingERPower2.ValueException);
            valuesForReading.PM1TransmittingERPower3.SetValue(Values.PM1TransmittingERPower3.Value, Values.PM1TransmittingERPower3.ValueException);
            valuesForReading.PM1TransmittingERPower4.SetValue(Values.PM1TransmittingERPower4.Value, Values.PM1TransmittingERPower4.ValueException);
            valuesForReading.PM1TransmittingERPower5.SetValue(Values.PM1TransmittingERPower5.Value, Values.PM1TransmittingERPower5.ValueException);
            valuesForReading.PM1TransmittingERPower6.SetValue(Values.PM1TransmittingERPower6.Value, Values.PM1TransmittingERPower6.ValueException);

            valuesForReading.MaxDurationMinutes.SetValue(Values.MaxDurationMinutes.Value, Values.MaxDurationMinutes.ValueException);
            valuesForReading.PM1AffiliationModality.SetValue(Values.PM1AffiliationModality.Value, Values.PM1AffiliationModality.ValueException);
            valuesForReading.PM1NetworkStatus.SetValue(Values.PM1NetworkStatus.Value, Values.PM1NetworkStatus.ValueException);

            valuesForReading.IsDiagnosticsToBeReset.SetValue(Values.IsDiagnosticsToBeReset.Value);
            valuesForReading.IsMetrologicalLogToBeReset.SetValue(Values.IsMetrologicalLogToBeReset.Value);
            valuesForReading.IsEventLogToBeReset.SetValue(Values.IsEventLogToBeReset.Value);
            valuesForReading.IsNotEnrolledListToBeReset.SetValue(Values.IsNotEnrolledListToBeReset.Value);
            valuesForReading.IsEnrolledListToBeReset.SetValue(Values.IsEnrolledListToBeReset.Value);
            valuesForReading.IsWhiteListToBeReset.SetValue(Values.IsWhiteListToBeReset.Value);

            valuesForReading.FirmwareUpdateModality.SetValue(Values.FirmwareUpdateModality.Value);
            valuesForReading.FirmwareInitiatePreProtectedMessages.SetValue(Values.FirmwareInitiatePreProtectedMessages.Value);
            valuesForReading.FirmwareImagePathFileName.SetValue(Values.FirmwareImagePathFileName.Value);
            valuesForReading.FirmwareOperation.SetValue(Values.FirmwareOperation.Value);
            valuesForReading.FirmwareVersion.SetValue(Values.FirmwareVersion.Value);
            valuesForReading.FirmwareImageKDL.SetValue(Values.FirmwareImageKDL.Value);
            valuesForReading.FirmwareImageHashTag.SetValue(Values.FirmwareImageHashTag.Value);
            valuesForReading.FirmwareKeyC.SetValue(Values.FirmwareImageHashTag.Value);

            valuesForReading.PulseWeightVM.SetValue(Values.PulseWeightVM.Value, Values.PulseWeightVM.ValueException);
            valuesForReading.AssociatedMeterSize.SetValue(Values.AssociatedMeterSize.Value, Values.AssociatedMeterSize.ValueException);
            valuesForReading.CO2CTR.SetValue(Values.CO2CTR.Value, Values.CO2CTR.ValueException);
            valuesForReading.H2CTR.SetValue(Values.H2CTR.Value, Values.H2CTR.ValueException);
            valuesForReading.PCSCTR.SetValue(Values.PCSCTR.Value, Values.PCSCTR.ValueException);
            valuesForReading.DGasCTR.SetValue(Values.DGasCTR.Value, Values.DGasCTR.ValueException);

            valuesForReading.TraceLoadProfilePeriod.SetValue(Values.TraceLoadProfilePeriod.Value, Values.TraceLoadProfilePeriod.ValueException);

            valuesForReading.ModemNetworkStatus.SetValue(Values.ModemNetworkStatus.Value, Values.ModemNetworkStatus.ValueException);

            valuesForReading.InternalIPAddress.SetValue(Values.InternalIPAddress.Value, Values.InternalIPAddress.ValueException);
            valuesForReading.InternalPort.SetValue(Values.InternalPort.Value, Values.InternalPort.ValueException);

            valuesForReading.PushSchedulerSettings1OnClosedValve.GetValuesFrom(Values.PushSchedulerSettings1OnClosedValve);
            valuesForReading.PushSchedulerSettings2OnClosedValve.GetValuesFrom(Values.PushSchedulerSettings2OnClosedValve);
            valuesForReading.PushSchedulerSettings3OnClosedValve.GetValuesFrom(Values.PushSchedulerSettings3OnClosedValve);
            valuesForReading.PushSchedulerSettings4OnClosedValve.GetValuesFrom(Values.PushSchedulerSettings4OnClosedValve);
            valuesForReading.PushSetupRandomisationStartIntervalOnClosedValve.GetValuesFrom(Values.PushSetupRandomisationStartIntervalOnClosedValve);

            valuesForReading.PushSchedulerSettings1OnOpenedValve.GetValuesFrom(Values.PushSchedulerSettings1OnOpenedValve);
            valuesForReading.PushSchedulerSettings2OnOpenedValve.GetValuesFrom(Values.PushSchedulerSettings2OnOpenedValve);
            valuesForReading.PushSchedulerSettings3OnOpenedValve.GetValuesFrom(Values.PushSchedulerSettings3OnOpenedValve);
            valuesForReading.PushSchedulerSettings4OnOpenedValve.GetValuesFrom(Values.PushSchedulerSettings4OnOpenedValve);
            valuesForReading.PushSetupRandomisationStartIntervalOnOpenedValve.GetValuesFrom(Values.PushSetupRandomisationStartIntervalOnOpenedValve);

            valuesForReading.PushSchedulerSettings1OnOrphanState.GetValuesFrom(Values.PushSchedulerSettings1OnOrphanState);
            valuesForReading.PushSchedulerSettings2OnOrphanState.GetValuesFrom(Values.PushSchedulerSettings2OnOrphanState);
            valuesForReading.PushSchedulerSettings3OnOrphanState.GetValuesFrom(Values.PushSchedulerSettings3OnOrphanState);
            valuesForReading.PushSchedulerSettings4OnOrphanState.GetValuesFrom(Values.PushSchedulerSettings4OnOrphanState);
            valuesForReading.PushSetupRandomisationStartIntervalOnOrphanState.GetValuesFrom(Values.PushSetupRandomisationStartIntervalOnOrphanState);

            valuesForReading.NumberOfActivations.GetValuesFrom(Values.NumberOfActivations);
            valuesForReading.TotalTimeOfActivity.GetValuesFrom(Values.TotalTimeOfActivity);
            valuesForReading.NumberOfNetworkRegistrations.GetValuesFrom(Values.NumberOfNetworkRegistrations);
            valuesForReading.TotalTimeSpentInNetworkRegistration.GetValuesFrom(Values.TotalTimeSpentInNetworkRegistration);
            valuesForReading.NumberOfSentBytes.GetValuesFrom(Values.NumberOfSentBytes);
            valuesForReading.NumberOfReceivedBytes.GetValuesFrom(Values.NumberOfReceivedBytes);
            valuesForReading.NumberOfReceivedFirmwarePacket.GetValuesFrom(Values.NumberOfReceivedFirmwarePacket);
            valuesForReading.TotalTimeSpentInPaging.GetValuesFrom(Values.TotalTimeSpentInPaging);
            valuesForReading.TotalTimeSpentInDeepSleep.GetValuesFrom(Values.TotalTimeSpentInDeepSleep);

            valuesForReading.GsmStatusComTestDetailResult.GetValuesFrom(Values.GsmStatusComTestDetailResult);

            valuesForReading.PP4NetworkStatus.GetValuesFrom(Values.PP4NetworkStatus);

            valuesForReading.LteEcl.GetValuesFrom(Values.LteEcl);
            valuesForReading.LteQualityOfService.GetValuesFrom(Values.LteQualityOfService);

            valuesForReading.SacCommunicationTestWithCommunicationParameterManualDelay.GetValuesFrom(Values.SacCommunicationTestWithCommunicationParameterManualDelay);
            valuesForReading.SacCommunicationTestWithCommunicationParameterManualPushIndex.GetValuesFrom(Values.SacCommunicationTestWithCommunicationParameterManualPushIndex);
        }

        private void AcknowledgeReadingHistoricalDataDownloads(IDeviceValues valuesForReading)
        {
            valuesForReading.IsMetrologicalLogToBeDownloaded.SetValue(Values.IsMetrologicalLogToBeDownloaded.Value);
            valuesForReading.IsEventLogToBeDownloaded.SetValue(Values.IsEventLogToBeDownloaded.Value);
            valuesForReading.IsDailyLoadProfileToBeDownloaded.SetValue(Values.IsDailyLoadProfileToBeDownloaded.Value);
            valuesForReading.IsEnrolledListToBeDownloaded.SetValue(Values.IsEnrolledListToBeDownloaded.Value);
            valuesForReading.IsNotEnrolledListToBeDownloaded.SetValue(Values.IsNotEnrolledListToBeDownloaded.Value);
            valuesForReading.IsWhiteListToBeDownloaded.SetValue(Values.IsWhiteListToBeDownloaded.Value);
            valuesForReading.IsTraceHourPressureToBeDownloaded.SetValue(Values.IsTraceHourPressureToBeDownloaded.Value);
            valuesForReading.IsTraceHourTempToBeDownloaded.SetValue(Values.IsTraceHourTempToBeDownloaded.Value);
            valuesForReading.IsTraceHourNonConvertedFlowToBeDownloaded.SetValue(Values.IsTraceHourNonConvertedFlowToBeDownloaded.Value);
            valuesForReading.IsTraceHourConvertedFlowToBeDownloaded.SetValue(Values.IsTraceHourConvertedFlowToBeDownloaded.Value);

            AssignDemoCaptureObjects(valuesForReading);
        }

        public override void AcknowledgeWriting(IDeviceValues valuesForWriting)
        {
            Values.MeteringPointID.SetValue(valuesForWriting.MeteringPointID.Value, valuesForWriting.MeteringPointID.ValueException);
            Values.SerialNumber.SetValue(valuesForWriting.SerialNumber.Value, valuesForWriting.SerialNumber.ValueException);

            Values.Battery0.SetValue(valuesForWriting.Battery0.Value, valuesForWriting.Battery0.ValueException);
            Values.Battery1.SetValue(valuesForWriting.Battery1.Value, valuesForWriting.Battery1.ValueException);
            Values.BatteryChangeSettings.SetValue(valuesForWriting.BatteryChangeSettings.Value, valuesForWriting.BatteryChangeSettings.ValueException);

            Values.Client1.SetValue(valuesForWriting.Client1.Value, valuesForWriting.Client1.ValueException);
            Values.Client2.SetValue(valuesForWriting.Client2.Value, valuesForWriting.Client2.ValueException);
            Values.CurrentDiagnostics.SetValue(valuesForWriting.CurrentDiagnostics.Value, valuesForWriting.CurrentDiagnostics.ValueException);
            Values.ModemCurrentDiagnostics.SetValue(valuesForWriting.ModemCurrentDiagnostics.Value, valuesForWriting.ModemCurrentDiagnostics.ValueException);

            Values.Disco.SetValue(valuesForWriting.Disco.Value, valuesForWriting.Disco.ValueException);
            Values.MetrologicalFirmwareVersion.SetValue(valuesForWriting.MetrologicalFirmwareVersion.Value, valuesForWriting.MetrologicalFirmwareVersion.ValueException);
            Values.NonMetrologicalFirmwareVersion.SetValue(valuesForWriting.NonMetrologicalFirmwareVersion.Value, valuesForWriting.NonMetrologicalFirmwareVersion.ValueException);
            Values.LocalTime.SetValue(valuesForWriting.LocalTime.Value, valuesForWriting.LocalTime.ValueException);
            Values.Status.SetValue(valuesForWriting.Status.Value, valuesForWriting.Status.ValueException);
            Values.IMFrameCounter.SetValue(valuesForWriting.IMFrameCounter.Value, valuesForWriting.IMFrameCounter.ValueException);
            Values.TimeZone.SetValue(valuesForWriting.TimeZone.Value, valuesForWriting.TimeZone.ValueException);
            Values.DaylightSavingsEnabled.SetValue(valuesForWriting.DaylightSavingsEnabled.Value, valuesForWriting.DaylightSavingsEnabled.ValueException);

            Values.VB.SetValue(valuesForWriting.VB.Value, valuesForWriting.VB.ValueException);
            Values.VE.SetValue(valuesForWriting.VE.Value, valuesForWriting.VE.ValueException);
            Values.VM.SetValue(valuesForWriting.VM.Value, valuesForWriting.VM.ValueException);

            Values.ActiveEnergyImport.SetValue(valuesForWriting.ActiveEnergyImport.Value, valuesForWriting.ActiveEnergyImport.ValueException);
            Values.ActiveEnergyExport.SetValue(valuesForWriting.ActiveEnergyExport.Value, valuesForWriting.ActiveEnergyExport.ValueException);
            Values.ReactiveEnergyQI.SetValue(valuesForWriting.ReactiveEnergyQI.Value, valuesForWriting.ReactiveEnergyQI.ValueException);
            Values.ReactiveEnergyQII.SetValue(valuesForWriting.ReactiveEnergyQII.Value, valuesForWriting.ReactiveEnergyQII.ValueException);
            Values.ReactiveEnergyQIII.SetValue(valuesForWriting.ReactiveEnergyQIII.Value, valuesForWriting.ReactiveEnergyQIII.ValueException);
            Values.ReactiveEnergyQIV.SetValue(valuesForWriting.ReactiveEnergyQIV.Value, valuesForWriting.ReactiveEnergyQIV.ValueException);
            Values.MaximumDemandActivePowerImport.SetValue(valuesForWriting.MaximumDemandActivePowerImport.Value, valuesForWriting.MaximumDemandActivePowerImport.ValueException);
            Values.MaximumDemandActivePowerExport.SetValue(valuesForWriting.MaximumDemandActivePowerExport.Value, valuesForWriting.MaximumDemandActivePowerExport.ValueException);

            Values.StandardEventLogEntriesCount.SetValue(valuesForWriting.StandardEventLogEntriesCount.Value, valuesForWriting.StandardEventLogEntriesCount.ValueException);
            Values.StandardEventsSearchResult.SetValue(valuesForWriting.StandardEventsSearchResult.Value, valuesForWriting.StandardEventsSearchResult.ValueException);
            Values.PowerContractEventEntriesCount.SetValue(valuesForWriting.PowerContractEventEntriesCount.Value, valuesForWriting.PowerContractEventEntriesCount.ValueException);
            Values.PowerContractEventsSearchResult.SetValue(valuesForWriting.PowerContractEventsSearchResult.Value, valuesForWriting.PowerContractEventsSearchResult.ValueException);
            Values.FirmwareEventEntriesCount.SetValue(valuesForWriting.FirmwareEventEntriesCount.Value, valuesForWriting.FirmwareEventEntriesCount.ValueException);
            Values.FirmwareEventsSearchResult.SetValue(valuesForWriting.FirmwareEventsSearchResult.Value, valuesForWriting.FirmwareEventsSearchResult.ValueException);
            Values.SynchronizationEventEntriesCount.SetValue(valuesForWriting.SynchronizationEventEntriesCount.Value, valuesForWriting.SynchronizationEventEntriesCount.ValueException);
            Values.SynchronizationEventsSearchResult.SetValue(valuesForWriting.SynchronizationEventsSearchResult.Value, valuesForWriting.SynchronizationEventsSearchResult.ValueException);
            Values.ConfigurationEventEntriesCount.SetValue(valuesForWriting.ConfigurationEventEntriesCount.Value, valuesForWriting.ConfigurationEventEntriesCount.ValueException);
            Values.ConfigurationEventsSearchResult.SetValue(valuesForWriting.ConfigurationEventsSearchResult.Value, valuesForWriting.ConfigurationEventsSearchResult.ValueException);
            Values.DisconnectControlEventEntriesCount.SetValue(valuesForWriting.DisconnectControlEventEntriesCount.Value, valuesForWriting.DisconnectControlEventEntriesCount.ValueException);
            Values.DisconnectControlEventsSearchResult.SetValue(valuesForWriting.DisconnectControlEventsSearchResult.Value, valuesForWriting.DisconnectControlEventsSearchResult.ValueException);
            Values.PowerQualityEventEntriesCount.SetValue(valuesForWriting.PowerQualityEventEntriesCount.Value, valuesForWriting.PowerQualityEventEntriesCount.ValueException);
            Values.PowerQualityEventsSearchResult.SetValue(valuesForWriting.PowerQualityEventsSearchResult.Value, valuesForWriting.PowerQualityEventsSearchResult.ValueException);
            Values.FinishedPowerEventQualityEntriesCount.SetValue(valuesForWriting.FinishedPowerEventQualityEntriesCount.Value, valuesForWriting.FinishedPowerEventQualityEntriesCount.ValueException);
            Values.FinishedPowerQualityEventsSearchResult.SetValue(valuesForWriting.FinishedPowerQualityEventsSearchResult.Value, valuesForWriting.FinishedPowerQualityEventsSearchResult.ValueException);
            Values.FraudDetectionEventEntriesCount.SetValue(valuesForWriting.FraudDetectionEventEntriesCount.Value, valuesForWriting.FraudDetectionEventEntriesCount.ValueException);
            Values.FraudDetectionEventsSearchResult.SetValue(valuesForWriting.FraudDetectionEventsSearchResult.Value, valuesForWriting.FraudDetectionEventsSearchResult.ValueException);
            Values.DemandManagementEventEntriesCount.SetValue(valuesForWriting.DemandManagementEventEntriesCount.Value, valuesForWriting.DemandManagementEventEntriesCount.ValueException);
            Values.DemandManagementEventsSearchResult.SetValue(valuesForWriting.DemandManagementEventsSearchResult.Value, valuesForWriting.DemandManagementEventsSearchResult.ValueException);
            Values.CommonEventEntriesCount.SetValue(valuesForWriting.CommonEventEntriesCount.Value, valuesForWriting.CommonEventEntriesCount.ValueException);
            Values.CommonEventsSearchResult.SetValue(valuesForWriting.CommonEventsSearchResult.Value, valuesForWriting.CommonEventsSearchResult.ValueException);


            Values.StartOfConventionalGasDay.SetValue(valuesForWriting.StartOfConventionalGasDay.Value, valuesForWriting.StartOfConventionalGasDay.ValueException);

            Values.ValveOutputState.SetValue(valuesForWriting.ValveOutputState.Value, valuesForWriting.ValveOutputState.ValueException);
            Values.ValveControlState.SetValue(valuesForWriting.ValveControlState.Value, valuesForWriting.ValveControlState.ValueException);
            Values.ValveClosedDueToCommunicationAbsenceForFewDays.SetValue(valuesForWriting.ValveClosedDueToCommunicationAbsenceForFewDays.Value, valuesForWriting.ValveClosedDueToCommunicationAbsenceForFewDays.ValueException);
            Values.ValveClosedDueToFewTamperingAttempts.SetValue(valuesForWriting.ValveClosedDueToFewTamperingAttempts.Value, valuesForWriting.ValveClosedDueToFewTamperingAttempts.ValueException);
            Values.ValveClosedDueToBatteryLevelBelowDefinedValue.SetValue(valuesForWriting.ValveClosedDueToBatteryLevelBelowDefinedValue.Value, valuesForWriting.ValveClosedDueToBatteryLevelBelowDefinedValue.ValueException);
            Values.ValveClosedDueToUnauthorizedBatteryChange.SetValue(valuesForWriting.ValveClosedDueToUnauthorizedBatteryChange.Value, valuesForWriting.ValveClosedDueToUnauthorizedBatteryChange.ValueException);
            Values.ValveClosedDueToBatteryChangeTimeExceededMaximumLimit.SetValue(valuesForWriting.ValveClosedDueToBatteryChangeTimeExceededMaximumLimit.Value, valuesForWriting.ValveClosedDueToBatteryChangeTimeExceededMaximumLimit.ValueException);
            Values.ValveClosedDueToMeasuringSystemFault.SetValue(valuesForWriting.ValveClosedDueToMeasuringSystemFault.Value, valuesForWriting.ValveClosedDueToMeasuringSystemFault.ValueException);
            Values.ValveClosedDueToRemoteOrLocalCommand.SetValue(valuesForWriting.ValveClosedDueToRemoteOrLocalCommand.Value, valuesForWriting.ValveClosedDueToRemoteOrLocalCommand.ValueException);

            Values.ValveMustBeClosedWhenCommAbsenceForAConfigurableTime.SetValue(valuesForWriting.ValveMustBeClosedWhenCommAbsenceForAConfigurableTime.Value, valuesForWriting.ValveMustBeClosedWhenCommAbsenceForAConfigurableTime.ValueException);
            Values.ValveNumberOfDaysWithoutCommsThreshold.SetValue(valuesForWriting.ValveNumberOfDaysWithoutCommsThreshold.Value, valuesForWriting.ValveNumberOfDaysWithoutCommsThreshold.ValueException);
            Values.ValveMustBeClosedWhenTamperingAttemptsAboveThreshold.SetValue(valuesForWriting.ValveMustBeClosedWhenTamperingAttemptsAboveThreshold.Value, valuesForWriting.ValveMustBeClosedWhenTamperingAttemptsAboveThreshold.ValueException);
            Values.ValveTamperingAttemptsThreshold.SetValue(valuesForWriting.ValveTamperingAttemptsThreshold.Value, valuesForWriting.ValveTamperingAttemptsThreshold.ValueException);
            Values.ValveMustBeClosedWhenCriticalBatteryLevel.SetValue(valuesForWriting.ValveMustBeClosedWhenCriticalBatteryLevel.Value, valuesForWriting.ValveMustBeClosedWhenCriticalBatteryLevel.ValueException);
            Values.ValveMustBeClosedWhenUnauthorizedBatteryChange.SetValue(valuesForWriting.ValveMustBeClosedWhenUnauthorizedBatteryChange.Value, valuesForWriting.ValveMustBeClosedWhenUnauthorizedBatteryChange.ValueException);
            Values.ValveMustBeClosedWhenTooLongBatteryChange.SetValue(valuesForWriting.ValveMustBeClosedWhenTooLongBatteryChange.Value, valuesForWriting.ValveMustBeClosedWhenTooLongBatteryChange.ValueException);
            Values.ValveMustBeClosedWhenMeasuringSystemFault.SetValue(valuesForWriting.ValveMustBeClosedWhenMeasuringSystemFault.Value, valuesForWriting.ValveMustBeClosedWhenMeasuringSystemFault.ValueException);
            Values.ValveCannotBeClosedOnSpecialDays.SetValue(valuesForWriting.ValveCannotBeClosedOnSpecialDays.Value, valuesForWriting.ValveCannotBeClosedOnSpecialDays.ValueException);
            Values.ValvePINNeededForOpening.SetValue(valuesForWriting.ValvePINNeededForOpening.Value, valuesForWriting.ValvePINNeededForOpening.ValueException);
            Values.ValveEnablePin.SetValue(valuesForWriting.ValveEnablePin.Value, valuesForWriting.ValveEnablePin.ValueException);
            Values.ValveMandatoryTestOnLossInOpening.SetValue(valuesForWriting.ValveMandatoryTestOnLossInOpening.Value, valuesForWriting.ValveMandatoryTestOnLossInOpening.ValueException);

            Values.ValveMustBeClosedWhenTamperingEvent.SetValue(valuesForWriting.ValveMustBeClosedWhenTamperingEvent.Value, valuesForWriting.ValveMustBeClosedWhenTamperingEvent.ValueException);
            Values.ValveMustBeClosedWhenOverflowEvent.SetValue(valuesForWriting.ValveMustBeClosedWhenOverflowEvent.Value, valuesForWriting.ValveMustBeClosedWhenOverflowEvent.ValueException);
            Values.ValveMustBeClosedWhenBackflowEvent.SetValue(valuesForWriting.ValveMustBeClosedWhenBackflowEvent.Value, valuesForWriting.ValveMustBeClosedWhenBackflowEvent.ValueException);
            Values.ValveMustBeClosedWhenBatteryLowEvent.SetValue(valuesForWriting.ValveMustBeClosedWhenBatteryLowEvent.Value, valuesForWriting.ValveMustBeClosedWhenBatteryLowEvent.ValueException);

            Values.LeakageTestDuration.SetValue(valuesForWriting.LeakageTestDuration.Value, valuesForWriting.LeakageTestDuration.ValueException);
            Values.LeakageGasFlow.SetValue(valuesForWriting.LeakageGasFlow.Value, valuesForWriting.LeakageGasFlow.ValueException);

            Values.SACCommunicationEnabled.SetValue(valuesForWriting.SACCommunicationEnabled.Value, valuesForWriting.SACCommunicationEnabled.ValueException);
            Values.PushFrequency1.SetValue(valuesForWriting.PushFrequency1.Value, valuesForWriting.PushFrequency1.ValueException);
            Values.PushFrequency2.SetValue(valuesForWriting.PushFrequency2.Value, valuesForWriting.PushFrequency2.ValueException);
            Values.Janz.RawGRPSParameters.SetValue(valuesForWriting.Janz.RawGRPSParameters.Value, valuesForWriting.Janz.RawGRPSParameters.ValueException);
            Values.AwakeningTime1.SetValue(valuesForWriting.AwakeningTime1.Value, valuesForWriting.AwakeningTime1.ValueException);
            Values.AwakeningTime2.SetValue(valuesForWriting.AwakeningTime2.Value, valuesForWriting.AwakeningTime2.ValueException);
            Values.AwakeningTime3.SetValue(valuesForWriting.AwakeningTime3.Value, valuesForWriting.AwakeningTime3.ValueException);
            Values.AwakeningTime4.SetValue(valuesForWriting.AwakeningTime4.Value, valuesForWriting.AwakeningTime4.ValueException);
            Values.AwakeningTime5.SetValue(valuesForWriting.AwakeningTime5.Value, valuesForWriting.AwakeningTime5.ValueException);
            Values.WakeUpDurationMinutes.SetValue(valuesForWriting.WakeUpDurationMinutes.Value, valuesForWriting.WakeUpDurationMinutes.ValueException);
            Values.PM1RandomAwakeningTime.SetValue(valuesForWriting.PM1RandomAwakeningTime.Value, valuesForWriting.PM1RandomAwakeningTime.ValueException);

            Values.IPAddress.SetValue(valuesForWriting.IPAddress.Value, valuesForWriting.IPAddress.ValueException);
            Values.Port.SetValue(valuesForWriting.Port.Value, valuesForWriting.Port.ValueException);

            Values.Apn.SetValue(valuesForWriting.Apn.Value, valuesForWriting.Apn.ValueException);
            Values.Username.SetValue(valuesForWriting.Username.Value, valuesForWriting.Username.ValueException);
            Values.Password.SetValue(valuesForWriting.Password.Value, valuesForWriting.Password.ValueException);

            Values.SimPin.SetValue(valuesForWriting.SimPin.Value, valuesForWriting.SimPin.ValueException);

            Values.PP3CellInfo.SetValue(valuesForWriting.PP3CellInfo.Value, valuesForWriting.PP3CellInfo.ValueException);
            Values.IMSetupPermissions.SetValue(valuesForWriting.IMSetupPermissions.Value, valuesForWriting.IMSetupPermissions.ValueException);
            Values.MGFrameCounter.SetValue(valuesForWriting.MGFrameCounter.Value, valuesForWriting.MGFrameCounter.ValueException);

            Values.PhysicalChannelInformationPlan.SetValue(valuesForWriting.PhysicalChannelInformationPlan.Value, valuesForWriting.PhysicalChannelInformationPlan.ValueException);
            Values.PhysicalChannelInformationPlan2.SetValue(valuesForWriting.PhysicalChannelInformationPlan2.Value, valuesForWriting.PhysicalChannelInformationPlan2.ValueException);
            Values.PhysicalChannelInformationPlan3.SetValue(valuesForWriting.PhysicalChannelInformationPlan3.Value, valuesForWriting.PhysicalChannelInformationPlan3.ValueException);
            Values.PhysicalChannelInformationPlan4.SetValue(valuesForWriting.PhysicalChannelInformationPlan4.Value, valuesForWriting.PhysicalChannelInformationPlan4.ValueException);
            Values.PhysicalChannelInformationPlan5.SetValue(valuesForWriting.PhysicalChannelInformationPlan5.Value, valuesForWriting.PhysicalChannelInformationPlan5.ValueException);
            Values.PhysicalChannelInformationPlan6.SetValue(valuesForWriting.PhysicalChannelInformationPlan6.Value, valuesForWriting.PhysicalChannelInformationPlan6.ValueException);

            Values.PM1TransmittingERPower.SetValue(valuesForWriting.PM1TransmittingERPower.Value, valuesForWriting.PM1TransmittingERPower.ValueException);
            Values.PM1TransmittingERPower2.SetValue(valuesForWriting.PM1TransmittingERPower2.Value, valuesForWriting.PM1TransmittingERPower2.ValueException);
            Values.PM1TransmittingERPower3.SetValue(valuesForWriting.PM1TransmittingERPower3.Value, valuesForWriting.PM1TransmittingERPower3.ValueException);
            Values.PM1TransmittingERPower4.SetValue(valuesForWriting.PM1TransmittingERPower4.Value, valuesForWriting.PM1TransmittingERPower4.ValueException);
            Values.PM1TransmittingERPower5.SetValue(valuesForWriting.PM1TransmittingERPower5.Value, valuesForWriting.PM1TransmittingERPower5.ValueException);
            Values.PM1TransmittingERPower6.SetValue(valuesForWriting.PM1TransmittingERPower6.Value, valuesForWriting.PM1TransmittingERPower6.ValueException);

            Values.MaxDurationMinutes.SetValue(valuesForWriting.MaxDurationMinutes.Value, valuesForWriting.MaxDurationMinutes.ValueException);
            Values.PM1AffiliationModality.SetValue(valuesForWriting.PM1AffiliationModality.Value, valuesForWriting.PM1AffiliationModality.ValueException);
            Values.PM1NetworkStatus.SetValue(valuesForWriting.PM1NetworkStatus.Value, valuesForWriting.PM1NetworkStatus.ValueException);

            Values.IsDiagnosticsToBeReset.SetValue(valuesForWriting.IsDiagnosticsToBeReset.Value);
            Values.IsMetrologicalLogToBeReset.SetValue(valuesForWriting.IsMetrologicalLogToBeReset.Value);
            Values.IsEventLogToBeReset.SetValue(valuesForWriting.IsEventLogToBeReset.Value);
            Values.IsNotEnrolledListToBeReset.SetValue(valuesForWriting.IsNotEnrolledListToBeReset.Value);
            Values.IsEnrolledListToBeReset.SetValue(valuesForWriting.IsEnrolledListToBeReset.Value);
            Values.IsWhiteListToBeReset.SetValue(valuesForWriting.IsWhiteListToBeReset.Value);

            AcknowledgeWritingHistoricalDataDownloads(Values, valuesForWriting);

            Values.FirmwareUpdateModality.SetValue(valuesForWriting.FirmwareUpdateModality.Value);
            Values.FirmwareInitiatePreProtectedMessages.SetValue(valuesForWriting.FirmwareInitiatePreProtectedMessages.Value);
            Values.FirmwareImagePathFileName.SetValue(valuesForWriting.FirmwareImagePathFileName.Value);
            Values.FirmwareOperation.SetValue(valuesForWriting.FirmwareOperation.Value);
            Values.FirmwareVersion.SetValue(valuesForWriting.FirmwareVersion.Value);
            Values.FirmwareImageKDL.SetValue(valuesForWriting.FirmwareImageKDL.Value);
            Values.FirmwareImageHashTag.SetValue(valuesForWriting.FirmwareImageHashTag.Value);
            Values.FirmwareKeyC.SetValue(valuesForWriting.FirmwareImageHashTag.Value);

            Values.PulseWeightVM.SetValue(valuesForWriting.PulseWeightVM.Value, valuesForWriting.PulseWeightVM.ValueException);
            Values.AssociatedMeterSize.SetValue(valuesForWriting.AssociatedMeterSize.Value, valuesForWriting.AssociatedMeterSize.ValueException);
            Values.CO2CTR.SetValue(valuesForWriting.CO2CTR.Value, valuesForWriting.CO2CTR.ValueException);
            Values.H2CTR.SetValue(valuesForWriting.H2CTR.Value, valuesForWriting.H2CTR.ValueException);
            Values.PCSCTR.SetValue(valuesForWriting.PCSCTR.Value, valuesForWriting.PCSCTR.ValueException);
            Values.DGasCTR.SetValue(valuesForWriting.DGasCTR.Value, valuesForWriting.DGasCTR.ValueException);

            Values.TraceLoadProfilePeriod.SetValue(valuesForWriting.TraceLoadProfilePeriod.Value, valuesForWriting.TraceLoadProfilePeriod.ValueException);
            Values.ModemNetworkStatus.SetValue(valuesForWriting.ModemNetworkStatus.Value, valuesForWriting.ModemNetworkStatus.ValueException);

            Values.InternalIPAddress.SetValue(valuesForWriting.InternalIPAddress.Value, valuesForWriting.InternalIPAddress.ValueException);
            Values.InternalPort.SetValue(valuesForWriting.InternalPort.Value, valuesForWriting.InternalPort.ValueException);

            Values.PushSchedulerSettings1OnClosedValve.GetValuesFrom(valuesForWriting.PushSchedulerSettings1OnClosedValve);
            Values.PushSchedulerSettings2OnClosedValve.GetValuesFrom(valuesForWriting.PushSchedulerSettings2OnClosedValve);
            Values.PushSchedulerSettings3OnClosedValve.GetValuesFrom(valuesForWriting.PushSchedulerSettings3OnClosedValve);
            Values.PushSchedulerSettings4OnClosedValve.GetValuesFrom(valuesForWriting.PushSchedulerSettings4OnClosedValve);
            Values.PushSetupRandomisationStartIntervalOnClosedValve.GetValuesFrom(valuesForWriting.PushSetupRandomisationStartIntervalOnClosedValve);

            Values.PushSchedulerSettings1OnOpenedValve.GetValuesFrom(valuesForWriting.PushSchedulerSettings1OnOpenedValve);
            Values.PushSchedulerSettings2OnOpenedValve.GetValuesFrom(valuesForWriting.PushSchedulerSettings2OnOpenedValve);
            Values.PushSchedulerSettings3OnOpenedValve.GetValuesFrom(valuesForWriting.PushSchedulerSettings3OnOpenedValve);
            Values.PushSchedulerSettings4OnOpenedValve.GetValuesFrom(valuesForWriting.PushSchedulerSettings4OnOpenedValve);
            Values.PushSetupRandomisationStartIntervalOnOpenedValve.GetValuesFrom(valuesForWriting.PushSetupRandomisationStartIntervalOnOpenedValve);

            Values.PushSchedulerSettings1OnOrphanState.GetValuesFrom(valuesForWriting.PushSchedulerSettings1OnOrphanState);
            Values.PushSchedulerSettings2OnOrphanState.GetValuesFrom(valuesForWriting.PushSchedulerSettings2OnOrphanState);
            Values.PushSchedulerSettings3OnOrphanState.GetValuesFrom(valuesForWriting.PushSchedulerSettings3OnOrphanState);
            Values.PushSchedulerSettings4OnOrphanState.GetValuesFrom(valuesForWriting.PushSchedulerSettings4OnOrphanState);
            Values.PushSetupRandomisationStartIntervalOnOrphanState.GetValuesFrom(valuesForWriting.PushSetupRandomisationStartIntervalOnOrphanState);

            Values.NumberOfActivations.GetValuesFrom(valuesForWriting.NumberOfActivations);
            Values.TotalTimeOfActivity.GetValuesFrom(valuesForWriting.TotalTimeOfActivity);
            Values.NumberOfNetworkRegistrations.GetValuesFrom(valuesForWriting.NumberOfNetworkRegistrations);
            Values.TotalTimeSpentInNetworkRegistration.GetValuesFrom(valuesForWriting.TotalTimeSpentInNetworkRegistration);
            Values.NumberOfSentBytes.GetValuesFrom(valuesForWriting.NumberOfSentBytes);
            Values.NumberOfReceivedBytes.GetValuesFrom(valuesForWriting.NumberOfReceivedBytes);
            Values.NumberOfReceivedFirmwarePacket.GetValuesFrom(valuesForWriting.NumberOfReceivedFirmwarePacket);
            Values.TotalTimeSpentInPaging.GetValuesFrom(valuesForWriting.TotalTimeSpentInPaging);
            Values.TotalTimeSpentInDeepSleep.GetValuesFrom(valuesForWriting.TotalTimeSpentInDeepSleep);

            Values.GsmStatusComTestDetailResult.GetValuesFrom(valuesForWriting.GsmStatusComTestDetailResult);

            Values.PP4NetworkStatus.GetValuesFrom(valuesForWriting.PP4NetworkStatus);

            Values.LteEcl.GetValuesFrom(valuesForWriting.LteEcl);
            Values.LteQualityOfService.GetValuesFrom(valuesForWriting.LteQualityOfService);

            Values.SacCommunicationTestWithCommunicationParameterManualDelay.GetValuesFrom(valuesForWriting.SacCommunicationTestWithCommunicationParameterManualDelay);
            Values.SacCommunicationTestWithCommunicationParameterManualPushIndex.GetValuesFrom(valuesForWriting.SacCommunicationTestWithCommunicationParameterManualPushIndex);
        }

        public void AcknowledgeWritingHistoricalDataDownloads(IDeviceValues valuesForReading, IDeviceValues valuesForWriting)
        {
            valuesForReading.IsMetrologicalLogToBeDownloaded.SetValue(valuesForWriting.IsMetrologicalLogToBeDownloaded.Value);
            valuesForReading.IsEventLogToBeDownloaded.SetValue(valuesForWriting.IsEventLogToBeDownloaded.Value);
            valuesForReading.IsDailyLoadProfileToBeDownloaded.SetValue(valuesForWriting.IsDailyLoadProfileToBeDownloaded.Value);
            valuesForReading.IsEnrolledListToBeDownloaded.SetValue(valuesForWriting.IsEnrolledListToBeDownloaded.Value);
            valuesForReading.IsNotEnrolledListToBeDownloaded.SetValue(valuesForWriting.IsNotEnrolledListToBeDownloaded.Value);
            valuesForReading.IsWhiteListToBeDownloaded.SetValue(valuesForWriting.IsWhiteListToBeDownloaded.Value);
            valuesForReading.IsTraceHourPressureToBeDownloaded.SetValue(valuesForWriting.IsTraceHourPressureToBeDownloaded.Value);
            valuesForReading.IsTraceHourTempToBeDownloaded.SetValue(valuesForWriting.IsTraceHourTempToBeDownloaded.Value);
            valuesForReading.IsTraceHourNonConvertedFlowToBeDownloaded.SetValue(valuesForWriting.IsTraceHourNonConvertedFlowToBeDownloaded.Value);
            valuesForReading.IsTraceHourConvertedFlowToBeDownloaded.SetValue(valuesForWriting.IsTraceHourConvertedFlowToBeDownloaded.Value);

            AssignDemoCaptureObjects(valuesForReading);
        }
    }
}
