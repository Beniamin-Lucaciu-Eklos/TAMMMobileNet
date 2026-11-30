using RETIAMM.Common.IValue;
using RETIAMM.Contracts;
using RETIAMM.Contracts.Devices;
using RETIAMM.Contracts.Devices.Readings;
using RETIAMM.Contracts.Devices.Readings.Billing;
using RETIAMM.Contracts.Devices.Readings.Enrolling;
using RETIAMM.Contracts.Devices.Readings.Events;
using RETIAMM.Contracts.Devices.Readings.Trace;
using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;

namespace RETIAMM.Common.Devices
{
    public class DeviceValues : DeviceIdentity, IDeviceValues
    {
        protected List<IDeviceValue> _values;

        public DeviceValues(IDeviceModel model)
            : base(null, model)
        {
            Initialize();
        }

        private void Initialize()
        {
            _values = new List<IDeviceValue>();

            AssociatedMeterSerialNumber = AddDeviceValue<string>("AssociatedMeterSerialNumber");
            DeviceClass = AddDeviceValue<string>("DeviceClass");

            Disco = AddDeviceValue<string>("Disco");

            FirmwareUpdateModality = AddDeviceValue<DeviceAssociationType>("FirmwareUpdateModality");
            FirmwareInitiatePreProtectedMessages = AddDeviceValue<List<PreProtectedInfo>>("FirmwareInitiatePreProtectedMessages");
            FirmwareImagePathFileName = AddDeviceValue<string>("FirmwareImagePathFileName");
            FirmwareImageKDL = AddDeviceValue<byte[]>("FirmwareImageKDL");
            FirmwareImageHashTag = AddDeviceValue<byte[]>("FirmwareImageHashTag");
            FirmwareKeyC = AddDeviceValue<byte[]>("FirmwareKeyC");
            FirmwareOperation = AddDeviceValue<FirmwareOperations>("FirmwareOperation");
            FirmwareHImageInfo = AddDeviceValue<MiniDLFirmwareImageInfo>("FirmwareHImageInfo");
            FirmwareLImageInfo = AddDeviceValue<MiniDLFirmwareImageInfo>("FirmwareLImageInfo");

            Status = AddDeviceValue<DeviceStatus>(StatusArgs.PropertyName);
            CurrentDiagnostics = AddDeviceValue<CurrentDiagnosticsFlags>("CurrentDiagnostics");
            CurrentDiagnostics.SetValue(new CurrentDiagnosticsFlags(), new MissingValueException());
            ModemCurrentDiagnostics = AddDeviceValue<CurrentDiagnosticsFlags>("ModemCurrentDiagnostics");
            ModemCurrentDiagnostics.SetValue(new CurrentDiagnosticsFlags(), new MissingValueException());

            LocalTime = new DeviceLocalTime(this);

            DaylightSavingsEnabled = AddDeviceValue<bool>("DaylightSavingsEnabled");
            TimeZone = AddDeviceValue<KnownTimeZoneValues?>("TimeZone");

            StartOfConventionalGasDay = AddDeviceValue<TimeSpan?>("StartOfConventionalGasDay");

            SACCommunicationEnabled = AddDeviceValue<bool>("SACCommunicationEnabled");

            AwakeningTime1 = AddDeviceValue<TimeSpan?>("AwakeningTime1");
            AwakeningTime2 = AddDeviceValue<TimeSpan?>("AwakeningTime2");
            AwakeningTime3 = AddDeviceValue<TimeSpan?>("AwakeningTime3");
            AwakeningTime4 = AddDeviceValue<TimeSpan?>("AwakeningTime4");
            AwakeningTime5 = AddDeviceValue<TimeSpan?>("AwakeningTime5");
            AwakeningTimes = new List<IDeviceValue<TimeSpan?>>(new IDeviceValue<TimeSpan?>[] { AwakeningTime1, AwakeningTime2, AwakeningTime3, AwakeningTime4, AwakeningTime5 });
            WakeUpDurationMinutes = AddDeviceValue<int?>("WakeUpDurationMinutes");

            PM1RandomAwakeningTime = AddDeviceValue<TimeSpan?>("PM1RandomAwakeningTime");

            Apn = AddDeviceValue<string>("Apn");
            Apn2 = AddDeviceValue<string>("Apn2");
            Username = AddDeviceValue<string>("Username");
            Username2 = AddDeviceValue<string>("Username2");
            Password = AddDeviceValue<string>("Password");
            Password2 = AddDeviceValue<string>("Password2");

            IPAddress = AddDeviceValue<string>("IPAddress");
            Port = AddDeviceValue<string>("Port");

            InternalIPAddress = AddDeviceValue<string>("InternalIPAddress");
            InternalPort = AddDeviceValue<string>("InternalPort");
            PLMN = AddDeviceValue<string>("PLMN");

            SimPin = AddDeviceValue<string>("SimPin");
            SimPin2 = AddDeviceValue<string>("SimPin2");
            SimTelephoneNumber = new DeviceValue<string>("SimTelephoneNumber");
            SimTelephoneNumber2 = new DeviceValue<string>("SimTelephoneNumber2");
            ICCID = new DeviceValue<string>("ICCID");
            ICCID2 = new DeviceValue<string>("ICCID2");
            IsSimOnChip = new DeviceValue<bool>("IsSimOnChip");

            Client1 = AddDeviceValue<RemoteClient>("Client1");
            Client2 = AddDeviceValue<RemoteClient>("Client2");

            InstantGSMSignalDB = AddDeviceValue<double>("InstantGSMSignalDB");
            GSMSignal = AddDeviceValue<short>("GSMSignal");
            PP3CellInfo = AddDeviceValue<string>("PP3CellInfo");
            PM1NetworkStatus = AddDeviceValue<UniTSPM1NetworkStatusModeFlags>("PM1NetworkStatus");
            MaxDurationMinutes = AddDeviceValue<byte>("MaxDurationMinutes");
            InterPacketDelay = AddDeviceValue<byte>("InterPacketDelay");

            GsmStatus = AddDeviceValue<GsmStatus>("GsmStatus");
            ModemNetworkStatus = AddDeviceValue<ModemNetworkStatus>("ModemNetworkStatus");
            ModemStatus = AddDeviceValue<ModemStatus>("ModemStatus");

            RFChannel = AddDeviceValue<PhysicalChannels?>("RFChannel");

            PhysicalChannelInformationPlan = AddDeviceValue<PhysicalChannelInformationPlan>("PhysicalChannelInformationPlan");
            PhysicalChannelInformationPlan2 = AddDeviceValue<PhysicalChannelInformationPlan>("PhysicalChannelInformationPlan2");
            PhysicalChannelInformationPlan3 = AddDeviceValue<PhysicalChannelInformationPlan>("PhysicalChannelInformationPlan3");
            PhysicalChannelInformationPlan4 = AddDeviceValue<PhysicalChannelInformationPlan>("PhysicalChannelInformationPlan4");
            PhysicalChannelInformationPlan5 = AddDeviceValue<PhysicalChannelInformationPlan>("PhysicalChannelInformationPlan5");
            PhysicalChannelInformationPlan6 = AddDeviceValue<PhysicalChannelInformationPlan>("PhysicalChannelInformationPlan6");

            PM1TransmittingERPower = AddDeviceValue<PM1PowerLevel>("PM1TransmittingERPower");
            PM1TransmittingERPower2 = AddDeviceValue<PM1PowerLevel>("PM1TransmittingERPower2");
            PM1TransmittingERPower3 = AddDeviceValue<PM1PowerLevel>("PM1TransmittingERPower3");
            PM1TransmittingERPower4 = AddDeviceValue<PM1PowerLevel>("PM1TransmittingERPower4");
            PM1TransmittingERPower5 = AddDeviceValue<PM1PowerLevel>("PM1TransmittingERPower4");
            PM1TransmittingERPower6 = AddDeviceValue<PM1PowerLevel>("PM1TransmittingERPower6");

            PM1AffiliationModality = AddDeviceValue<PM1AffiliationModality>("PM1AffiliationModality");

            Battery0 = AddDeviceValue<BatteryInfo>("Battery0");
            Battery1 = AddDeviceValue<BatteryInfo>("Battery1");
            BatteryM1 = AddDeviceValue<BatteryInfo>("BatteryM1");
            BatteryM2 = AddDeviceValue<BatteryInfo>("BatteryM2");
            BatteryM3 = AddDeviceValue<BatteryInfo>("BatteryM3");
            BatteryM4 = AddDeviceValue<BatteryInfo>("BatteryM4");
            BatteryChangeSettings = AddDeviceValue<BatteryChangeSettings>("BatteryChangeSettings");

            VE = AddDeviceValue<double>("VE");
            VME = AddDeviceValue<double>("VME");
            QB = AddDeviceValue<double>("QB");
            QM = AddDeviceValue<double>("QM");
            VM = AddDeviceValue<double>("VM");
            VB = AddDeviceValue<double>("VB");
            AverageHourConvertedFlow = AddDeviceValue<double>("AverageHourConvertedFlow");
            AverageHourNotConvertedFlow = AddDeviceValue<double>("AverageHourNotConvertedFlow");
            AverageHourPressure = AddDeviceValue<double>("AverageHourPressure");
            AverageHourTemp = AddDeviceValue<double>("AverageHourTemp");
            CurrentPressure = AddDeviceValue<double>("CurrentPressure");
            CurrentTemp = AddDeviceValue<double>("CurrentTemp");

            ValveOutputState = AddDeviceValue<bool>("ValveOutputState");
            ValveControlState = AddDeviceValue<ValveControlStateValues?>("ValveControlState");

            ValveClosedDueToCommunicationAbsenceForFewDays = AddDeviceValue<bool>("ValveClosedDueToCommunicationAbsenceForFewDays");
            ValveClosedDueToFewTamperingAttempts = AddDeviceValue<bool>("ValveClosedDueToFewTamperingAttempts");
            ValveClosedDueToBatteryLevelBelowDefinedValue = AddDeviceValue<bool>("ValveClosedDueToBatteryLevelBelowDefinedValue");
            ValveClosedDueToUnauthorizedBatteryChange = AddDeviceValue<bool>("ValveClosedDueToUnauthorizedBatteryChange");
            ValveClosedDueToBatteryChangeTimeExceededMaximumLimit = AddDeviceValue<bool>("ValveClosedDueToBatteryChangeTimeExceededMaximumLimit");
            ValveClosedDueToMeasuringSystemFault = AddDeviceValue<bool>("ValveClosedDueToMeasuringSystemFault");
            ValveClosedDueToRemoteOrLocalCommand = AddDeviceValue<bool>("ValveClosedDueToRemoteOrLocalCommand");
            ValveMustBeClosedWhenCommAbsenceForAConfigurableTime = AddDeviceValue<bool>("ValveMustBeClosedWhenCommAbsenceForAConfigurableTime");
            ValveNumberOfDaysWithoutCommsThreshold = AddDeviceValue<ushort?>("ValveNumberOfDaysWithoutCommsThreshold");
            ValveMustBeClosedWhenTamperingAttemptsAboveThreshold = AddDeviceValue<bool>("ValveMustBeClosedWhenTamperingAttemptsAboveThreshold");
            ValveTamperingAttemptsThreshold = AddDeviceValue<uint?>("ValveTamperingAttemptsThreshold");
            ValveMustBeClosedWhenCriticalBatteryLevel = AddDeviceValue<bool>("ValveMustBeClosedWhenCriticalBatteryLevel");
            ValveMustBeClosedWhenUnauthorizedBatteryChange = AddDeviceValue<bool>("ValveMustBeClosedWhenUnauthorizedBatteryChange");
            ValveMustBeClosedWhenTooLongBatteryChange = AddDeviceValue<bool>("ValveMustBeClosedWhenTooLongBatteryChange");
            ValveMustBeClosedWhenMeasuringSystemFault = AddDeviceValue<bool>("ValveMustBeClosedWhenMeasuringSystemFault");
            ValveCannotBeClosedOnSpecialDays = AddDeviceValue<bool>("ValveCannotBeClosedOnSpecialDays");
            ValveMustBeClosedWhenTamperingEvent = AddDeviceValue<bool>("ValveMustBeClosedWhenTamperingEvent");
            ValveMustBeClosedWhenOverflowEvent = AddDeviceValue<bool>("ValveMustBeClosedWhenOverflowEvent");
            ValveMustBeClosedWhenBackflowEvent = AddDeviceValue<bool>("ValveMustBeClosedWhenBackflowEvent");
            ValveMustBeClosedWhenBatteryLowEvent = AddDeviceValue<bool>("ValveMustBeClosedWhenBatteryLowEvent");
            ValvePINNeededForOpening = AddDeviceValue<bool>("ValvePINNeededForOpening");
            ValveEnablePin = AddDeviceValue<ushort>("ValveEnablePin");
            ValveMandatoryTestOnLossInOpening = AddDeviceValue<bool>("ValveMandatoryTestOnLossInOpening");

            LeakageTestDuration = AddDeviceValue<ushort?>("LeakageTestDuration");
            LeakageGasFlow = AddDeviceValue<ushort?>("LeakageGasFlow");

            DailyLoadProfileCaptureObjects = AddDeviceValue<List<DailyLoadProfileCaptureObjects>>("DailyLoadProfileCaptureObjects");
            DailyLoadProfileCount = AddDeviceValue<uint>("DailyLoadProfileCount");

            MetrologicalEventLogBookCaptureObjects = AddDeviceValue<List<MetrologicalEventLogBookCaptureObjects>>("MetrologicalEventLogBookCaptureObjects");
            MetrologicalEventLogBookEntriesInUse = AddDeviceValue<uint>("MetrologicalEventLogBookEntriesInUse");
            MetrologicalEventLogBookEntriesCount = AddDeviceValue<uint>("MetrologicalEventLogBookEntriesCount");

            EventLogBookCaptureObjects = AddDeviceValue<List<EventLogBookCaptureObjects>>("EventLogBookCaptureObjects");
            EventLogBookEntriesInUse = AddDeviceValue<uint>("EventLogBookEntriesInUse");
            EventLogBookEntriesCount = AddDeviceValue<uint>("EventLogBookEntriesCount");

            NotEnrolledDetectedListCaptureObjects = AddDeviceValue<List<EnrollingCaptureObjects>>("NotEnrolledDetectedListCaptureObjects");
            NotEnrolledDetectedListEntriesCount = AddDeviceValue<uint>("NotEnrolledDetectedListEntriesCount");
            NotEnrolledDetectedListEntriesInUse = AddDeviceValue<uint>("NotEnrolledDetectedListEntriesInUse");

            EnrolledDetectedListCaptureObjects = AddDeviceValue<List<EnrollingCaptureObjects>>("EnrolledDetectedListCaptureObjects");
            EnrolledDetectedListEntriesCount = AddDeviceValue<uint>("EnrolledDetectedListEntriesCount");
            EnrolledDetectedListEntriesInUse = AddDeviceValue<uint>("EnrolledDetectedListEntriesInUse");

            WhiteListCaptureObjects = AddDeviceValue<List<EnrollingCaptureObjects>>("WhiteListCaptureObjects");
            WhiteListEntriesInUse = AddDeviceValue<uint>("WhiteListEntriesInUse");
            WhiteListEntriesCount = AddDeviceValue<uint>("WhiteListEntriesCount");

            BlackListCaptureObjects = AddDeviceValue<List<EnrollingCaptureObjects>>("BlackListCaptureObjects");
            BlackListEntriesInUse = AddDeviceValue<uint>("BlackListEntriesInUse");
            BlackListEntriesCount = AddDeviceValue<uint>("BlackListEntriesCount");

            IsDiagnosticsToBeReset = AddDeviceValue<bool>("IsDiagnosticsToBeReset");
            IsMetrologicalLogToBeReset = AddDeviceValue<bool>("IsMetrologicalLogToBeReset");
            IsEventLogToBeReset = AddDeviceValue<bool>("IsEventLogToBeReset");
            IsNotEnrolledListToBeReset = AddDeviceValue<bool>("IsNotEnrolledListToBeReset");
            IsEnrolledListToBeReset = AddDeviceValue<bool>("IsEnrolledListToBeReset");
            IsWhiteListToBeReset = AddDeviceValue<bool>("IsWhiteListToBeReset");
            IsBlackListToBeReset = AddDeviceValue<bool>("IsBlackListToBeReset");

            IsDailyLoadProfileToBeDownloaded = AddDeviceValue<bool>("IsDailyLoadProfileToBeDownloaded");
            IsMetrologicalLogToBeDownloaded = AddDeviceValue<bool>("IsMetrologicalLogToBeDownloaded");
            IsEventLogToBeDownloaded = AddDeviceValue<bool>("IsEventLogToBeDownloaded");
            IsNotEnrolledListToBeDownloaded = AddDeviceValue<bool>("IsNotEnrolledListToBeDownloaded");
            IsEnrolledListToBeDownloaded = AddDeviceValue<bool>("IsEnrolledListToBeDownloaded");
            IsWhiteListToBeDownloaded = AddDeviceValue<bool>("IsWhiteListToBeDownloaded");
            IsBlackListToBeDownloaded = AddDeviceValue<bool>("IsBlackListToBeDownloaded");
            IsLogSlave3ToBeDownloaded = AddDeviceValue<bool>("IsLogSlave3ToBeDownloaded");
            IsLogSlave4ToBeDownloaded = AddDeviceValue<bool>("IsLogSlave4ToBeDownloaded");
            IsLogSlave5ToBeDownloaded = AddDeviceValue<bool>("IsLogSlave5ToBeDownloaded");
            IsAlarmsDatabaseToBeDownloaded = AddDeviceValue<bool>("IsAlarmsDatabaseToBeDownloaded");
            IsEventsDatabaseToBeDownloaded = AddDeviceValue<bool>("IsEventsDatabaseToBeDownloaded");
            IsTraceHourPressureToBeDownloaded = AddDeviceValue<bool>("IsTraceHourPressureToBeDownloaded");
            IsTraceHourTempToBeDownloaded = AddDeviceValue<bool>("IsTraceHourTempToBeDownloaded");
            IsTraceHourNonConvertedFlowToBeDownloaded = AddDeviceValue<bool>("IsTraceHourNonConvertedFlowToBeDownloaded");
            IsTraceHourConvertedFlowToBeDownloaded = AddDeviceValue<bool>("IsTraceHourConvertedFlowToBeDownloaded");

            TraceQmH = AddDeviceValue<DownloadedMeterTrace>("TraceQmH");
            TraceQbH = AddDeviceValue<DownloadedMeterTrace>("TraceQbH");
            TracePH = AddDeviceValue<DownloadedMeterTrace>("TracePH");
            TraceTH = AddDeviceValue<DownloadedMeterTrace>("TraceTH");

            CtrMetrologicalEvents = AddDeviceValue<CtrDownloadedMeterEvents>("CtrMetrologicalEvents");

            CloningOperations = AddDeviceValue<List<DeviceOperationType>>("CloningOperations");
            CloneConfigurationMode = AddDeviceValue<CloneConfigurationMode>("CloneConfigurationMode");
            CloneFilePath = AddDeviceValue<string>("CloneFilePath");

            IMSetupPermissions = AddDeviceValue<DeviceIMSetupPermissions?>("IMSetupPermissions");

            MiniDL = new MiniDLDeviceValues(this);

            Enigma = new EnigmaDeviceValues(this);

            Janz = new JanzDeviceValues(this);

            PulseWeightVM = AddDeviceValue<float>("PulseWeightVM");
            AssociatedMeterSize = AddDeviceValue<Calibro>("AssociatedMeterSize");
            CO2CTR = AddDeviceValue<float>("CO2CTR");
            H2CTR = AddDeviceValue<float>("H2CTR");
            PCSCTR = AddDeviceValue<float>("PCSCTR");
            DGasCTR = AddDeviceValue<float>("DGasCTR");

            PushFrequency1 = AddDeviceValue<uint?>("PushFrequency1");
            PushFrequency2 = AddDeviceValue<uint?>("PushFrequency2");

            ActiveEnergyImport = AddDeviceValue<double>("ActiveEnergyImport");
            ActiveEnergyExport = AddDeviceValue<double>("ActiveEnergyExport");
            ReactiveEnergyQI = AddDeviceValue<double>("ReactiveEnergyQI");
            ReactiveEnergyQII = AddDeviceValue<double>("ReactiveEnergyQII");
            ReactiveEnergyQIII = AddDeviceValue<double>("ReactiveEnergyQIII");
            ReactiveEnergyQIV = AddDeviceValue<double>("ReactiveEnergyQIV");
            MaximumDemandActivePowerImport = AddDeviceValue<double>("MaximumDemandActivePowerImport");
            MaximumDemandActivePowerExport = AddDeviceValue<double>("MaximumDemandActivePowerExport");
            InstantaneousActivePowerImport = AddDeviceValue<double>("InstantaneousActivePowerImport");
            InstantaneousActivePowerExport = AddDeviceValue<double>("InstantaneousActivePowerExport");
            TraceEnergySamples = AddDeviceValue<DeviceReadingsSearchResult>("TraceEnergySamples");
            MonthlyEnergySamples = AddDeviceValue<DeviceReadingsSearchResult>("MonthlyEnergySamples");
            DailyEnergySamples = AddDeviceValue<DeviceReadingsSearchResult>("DailyEnergySamples");

            StandardEventsSearchResult = AddDeviceValue<DeviceEventsSearchResult>("StandardEventsSearchResult");
            StandardEventLogEntriesInUse = AddDeviceValue<uint>("StandardEventLogEntriesInUse");
            StandardEventLogEntriesCount = AddDeviceValue<uint>("StandardEventLogEntriesCount");

            PowerContractEventsSearchResult = AddDeviceValue<DeviceEventsSearchResult>("PowerContractEventsSearchResult");
            PowerContractEventEntriesInUse = AddDeviceValue<uint>("PowerContractEventEntriesInUse");
            PowerContractEventEntriesCount = AddDeviceValue<uint>("PowerContractEventEntriesCount");

            FirmwareEventsSearchResult = AddDeviceValue<DeviceEventsSearchResult>("FirmwareEventsSearchResult");
            FirmwareEventEntriesInUse = AddDeviceValue<uint>("FirmwareEventEntriesInUse");
            FirmwareEventEntriesCount = AddDeviceValue<uint>("FirmwareEventEntriesCount");

            SynchronizationEventsSearchResult = AddDeviceValue<DeviceEventsSearchResult>("SynchronizationEventsSearchResult");
            SynchronizationEventEntriesInUse = AddDeviceValue<uint>("SynchronizationEventEntriesInUse");
            SynchronizationEventEntriesCount = AddDeviceValue<uint>("SynchronizationEventEntriesCount");

            ConfigurationEventsSearchResult = AddDeviceValue<DeviceEventsSearchResult>("ConfigurationEventsSearchResult");
            ConfigurationEventEntriesInUse = AddDeviceValue<uint>("ConfigurationEventEntriesInUse");
            ConfigurationEventEntriesCount = AddDeviceValue<uint>("ConfigurationEventEntriesCount");

            DisconnectControlEventsSearchResult = AddDeviceValue<DeviceEventsSearchResult>("DisconnectControlEventsSearchResult");
            DisconnectControlEventEntriesInUse = AddDeviceValue<uint>("DisconnectControlEventEntriesInUse");
            DisconnectControlEventEntriesCount = AddDeviceValue<uint>("DisconnectControlEventEntriesCount");

            PowerQualityEventsSearchResult = AddDeviceValue<DeviceEventsSearchResult>("PowerQualityEventsSearchResult");
            PowerQualityEventEntriesInUse = AddDeviceValue<uint>("PowerQualityEventEntriesInUse");
            PowerQualityEventEntriesCount = AddDeviceValue<uint>("PowerQualityEventEntriesCount");

            FinishedPowerQualityEventsSearchResult = AddDeviceValue<DeviceEventsSearchResult>("FinishedPowerQualityEventsSearchResult");
            FinishedPowerEventQualityEntriesInUse = AddDeviceValue<uint>("FinishedPowerEventQualityEntriesInUse");
            FinishedPowerEventQualityEntriesCount = AddDeviceValue<uint>("FinishedPowerEventQualityEntriesCount");

            FraudDetectionEventsSearchResult = AddDeviceValue<DeviceEventsSearchResult>("FraudDetectionEventsSearchResult");
            FraudDetectionEventEntriesInUse = AddDeviceValue<uint>("FraudDetectionEventEntriesInUse");
            FraudDetectionEventEntriesCount = AddDeviceValue<uint>("FraudDetectionEventEntriesCount");

            DemandManagementEventsSearchResult = AddDeviceValue<DeviceEventsSearchResult>("DemandManagementEventsSearchResult");
            DemandManagementEventEntriesInUse = AddDeviceValue<uint>("DemandManagementEventEntriesInUse");
            DemandManagementEventEntriesCount = AddDeviceValue<uint>("DemandManagementEventEntriesCount");

            CommonEventsSearchResult = AddDeviceValue<DeviceEventsSearchResult>("CommonEventsSearchResult");
            CommonEventEntriesInUse = AddDeviceValue<uint>("CommonEventEntriesInUse");
            CommonEventEntriesCount = AddDeviceValue<uint>("CommonEventEntriesCount");

            IsStandardEventsToBeDownloaded = AddDeviceValue<bool>("IsStandardEventsToBeDownloaded");
            IsPowerContractEventsToBeDownloaded = AddDeviceValue<bool>("IsPowerContractEventsToBeDownloaded");
            IsFirmwareEventsToBeDownloaded = AddDeviceValue<bool>("IsFirmwareEventsToBeDownloaded");
            IsSynchronizationEventsToBeDownloaded = AddDeviceValue<bool>("IsSynchronizationEventsToBeDownloaded");
            IsConfigurationEventsToBeDownloaded = AddDeviceValue<bool>("IsConfigurationEventsToBeDownloaded");
            IsDisconnectControlEventsToBeDownloaded = AddDeviceValue<bool>("IsDisconnectControlEventsToBeDownloaded");
            IsPowerFailuresEventsToBeDownloaded = AddDeviceValue<bool>("IsPowerFailuresEventsToBeDownloaded");
            IsQualityOfServiceEventsToBeDownloaded = AddDeviceValue<bool>("IsQualityOfServiceEventsToBeDownloaded");
            IsFraudEventsToBeDownloaded = AddDeviceValue<bool>("IsFraudEventsToBeDownloaded");
            IsDemandManagementEventsToBeDownloaded = AddDeviceValue<bool>("IsDemandManagementEventsToBeDownloaded");
            IsCommonEventsToBeDownloaded = AddDeviceValue<bool>("IsCommonEventsToBeDownloaded");

            LastDeviceEventsSearchCriteria = AddDeviceValue<DeviceEventsSearchCriteria>("LastDeviceEventsSearchCriteria");

            TraceLoadProfilePeriod = AddDeviceValue<uint?>("TraceLoadProfilePeriod");

            IsMonthlyLoadProfileToBeDownloaded = AddDeviceValue<bool>("IsMonthlyLoadProfileToBeDownloaded");
            IsTraceLoadProfileToBeDownloaded = AddDeviceValue<bool>("IsTraceLoadProfileToBeDownloaded");

            PushSchedulerSettings1OnClosedValve = AddDeviceValue<PushSchedulerExecutionTime>("PushSchedulerSettings1OnClosedValve");
            PushSchedulerSettings2OnClosedValve = AddDeviceValue<PushSchedulerExecutionTime>("PushSchedulerSettings2OnClosedValve");
            PushSchedulerSettings3OnClosedValve = AddDeviceValue<PushSchedulerExecutionTime>("PushSchedulerSettings3nClosedValve");
            PushSchedulerSettings4OnClosedValve = AddDeviceValue<PushSchedulerExecutionTime>("PushSchedulerSettings4OnClosedValve");
            PushSetupRandomisationStartIntervalOnClosedValve = AddDeviceValue<TimeSpan?>("PushSetupRandomisationStartIntervalOnClosedValve");

            PushSchedulerSettings1OnOpenedValve = AddDeviceValue<PushSchedulerExecutionTime>("PushSchedulerSettings1OnOpenedValve");
            PushSchedulerSettings2OnOpenedValve = AddDeviceValue<PushSchedulerExecutionTime>("PushSchedulerSettings2OnOpenedValve");
            PushSchedulerSettings3OnOpenedValve = AddDeviceValue<PushSchedulerExecutionTime>("PushSchedulerSettings3OnOpenedValve");
            PushSchedulerSettings4OnOpenedValve = AddDeviceValue<PushSchedulerExecutionTime>("PushSchedulerSettings4OnOpenedValve");
            PushSetupRandomisationStartIntervalOnOpenedValve = AddDeviceValue<TimeSpan?>("PushSetupRandomisationStartIntervalOnOpenedValve");

            PushSchedulerSettings1OnOrphanState = AddDeviceValue<PushSchedulerExecutionTime>("PushSchedulerSettings1OnOrphanState");
            PushSchedulerSettings2OnOrphanState = AddDeviceValue<PushSchedulerExecutionTime>("PushSchedulerSettings2OnOrphanState");
            PushSchedulerSettings3OnOrphanState = AddDeviceValue<PushSchedulerExecutionTime>("PushSchedulerSettings3OnOrphanState");
            PushSchedulerSettings4OnOrphanState = AddDeviceValue<PushSchedulerExecutionTime>("PushSchedulerSettings4OnOrphanState");
            PushSetupRandomisationStartIntervalOnOrphanState = AddDeviceValue<TimeSpan?>("PushSetupRandomisationStartIntervalOnOrphanState");

            PushSchedulerSettings1OnBillingState = AddDeviceValue<PushSchedulerExecutionTime>("PushSchedulerSettings1OnBillingState");
            PushSchedulerSettings2OnBillingState = AddDeviceValue<PushSchedulerExecutionTime>("PushSchedulerSettings2OnBillingState");
            PushSchedulerSettings3OnBillingState = AddDeviceValue<PushSchedulerExecutionTime>("PushSchedulerSettings3OnBillingState");
            PushSchedulerSettings4OnBillingState = AddDeviceValue<PushSchedulerExecutionTime>("PushSchedulerSettings4OnBillingState");
            PushSetupRandomisationStartIntervalOnBillingState = AddDeviceValue<TimeSpan?>("PushSetupRandomisationStartIntervalOnBillingState");

            NumberOfActivations = AddDeviceValue<uint>("NumberOfActivations");
            TotalTimeOfActivity = AddDeviceValue<uint>("TotalTimeOfActivity");
            NumberOfNetworkRegistrations = AddDeviceValue<uint>("NumberOfNetworkRegistrations");
            TotalTimeSpentInNetworkRegistration = AddDeviceValue<uint>("TotalTimeSpentInNetworkRegistration");
            NumberOfSentBytes = AddDeviceValue<uint>("NumberOfSentBytes");
            NumberOfReceivedBytes = AddDeviceValue<uint>("NumberOfReceivedBytes");
            NumberOfReceivedFirmwarePacket = AddDeviceValue<uint>("NumberOfReceivedFirmwarePacket");
            TotalTimeSpentInPaging = AddDeviceValue<uint>("TotalTimeSpentInPaging");
            TotalTimeSpentInDeepSleep = AddDeviceValue<uint>("TotalTimeSpentInDeepSleep");
            GsmStatusComTestDetailResult = AddDeviceValue<uint>("GsmStatusComTestDetailResult");

            PP4NetworkStatus = AddDeviceValue<UniTSPP4NetworkStatusModeFlags>("PP4NetworkStatus");

            LteEcl = AddDeviceValue<int?>("LteEcl");
            LteQualityOfService = AddDeviceValue<LTEQualityOfService>("LteQualityOfService");

            SacCommunicationTestWithCommunicationParameterManualDelay = AddDeviceValue<ushort?>("SacCommunicationTestWithCommunicationParameterManualDelay");
            SacCommunicationTestWithCommunicationParameterManualPushIndex = AddDeviceValue<byte?>("SacCommunicationTestWithCommunicationParameterManualPushIndex");
        }

        public virtual IDeviceValue<T> AddDeviceValue<T>(string propertyName)
        {
            DeviceValue<T> dv = new DeviceValue<T>(null, propertyName, true);
            _values.Add(dv);
            return dv;
        }

        public IDeviceValue this[string propertyName]
        {
            get
            {
                return _values.FirstOrDefault(x => x.PropertyName == propertyName);
            }
        }

        public IEnumerator<IDeviceValue> GetEnumerator()
        {
            return _values.GetEnumerator();
        }

        IEnumerator IEnumerable.GetEnumerator()
        {
            return this.GetEnumerator();
        }

        public IDeviceValue<string> AssociatedMeterSerialNumber { get; protected set; }

        public IDeviceValue<string> DeviceClass { get; protected set; }

        public IDeviceValue<string> Disco { get; protected set; }

        public IDeviceValue<DeviceAssociationType> FirmwareUpdateModality { get; protected set; }
        public IDeviceValue<List<PreProtectedInfo>> FirmwareInitiatePreProtectedMessages { get; protected set; }
        public IDeviceValue<string> FirmwareImagePathFileName { get; protected set; }
        public IDeviceValue<byte[]> FirmwareImageKDL { get; protected set; }
        public IDeviceValue<byte[]> FirmwareImageHashTag { get; protected set; }
        public IDeviceValue<byte[]> FirmwareKeyC { get; protected set; }
        public IDeviceValue<FirmwareOperations> FirmwareOperation { get; protected set; }
        public IDeviceValue<MiniDLFirmwareImageInfo> FirmwareHImageInfo { get; protected set; }
        public IDeviceValue<MiniDLFirmwareImageInfo> FirmwareLImageInfo { get; protected set; }

        public static readonly ValueInfoPropertyChangedEventArgs StatusArgs = ValueInfoPropertyChangedEventArgs.Create<DeviceValues>(x => x.Status, false);
        public IDeviceValue<DeviceStatus> Status { get; protected set; }
        public IDeviceValue<CurrentDiagnosticsFlags> CurrentDiagnostics { get; protected set; }
        public IDeviceValue<CurrentDiagnosticsFlags> ModemCurrentDiagnostics { get; protected set; }

        public IDeviceValue<string> PLMN { get; protected set; }

        public IDeviceLocalTime LocalTime { get; protected set; }

        public IDeviceValue<bool> DaylightSavingsEnabled { get; protected set; }
        public IDeviceValue<KnownTimeZoneValues?> TimeZone { get; protected set; }

        public IDeviceValue<TimeSpan?> StartOfConventionalGasDay { get; protected set; }

        public IDeviceValue<bool> SACCommunicationEnabled { get; protected set; }

        public IDeviceValue<TimeSpan?> AwakeningTime1 { get; protected set; }
        public IDeviceValue<TimeSpan?> AwakeningTime2 { get; protected set; }
        public IDeviceValue<TimeSpan?> AwakeningTime3 { get; protected set; }
        public IDeviceValue<TimeSpan?> AwakeningTime4 { get; protected set; }
        public IDeviceValue<TimeSpan?> AwakeningTime5 { get; protected set; }
        public IEnumerable<IDeviceValue<TimeSpan?>> AwakeningTimes { get; protected set; }
        public IDeviceValue<int?> WakeUpDurationMinutes { get; protected set; }

        public IDeviceValue<TimeSpan?> PM1RandomAwakeningTime { get; protected set; }

        public IDeviceValue<string> Apn { get; protected set; }
        public IDeviceValue<string> Apn2 { get; protected set; }
        public IDeviceValue<string> Username { get; protected set; }
        public IDeviceValue<string> Username2 { get; protected set; }
        public IDeviceValue<string> Password { get; protected set; }
        public IDeviceValue<string> Password2 { get; protected set; }

        public IDeviceValue<string> IPAddress { get; protected set; }
        public IDeviceValue<string> Port { get; protected set; }
        public IDeviceValue<string> InternalIPAddress { get; protected set; }
        public IDeviceValue<string> InternalPort { get; protected set; }

        public IDeviceValue<string> SimPin { get; protected set; }
        public IDeviceValue<string> SimPin2 { get; protected set; }
        public IDeviceValue<string> SimTelephoneNumber { get; protected set; }
        public IDeviceValue<string> SimTelephoneNumber2 { get; protected set; }
        public IDeviceValue<string> ICCID { get; protected set; }
        public IDeviceValue<string> ICCID2 { get; protected set; }
        public IDeviceValue<bool> IsSimOnChip { get; protected set; }

        public IDeviceValue<RemoteClient> Client1 { get; protected set; }
        public IDeviceValue<RemoteClient> Client2 { get; protected set; }

        public IDeviceValue<double> InstantGSMSignalDB { get; protected set; }
        public IDeviceValue<short> GSMSignal { get; protected set; }
        public IDeviceValue<string> PP3CellInfo { get; protected set; }
        public IDeviceValue<UniTSPM1NetworkStatusModeFlags> PM1NetworkStatus { get; protected set; }
        public IDeviceValue<byte> MaxDurationMinutes { get; protected set; }
        public IDeviceValue<byte> InterPacketDelay { get; protected set; }

        public IDeviceValue<GsmStatus> GsmStatus { get; protected set; }
        public IDeviceValue<ModemNetworkStatus> ModemNetworkStatus { get; protected set; }

        public IDeviceValue<ModemStatus> ModemStatus { get; protected set; }

        public IDeviceValue<PhysicalChannels?> RFChannel { get; protected set; }

        public IDeviceValue<PhysicalChannelInformationPlan> PhysicalChannelInformationPlan { get; protected set; }
        public IDeviceValue<PhysicalChannelInformationPlan> PhysicalChannelInformationPlan2 { get; protected set; }
        public IDeviceValue<PhysicalChannelInformationPlan> PhysicalChannelInformationPlan3 { get; protected set; }
        public IDeviceValue<PhysicalChannelInformationPlan> PhysicalChannelInformationPlan4 { get; protected set; }
        public IDeviceValue<PhysicalChannelInformationPlan> PhysicalChannelInformationPlan5 { get; protected set; }
        public IDeviceValue<PhysicalChannelInformationPlan> PhysicalChannelInformationPlan6 { get; protected set; }

        public IDeviceValue<PM1PowerLevel> PM1TransmittingERPower { get; protected set; }
        public IDeviceValue<PM1PowerLevel> PM1TransmittingERPower2 { get; protected set; }
        public IDeviceValue<PM1PowerLevel> PM1TransmittingERPower3 { get; protected set; }
        public IDeviceValue<PM1PowerLevel> PM1TransmittingERPower4 { get; protected set; }
        public IDeviceValue<PM1PowerLevel> PM1TransmittingERPower5 { get; protected set; }
        public IDeviceValue<PM1PowerLevel> PM1TransmittingERPower6 { get; protected set; }

        public IDeviceValue<PM1AffiliationModality> PM1AffiliationModality { get; protected set; }

        public IDeviceValue<BatteryInfo> Battery0 { get; protected set; }
        public IDeviceValue<BatteryInfo> Battery1 { get; protected set; }
        public IDeviceValue<BatteryInfo> BatteryM1 { get; protected set; }
        public IDeviceValue<BatteryInfo> BatteryM2 { get; protected set; }
        public IDeviceValue<BatteryInfo> BatteryM3 { get; protected set; }
        public IDeviceValue<BatteryInfo> BatteryM4 { get; protected set; }
        public IDeviceValue<BatteryChangeSettings> BatteryChangeSettings { get; protected set; }

        public IDeviceValue<double> VE { get; protected set; }
        public IDeviceValue<double> VME { get; protected set; }
        public IDeviceValue<double> QB { get; protected set; }
        public IDeviceValue<double> QM { get; protected set; }
        public IDeviceValue<double> VM { get; protected set; }
        public IDeviceValue<double> VB { get; protected set; }
        public IDeviceValue<double> AverageHourConvertedFlow { get; protected set; }
        public IDeviceValue<double> AverageHourNotConvertedFlow { get; protected set; }
        public IDeviceValue<double> AverageHourPressure { get; protected set; }
        public IDeviceValue<double> AverageHourTemp { get; protected set; }
        public IDeviceValue<double> CurrentPressure { get; protected set; }
        public IDeviceValue<double> CurrentTemp { get; protected set; }

        public IDeviceValue<bool> ValveOutputState { get; protected set; }
        public IDeviceValue<ValveControlStateValues?> ValveControlState { get; protected set; }

        public IDeviceValue<bool> ValveClosedDueToCommunicationAbsenceForFewDays { get; protected set; }
        public IDeviceValue<bool> ValveClosedDueToFewTamperingAttempts { get; protected set; }
        public IDeviceValue<bool> ValveClosedDueToBatteryLevelBelowDefinedValue { get; protected set; }
        public IDeviceValue<bool> ValveClosedDueToUnauthorizedBatteryChange { get; protected set; }
        public IDeviceValue<bool> ValveClosedDueToBatteryChangeTimeExceededMaximumLimit { get; protected set; }
        public IDeviceValue<bool> ValveClosedDueToMeasuringSystemFault { get; protected set; }
        public IDeviceValue<bool> ValveClosedDueToRemoteOrLocalCommand { get; protected set; }
        public IDeviceValue<bool> ValveMustBeClosedWhenCommAbsenceForAConfigurableTime { get; protected set; }
        public IDeviceValue<ushort?> ValveNumberOfDaysWithoutCommsThreshold { get; protected set; }
        public IDeviceValue<bool> ValveMustBeClosedWhenTamperingAttemptsAboveThreshold { get; protected set; }
        public IDeviceValue<uint?> ValveTamperingAttemptsThreshold { get; protected set; }
        public IDeviceValue<bool> ValveMustBeClosedWhenCriticalBatteryLevel { get; protected set; }
        public IDeviceValue<bool> ValveMustBeClosedWhenUnauthorizedBatteryChange { get; protected set; }
        public IDeviceValue<bool> ValveMustBeClosedWhenTooLongBatteryChange { get; protected set; }
        public IDeviceValue<bool> ValveMustBeClosedWhenMeasuringSystemFault { get; protected set; }
        public IDeviceValue<bool> ValveCannotBeClosedOnSpecialDays { get; protected set; }
        public IDeviceValue<bool> ValveMustBeClosedWhenTamperingEvent { get; protected set; }
        public IDeviceValue<bool> ValveMustBeClosedWhenOverflowEvent { get; protected set; }
        public IDeviceValue<bool> ValveMustBeClosedWhenBackflowEvent { get; protected set; }
        public IDeviceValue<bool> ValveMustBeClosedWhenBatteryLowEvent { get; protected set; }
        public IDeviceValue<bool> ValvePINNeededForOpening { get; protected set; }
        public IDeviceValue<ushort> ValveEnablePin { get; protected set; }
        public IDeviceValue<bool> ValveMandatoryTestOnLossInOpening { get; protected set; }

        public IDeviceValue<ushort?> LeakageTestDuration { get; protected set; }
        public IDeviceValue<ushort?> LeakageGasFlow { get; protected set; }

        public IDeviceValue<List<DailyLoadProfileCaptureObjects>> DailyLoadProfileCaptureObjects { get; protected set; }
        public IDeviceValue<uint> DailyLoadProfileCount { get; protected set; }

        public IDeviceValue<List<MetrologicalEventLogBookCaptureObjects>> MetrologicalEventLogBookCaptureObjects { get; protected set; }
        public IDeviceValue<uint> MetrologicalEventLogBookEntriesInUse { get; protected set; }
        public IDeviceValue<uint> MetrologicalEventLogBookEntriesCount { get; protected set; }

        public IDeviceValue<List<EventLogBookCaptureObjects>> EventLogBookCaptureObjects { get; protected set; }
        public IDeviceValue<uint> EventLogBookEntriesInUse { get; protected set; }
        public IDeviceValue<uint> EventLogBookEntriesCount { get; protected set; }

        public IDeviceValue<List<EnrollingCaptureObjects>> NotEnrolledDetectedListCaptureObjects { get; protected set; }
        public IDeviceValue<uint> NotEnrolledDetectedListEntriesInUse { get; protected set; }
        public IDeviceValue<uint> NotEnrolledDetectedListEntriesCount { get; protected set; }

        public IDeviceValue<List<EnrollingCaptureObjects>> EnrolledDetectedListCaptureObjects { get; protected set; }
        public IDeviceValue<uint> EnrolledDetectedListEntriesInUse { get; protected set; }
        public IDeviceValue<uint> EnrolledDetectedListEntriesCount { get; protected set; }

        public IDeviceValue<List<EnrollingCaptureObjects>> WhiteListCaptureObjects { get; protected set; }
        public IDeviceValue<uint> WhiteListEntriesInUse { get; protected set; }
        public IDeviceValue<uint> WhiteListEntriesCount { get; protected set; }

        public IDeviceValue<List<EnrollingCaptureObjects>> BlackListCaptureObjects { get; protected set; }
        public IDeviceValue<uint> BlackListEntriesInUse { get; protected set; }
        public IDeviceValue<uint> BlackListEntriesCount { get; protected set; }

        public IDeviceValue<bool> IsDiagnosticsToBeReset { get; protected set; }
        public IDeviceValue<bool> IsMetrologicalLogToBeReset { get; protected set; }
        public IDeviceValue<bool> IsEventLogToBeReset { get; protected set; }
        public IDeviceValue<bool> IsNotEnrolledListToBeReset { get; protected set; }
        public IDeviceValue<bool> IsEnrolledListToBeReset { get; protected set; }
        public IDeviceValue<bool> IsWhiteListToBeReset { get; protected set; }
        public IDeviceValue<bool> IsBlackListToBeReset { get; protected set; }

        public IDeviceValue<bool> IsDailyLoadProfileToBeDownloaded { get; protected set; }
        public IDeviceValue<bool> IsMetrologicalLogToBeDownloaded { get; protected set; }
        public IDeviceValue<bool> IsEventLogToBeDownloaded { get; protected set; }
        public IDeviceValue<bool> IsNotEnrolledListToBeDownloaded { get; protected set; }
        public IDeviceValue<bool> IsEnrolledListToBeDownloaded { get; protected set; }
        public IDeviceValue<bool> IsWhiteListToBeDownloaded { get; protected set; }
        public IDeviceValue<bool> IsBlackListToBeDownloaded { get; protected set; }
        public IDeviceValue<bool> IsLogSlave3ToBeDownloaded { get; protected set; }
        public IDeviceValue<bool> IsLogSlave4ToBeDownloaded { get; protected set; }
        public IDeviceValue<bool> IsLogSlave5ToBeDownloaded { get; protected set; }
        public IDeviceValue<bool> IsAlarmsDatabaseToBeDownloaded { get; protected set; }
        public IDeviceValue<bool> IsEventsDatabaseToBeDownloaded { get; protected set; }
        public IDeviceValue<bool> IsTraceHourPressureToBeDownloaded { get; protected set; }
        public IDeviceValue<bool> IsTraceHourTempToBeDownloaded { get; protected set; }
        public IDeviceValue<bool> IsTraceHourNonConvertedFlowToBeDownloaded { get; protected set; }
        public IDeviceValue<bool> IsTraceHourConvertedFlowToBeDownloaded { get; protected set; }

        public IDeviceValue<bool> IsStandardEventsToBeDownloaded { get; protected set; }
        public IDeviceValue<bool> IsPowerContractEventsToBeDownloaded { get; protected set; }
        public IDeviceValue<bool> IsFirmwareEventsToBeDownloaded { get; protected set; }
        public IDeviceValue<bool> IsSynchronizationEventsToBeDownloaded { get; protected set; }
        public IDeviceValue<bool> IsConfigurationEventsToBeDownloaded { get; protected set; }
        public IDeviceValue<bool> IsDisconnectControlEventsToBeDownloaded { get; protected set; }
        public IDeviceValue<bool> IsPowerFailuresEventsToBeDownloaded { get; protected set; }
        public IDeviceValue<bool> IsQualityOfServiceEventsToBeDownloaded { get; protected set; }
        public IDeviceValue<bool> IsFraudEventsToBeDownloaded { get; protected set; }
        public IDeviceValue<bool> IsDemandManagementEventsToBeDownloaded { get; protected set; }
        public IDeviceValue<bool> IsCommonEventsToBeDownloaded { get; protected set; }

        public IDeviceValue<DownloadedMeterTrace> TraceQmH { get; protected set; }
        public IDeviceValue<DownloadedMeterTrace> TraceQbH { get; protected set; }
        public IDeviceValue<DownloadedMeterTrace> TracePH { get; protected set; }
        public IDeviceValue<DownloadedMeterTrace> TraceTH { get; protected set; }

        public IDeviceValue<CtrDownloadedMeterEvents> CtrMetrologicalEvents { get; protected set; }

        public IDeviceValue<List<DeviceOperationType>> CloningOperations { get; protected set; }
        public IDeviceValue<CloneConfigurationMode> CloneConfigurationMode { get; protected set; }
        public IDeviceValue<string> CloneFilePath { get; protected set; }

        public IDeviceValue<DeviceIMSetupPermissions?> IMSetupPermissions { get; protected set; }

        public IMiniDLDeviceValues MiniDL { get; protected set; }

        public IEnigmaDeviceValues Enigma { get; protected set; }

        public IJanzDeviceValues Janz { get; protected set; }

        public IDeviceValue<float> PulseWeightVM { get; protected set; }

        public IDeviceValue<Calibro> AssociatedMeterSize { get; protected set; }

        public IDeviceValue<float> CO2CTR { get; protected set; }

        public IDeviceValue<float> H2CTR { get; protected set; }

        public IDeviceValue<float> PCSCTR { get; protected set; }

        public IDeviceValue<float> DGasCTR { get; protected set; }

        public IDeviceValue<uint?> PushFrequency1 { get; protected set; }
        public IDeviceValue<uint?> PushFrequency2 { get; protected set; }

        public IDeviceValue<double> ActiveEnergyImport { get; protected set; }
        public IDeviceValue<double> ActiveEnergyExport { get; protected set; }
        public IDeviceValue<double> ReactiveEnergyQI { get; protected set; }
        public IDeviceValue<double> ReactiveEnergyQII { get; protected set; }
        public IDeviceValue<double> ReactiveEnergyQIII { get; protected set; }
        public IDeviceValue<double> ReactiveEnergyQIV { get; protected set; }
        public IDeviceValue<double> MaximumDemandActivePowerImport { get; protected set; }
        public IDeviceValue<double> MaximumDemandActivePowerExport { get; protected set; }
        public IDeviceValue<double> InstantaneousActivePowerImport { get; protected set; }
        public IDeviceValue<double> InstantaneousActivePowerExport { get; protected set; }

        public IDeviceValue<DeviceReadingsSearchResult> TraceEnergySamples { get; protected set; }
        public IDeviceValue<DeviceReadingsSearchResult> MonthlyEnergySamples { get; protected set; }
        public IDeviceValue<DeviceReadingsSearchResult> DailyEnergySamples { get; protected set; }

        public IDeviceValue<DeviceEventsSearchResult> StandardEventsSearchResult { get; protected set; }
        public IDeviceValue<uint> StandardEventLogEntriesInUse { get; protected set; }
        public IDeviceValue<uint> StandardEventLogEntriesCount { get; protected set; }

        public IDeviceValue<DeviceEventsSearchResult> PowerContractEventsSearchResult { get; protected set; }
        public IDeviceValue<uint> PowerContractEventEntriesInUse { get; protected set; }
        public IDeviceValue<uint> PowerContractEventEntriesCount { get; protected set; }

        public IDeviceValue<DeviceEventsSearchResult> FirmwareEventsSearchResult { get; protected set; }
        public IDeviceValue<uint> FirmwareEventEntriesInUse { get; protected set; }
        public IDeviceValue<uint> FirmwareEventEntriesCount { get; protected set; }

        public IDeviceValue<DeviceEventsSearchResult> SynchronizationEventsSearchResult { get; protected set; }
        public IDeviceValue<uint> SynchronizationEventEntriesInUse { get; protected set; }
        public IDeviceValue<uint> SynchronizationEventEntriesCount { get; protected set; }

        public IDeviceValue<DeviceEventsSearchResult> ConfigurationEventsSearchResult { get; protected set; }
        public IDeviceValue<uint> ConfigurationEventEntriesInUse { get; protected set; }
        public IDeviceValue<uint> ConfigurationEventEntriesCount { get; protected set; }

        public IDeviceValue<DeviceEventsSearchResult> DisconnectControlEventsSearchResult { get; protected set; }
        public IDeviceValue<uint> DisconnectControlEventEntriesInUse { get; protected set; }
        public IDeviceValue<uint> DisconnectControlEventEntriesCount { get; protected set; }

        public IDeviceValue<DeviceEventsSearchResult> PowerQualityEventsSearchResult { get; protected set; }
        public IDeviceValue<uint> PowerQualityEventEntriesInUse { get; protected set; }
        public IDeviceValue<uint> PowerQualityEventEntriesCount { get; protected set; }

        public IDeviceValue<DeviceEventsSearchResult> FinishedPowerQualityEventsSearchResult { get; protected set; }
        public IDeviceValue<uint> FinishedPowerEventQualityEntriesInUse { get; protected set; }
        public IDeviceValue<uint> FinishedPowerEventQualityEntriesCount { get; protected set; }

        public IDeviceValue<DeviceEventsSearchResult> FraudDetectionEventsSearchResult { get; protected set; }
        public IDeviceValue<uint> FraudDetectionEventEntriesInUse { get; protected set; }
        public IDeviceValue<uint> FraudDetectionEventEntriesCount { get; protected set; }

        public IDeviceValue<DeviceEventsSearchResult> DemandManagementEventsSearchResult { get; protected set; }
        public IDeviceValue<uint> DemandManagementEventEntriesInUse { get; protected set; }
        public IDeviceValue<uint> DemandManagementEventEntriesCount { get; protected set; }

        public IDeviceValue<DeviceEventsSearchResult> CommonEventsSearchResult { get; protected set; }
        public IDeviceValue<uint> CommonEventEntriesInUse { get; protected set; }
        public IDeviceValue<uint> CommonEventEntriesCount { get; protected set; }

        public IDeviceValue<DeviceEventsSearchCriteria> LastDeviceEventsSearchCriteria { get; protected set; }

        public IDeviceValue<uint?> TraceLoadProfilePeriod { get; protected set; }

        public IDeviceValue<bool> IsMonthlyLoadProfileToBeDownloaded { get; protected set; }
        public IDeviceValue<bool> IsTraceLoadProfileToBeDownloaded { get; protected set; }

        public IDeviceValue<PushSchedulerExecutionTime> PushSchedulerSettings1OnClosedValve { get; protected set; }
        public IDeviceValue<PushSchedulerExecutionTime> PushSchedulerSettings2OnClosedValve { get; protected set; }
        public IDeviceValue<PushSchedulerExecutionTime> PushSchedulerSettings3OnClosedValve { get; protected set; }
        public IDeviceValue<PushSchedulerExecutionTime> PushSchedulerSettings4OnClosedValve { get; protected set; }
        public IDeviceValue<TimeSpan?> PushSetupRandomisationStartIntervalOnClosedValve { get; protected set; }

        public IDeviceValue<PushSchedulerExecutionTime> PushSchedulerSettings1OnOpenedValve { get; protected set; }
        public IDeviceValue<PushSchedulerExecutionTime> PushSchedulerSettings2OnOpenedValve { get; protected set; }
        public IDeviceValue<PushSchedulerExecutionTime> PushSchedulerSettings3OnOpenedValve { get; protected set; }
        public IDeviceValue<PushSchedulerExecutionTime> PushSchedulerSettings4OnOpenedValve { get; protected set; }
        public IDeviceValue<TimeSpan?> PushSetupRandomisationStartIntervalOnOpenedValve { get; protected set; }

        public IDeviceValue<PushSchedulerExecutionTime> PushSchedulerSettings1OnOrphanState { get; protected set; }
        public IDeviceValue<PushSchedulerExecutionTime> PushSchedulerSettings2OnOrphanState { get; protected set; }
        public IDeviceValue<PushSchedulerExecutionTime> PushSchedulerSettings3OnOrphanState { get; protected set; }
        public IDeviceValue<PushSchedulerExecutionTime> PushSchedulerSettings4OnOrphanState { get; protected set; }
        public IDeviceValue<TimeSpan?> PushSetupRandomisationStartIntervalOnOrphanState { get; protected set; }

        public IDeviceValue<PushSchedulerExecutionTime> PushSchedulerSettings1OnBillingState { get; protected set; }
        public IDeviceValue<PushSchedulerExecutionTime> PushSchedulerSettings2OnBillingState { get; protected set; }
        public IDeviceValue<PushSchedulerExecutionTime> PushSchedulerSettings3OnBillingState { get; protected set; }
        public IDeviceValue<PushSchedulerExecutionTime> PushSchedulerSettings4OnBillingState { get; protected set; }
        public IDeviceValue<TimeSpan?> PushSetupRandomisationStartIntervalOnBillingState { get; protected set; }

        public IDeviceValue<uint> NumberOfActivations { get; protected set; }
        public IDeviceValue<uint> TotalTimeOfActivity { get; protected set; }
        public IDeviceValue<uint> NumberOfNetworkRegistrations { get; protected set; }
        public IDeviceValue<uint> TotalTimeSpentInNetworkRegistration { get; protected set; }
        public IDeviceValue<uint> NumberOfSentBytes { get; protected set; }
        public IDeviceValue<uint> NumberOfReceivedBytes { get; protected set; }
        public IDeviceValue<uint> NumberOfReceivedFirmwarePacket { get; protected set; }
        public IDeviceValue<uint> TotalTimeSpentInPaging { get; protected set; }
        public IDeviceValue<uint> TotalTimeSpentInDeepSleep { get; protected set; }
        public IDeviceValue<uint> GsmStatusComTestDetailResult { get; protected set; }

        public IDeviceValue<UniTSPP4NetworkStatusModeFlags> PP4NetworkStatus { get; protected set; }

        public IDeviceValue<int?> LteEcl { get; protected set; }
        public IDeviceValue<LTEQualityOfService> LteQualityOfService { get; protected set; }

        public IDeviceValue<ushort?> SacCommunicationTestWithCommunicationParameterManualDelay { get; protected set; }
        public IDeviceValue<byte?> SacCommunicationTestWithCommunicationParameterManualPushIndex { get; protected set; }
    }
}