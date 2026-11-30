using DBEnum;
using RETIAMM.BL.Settings;
using RETIAMM.BL.WorkOrder;
using RETIAMM.Common;
using RETIAMM.Common.Extensions;
using RETIAMM.Common.Helpers;
using RETIAMM.Common.IValue;
using RETIAMM.Common.Observable;
using RETIAMM.Contracts;
using RETIAMM.Contracts.Devices;
using RETIAMM.Contracts.WorkOrder;
using RETIAMM.CustomUI;
using RETIAMM.MVVM.Helpers;
using RETIAMM.WorkOrder;
using System;
using System.Linq;
using CommResources = RETIAMM.Resources.Comm.ResourcesHelper;
using ContractsResources = RETIAMM.Resources.Contracts.ResourcesHelper;

namespace RETIAMM.Device.ViewModels.Meter
{
    public class DeviceMainForMeterViewModel : DeviceActivityReadBaseViewModel
    {
        public bool Connected { get; protected set; }
        public DeviceValueInfo<string> GeneralDiagnostics { get; protected set; }
        public DeviceValueInfo<string> Model { get; protected set; }
        public DeviceValueInfo<string> SerialNumber { get; protected set; }
        public DeviceValueInfo<string> AssociatedMeterSerialNumber { get; protected set; }

        public DeviceValueInfo<string> Calibro { get; protected set; }

        public DeviceValueInfo<string> MeteringPointID { get; protected set; }

        public DeviceValueInfo<string> Disco { get; protected set; }
        public DeviceValueInfo<string> FirmwareVersion { get; protected set; }
        public DeviceValueInfo<string> MetrologicalFirmwareVersion { get; protected set; }
        public DeviceValueInfo<string> NonMetrologicalFirmwareVersion { get; protected set; }
        public DeviceValueInfo<bool> DaylightSavingsEnabled { get; protected set; }
        public DeviceValueInfo<DateTime?> LocalTime { get; protected set; }
        public DeviceValueInfo<string> TimeZone { get; protected set; }
        public DeviceValueInfo<DeviceStatus> DeviceStatus { get; protected set; }
        public DeviceValueInfo<string> MetrologicalEventLogBookEntriesInUse { get; protected set; }
        public DeviceValueInfo<string> EventLogBookEntriesInUse { get; protected set; }
        public DeviceValueInfo<TimeSpan?> StartOfConventionalGasDay { get; protected set; }

        public DeviceValueInfo<double> VE { get; protected set; }
        public DeviceValueInfo<double> VME { get; protected set; }
        public DeviceValueInfo<double> QB { get; protected set; }
        public DeviceValueInfo<double> QM { get; protected set; }
        public DeviceValueInfo<double> VB { get; protected set; }
        public DeviceValueInfo<double> VM { get; protected set; }

        public DeviceValueInfo<double> ActiveEnergyImport { get; protected set; }
        public DeviceValueInfo<double> ActiveEnergyExport { get; protected set; }
        public DeviceValueInfo<double> ReactiveEnergyQI { get; protected set; }
        public DeviceValueInfo<double> ReactiveEnergyQII { get; protected set; }
        public DeviceValueInfo<double> ReactiveEnergyQIII { get; protected set; }
        public DeviceValueInfo<double> ReactiveEnergyQIV { get; protected set; }
        public DeviceValueInfo<double> MaxDemandActivePowerImport { get; protected set; }
        public DeviceValueInfo<double> MaxDemandActivePowerExport { get; protected set; }
        public DeviceValueInfo<double> InstantaneousActivePowerImport { get; protected set; }
        public DeviceValueInfo<double> InstantaneousActivePowerExport { get; protected set; }

        public DeviceValueInfo<double> AverageHourConvertedFlow { get; protected set; }
        public DeviceValueInfo<double> AverageHourNotConvertedFlow { get; protected set; }
        public DeviceValueInfo<double> AverageHourPressure { get; protected set; }
        public DeviceValueInfo<double> AverageHourTemp { get; protected set; }
        public DeviceValueInfo<double> CurrentPressure { get; protected set; }
        public DeviceValueInfo<double> CurrentTemp { get; protected set; }

        public DeviceValueInfo<bool> ValveOutputState { get; protected set; }
        public DeviceValueInfo<ValveControlStateValues?> ValveControlState { get; protected set; }

        public DeviceValueInfo<bool> ValveClosedDueToCommunicationAbsenceForFewDays { get; protected set; }
        public DeviceValueInfo<bool> ValveClosedDueToFewTamperingAttempts { get; protected set; }
        public DeviceValueInfo<bool> ValveClosedDueToBatteryLevelBelowDefinedValue { get; protected set; }
        public DeviceValueInfo<bool> ValveClosedDueToUnauthorizedBatteryChange { get; protected set; }
        public DeviceValueInfo<bool> ValveClosedDueToBatteryChangeTimeExceededMaximumLimit { get; protected set; }
        public DeviceValueInfo<bool> ValveClosedDueToMeasuringSystemFault { get; protected set; }
        public DeviceValueInfo<bool> ValveClosedDueToRemoteOrLocalCommand { get; protected set; }

        public DeviceValueInfo<long?> Battery0RemainingUseTime { get; protected set; }
        public DeviceValueInfo<long?> Battery1RemainingUseTime { get; protected set; }
        public DeviceValueInfo<long?> BatteryM1RemainingUseTime { get; protected set; }
        public DeviceValueInfo<long?> BatteryM2RemainingUseTime { get; protected set; }
        public DeviceValueInfo<long?> BatteryM3RemainingUseTime { get; protected set; }
        public DeviceValueInfo<long?> BatteryM4RemainingUseTime { get; protected set; }

        public DeviceValueInfo<double> InstantGSMSignalDB { get; protected set; }
        public DeviceValueInfo<bool> SACCommunicationEnabled { get; protected set; }
        public DeviceValueInfo<string> PP3CellInfo { get; protected set; }
        public DeviceValueInfo<bool> PM1RFMode { get; protected set; }
        public DeviceValueInfo<bool> PM1IsOrfano { get; protected set; }
        public DeviceValueInfo<bool> ModemStatus { get; protected set; }

        public DeviceValueInfo<bool> ClockSynchronizationFailed { get; protected set; }
        public DeviceValueInfo<bool> MetrologicalEventLogComplete { get; protected set; }
        public DeviceValueInfo<bool> MetrologicalEventLogEqualOrMoreThan90Percent { get; protected set; }
        public DeviceValueInfo<bool> MeasurementAlgorithmInError { get; protected set; }
        public DeviceValueInfo<bool> GenericFailureOrSevereSoftwareError { get; protected set; }
        public DeviceValueInfo<bool> OverOrReverseFlow { get; protected set; }
        public DeviceValueInfo<bool> MemoryError { get; protected set; }
        public DeviceValueInfo<bool> BatteryLevelLessThan10Percent { get; protected set; }
        public DeviceValueInfo<bool> BatteryLevelCritical { get; protected set; }
        public DeviceValueInfo<bool> TamperingDetected { get; protected set; }
        public DeviceValueInfo<bool> ValveError { get; protected set; }
        public DeviceValueInfo<bool> Sync { get; protected set; }
        public DeviceValueInfo<bool> ValveCloseWithLeak { get; protected set; }
        public DeviceValueInfo<bool> NoCurrentDiagnosticsIssues { get; protected set; }

        public DeviceValueInfo<string> NotEnrolledDetectedListEntriesInfo { get; protected set; }
        public DeviceValueInfo<string> EnrolledDetectedListEntriesInfo { get; protected set; }
        public DeviceValueInfo<string> WhiteListEntriesInfo { get; protected set; }

        public DeviceValueInfo<string> PM1TransmittingERPower { get; protected set; }

        public DeviceValueInfo<string> RFChannel { get; protected set; }

        public DeviceValueInfo<bool> PowerMainPowerOutage { get; protected set; }

        public DeviceValueInfo<bool> NoConnectionWithConverter { get; protected set; }

        public DeviceValueInfo<bool> MisalignedClock { get; protected set; }

        public DeviceValueInfo<bool> ConverterAlarm { get; protected set; }

        public DeviceValueInfo<bool> TempOutOfRange { get; protected set; }

        public DeviceValueInfo<bool> PressureOutOfRange { get; protected set; }

        public DeviceValueInfo<bool> FlowOutOfRange { get; protected set; }

        public DeviceValueInfo<bool> ValveErrorClosing { get; protected set; }

        public DeviceValueInfo<bool> ValveErrorOpening { get; protected set; }

        public DeviceValueInfo<bool> GeneralAlarm { get; set; }

        public DeviceValueInfo<string> ModemNetworkStatus { get; protected set; }

        public DeviceValueInfo<bool> PP4ModemStatus { get; protected set; }

        public DeviceValueInfo<bool> NetworkStatusCommunicationSession { get; set; }

        public DeviceValueInfo<bool> NetworkStatusConnectionState { get; set; }

        public DeviceValueInfo<bool> NetworkStatusOrphanState { get; set; }

        public DeviceValueInfo<string> NetworkStatusStrategy { get; set; }

        public DeviceValueInfo<string> LteEcl { get; set; }

        public DeviceValueInfo<string> LteRSRP { get; set; }

        public DeviceValueInfo<string> LteRSRQ { get; set; }

        /*

        public DeviceValueInfo<bool> SocketOpeningError { get; protected set; }

        public DeviceValueInfo<bool> SIMCardLock { get; protected set; }

        public DeviceValueInfo<bool> IncorrectPIN { get; protected set; }

        public DeviceValueInfo<bool> NetworkNotFound { get; protected set; }

        public DeviceValueInfo<bool> ModemClockSynchronizationFailed { get; protected set; }

        public DeviceValueInfo<bool> EventLogComplete { get; protected set; }

        public DeviceValueInfo<bool> EventLogEqualOrMoreThan90Percent { get; protected set; }

        public DeviceValueInfo<bool> FCFWCRCError { get; protected set; }

        public DeviceValueInfo<bool> FCParametersCRCError { get; protected set; }

        public DeviceValueInfo<bool> ParamLogFull { get; protected set; }

        public DeviceValueInfo<bool> ParamLog90Percent { get; protected set; }

        public DeviceValueInfo<bool> DatabaseCorrupt { get; protected set; }

        public DeviceValueInfo<bool> IncorrectRemoteIP { get; protected set; }

        public DeviceValueInfo<bool> GSMGPRSRegistrationFailure { get; protected set; }

        public DeviceValueInfo<bool> IncorrectRemotePort { get; protected set; }

        public DeviceValueInfo<bool> NoRegistration { get; protected set; }

        public DeviceValueInfo<bool> OtherSIMCardError { get; protected set; }

        public DeviceValueInfo<bool> IncorrectPassword { get; protected set; }

        public DeviceValueInfo<bool> CCMBTimeSyncError { get; protected set; }

        public DeviceValueInfo<bool> OtherNetworkFailures { get; protected set; }

        public DeviceValueInfo<bool> NetworkNoConnection { get; protected set; }

        public DeviceValueInfo<bool> BlinkaAuthenticationFailure { get; protected set; }

        public DeviceValueInfo<bool> BlinkaError { get; protected set; }

        public DeviceValueInfo<bool> ExternalMemoryError { get; protected set; }

        public DeviceValueInfo<bool> SelfCheckWDT { get; protected set; }

        public DeviceValueInfo<bool> StackError { get; protected set; }

        public DeviceValueInfo<bool> NoModemDiagnosticsIssues { get; protected set; }

        */

        public DeviceMainForMeterViewModel(WorkOrderPerformViewModel parent)
            : base(parent, null, validateAfterUILoaded: false)
        {
        }

        protected override void Initialize()
        {
            Connected = false;

            Model = new DeviceValueInfo<string>(this, "Model", vi => new DeviceDefaultBehavior(vi));

            SerialNumber = new DeviceValueInfo<string>(this, "SerialNumber", vi => new DeviceDefaultBehavior(vi));

            AssociatedMeterSerialNumber = new DeviceValueInfo<string>(this, "AssociatedMeterSerialNumber", vi => new DeviceDefaultBehavior(vi));

            MeteringPointID = new DeviceValueInfo<string>(this, "MeteringPointID", vi => new DeviceDefaultBehavior(vi));

            Disco = new DeviceValueInfo<string>(this, "Disco", vi => new DeviceDefaultBehavior(vi));

            FirmwareVersion = new DeviceValueInfo<string>(this, "FirmwareVersion", vi => new DeviceDefaultBehavior(vi));
            MetrologicalFirmwareVersion = new DeviceValueInfo<string>(this, "MetrologicalFirmwareVersion", vi => new DeviceDefaultBehavior(vi));
            NonMetrologicalFirmwareVersion = new DeviceValueInfo<string>(this, "NonMetrologicalFirmwareVersion", vi => new DeviceDefaultBehavior(vi));

            DaylightSavingsEnabled = new DeviceValueInfo<bool>(this, "DaylightSavingsEnabled", vi => new DeviceDefaultBehavior(vi));

            LocalTime = new DeviceValueInfo<DateTime?>(this, "LocalTime", vi => new DeviceLocalTimeBehavior(vi));
            TimeZone = new DeviceValueInfo<string>(this, "TimeZone", vi => new DeviceDefaultBehavior(vi));

            DeviceStatus = new DeviceValueInfo<DeviceStatus>(this, "DeviceStatus", vi => new DeviceStatusBehavior(vi));

            MetrologicalEventLogBookEntriesInUse = new DeviceValueInfo<string>(this, "MetrologicalEventLogBookEntriesInUse", vi => new DeviceDefaultBehavior(vi));
            EventLogBookEntriesInUse = new DeviceValueInfo<string>(this, "EventLogBookEntriesInUse", vi => new DeviceDefaultBehavior(vi));

            VE = new DeviceValueInfo<double>(this, "VE", vi => new DeviceDefaultBehavior(vi));
            VME = new DeviceValueInfo<double>(this, "VME", vi => new DeviceDefaultBehavior(vi));

            QB = new DeviceValueInfo<double>(this, "QB", vi => new DeviceDefaultBehavior(vi));
            QM = new DeviceValueInfo<double>(this, "QM", vi => new DeviceDefaultBehavior(vi));
            VB = new DeviceValueInfo<double>(this, "VB", vi => new DeviceDefaultBehavior(vi));
            VM = new DeviceValueInfo<double>(this, "VM", vi => new DeviceDefaultBehavior(vi));


            ActiveEnergyImport = new DeviceValueInfo<double>(this, "ActiveEnergyImport", vi => new DeviceDefaultBehavior(vi));
            ActiveEnergyExport = new DeviceValueInfo<double>(this, "ActiveEnergyExport", vi => new DeviceDefaultBehavior(vi));
            ReactiveEnergyQI = new DeviceValueInfo<double>(this, "ReactiveEnergyQI", vi => new DeviceDefaultBehavior(vi));
            ReactiveEnergyQII = new DeviceValueInfo<double>(this, "ReactiveEnergyQII", vi => new DeviceDefaultBehavior(vi));
            ReactiveEnergyQIII = new DeviceValueInfo<double>(this, "ReactiveEnergyQIII", vi => new DeviceDefaultBehavior(vi));
            ReactiveEnergyQIV = new DeviceValueInfo<double>(this, "ReactiveEnergyQIV", vi => new DeviceDefaultBehavior(vi));
            MaxDemandActivePowerImport = new DeviceValueInfo<double>(this, "MaxDemandActivePowerImport", vi => new DeviceDefaultBehavior(vi));
            MaxDemandActivePowerExport = new DeviceValueInfo<double>(this, "MaxDemandActivePowerExport", vi => new DeviceDefaultBehavior(vi));
            InstantaneousActivePowerImport = new DeviceValueInfo<double>(this, "InstantaneousActivePowerImport", vi => new DeviceDefaultBehavior(vi));
            InstantaneousActivePowerExport = new DeviceValueInfo<double>(this, "InstantaneousActivePowerExport", vi => new DeviceDefaultBehavior(vi));

            AverageHourConvertedFlow = new DeviceValueInfo<double>(this, "AverageHourConvertedFlow", vi => new DeviceDefaultBehavior(vi));
            AverageHourNotConvertedFlow = new DeviceValueInfo<double>(this, "AverageHourNotConvertedFlow", vi => new DeviceDefaultBehavior(vi));
            AverageHourPressure = new DeviceValueInfo<double>(this, "AverageHourPressure", vi => new DeviceDefaultBehavior(vi));
            AverageHourTemp = new DeviceValueInfo<double>(this, "AverageHourTemp", vi => new DeviceDefaultBehavior(vi));
            CurrentPressure = new DeviceValueInfo<double>(this, "CurrentPressure", vi => new DeviceDefaultBehavior(vi));
            CurrentTemp = new DeviceValueInfo<double>(this, "CurrentTemp", vi => new DeviceDefaultBehavior(vi));

            StartOfConventionalGasDay = new DeviceValueInfo<TimeSpan?>(this, "StartOfConventionalGasDay", vi => new DeviceDefaultBehavior(vi));

            ValveOutputState = new DeviceValueInfo<bool>(this, "ValveOutputState", vi => new ValveOutputStateBehavior(vi));
            ValveControlState = new DeviceValueInfo<ValveControlStateValues?>(this, "ValveControlState", vi => new ValveControlStateBehavior(vi));

            ValveClosedDueToCommunicationAbsenceForFewDays = new DeviceValueInfo<bool>(this, "ValveClosedDueToCommunicationAbsenceForFewDays", vi => new CurrentDiagnosticsFlagBehavior(vi));

            ValveClosedDueToFewTamperingAttempts = new DeviceValueInfo<bool>(this, "ValveClosedDueToFewTamperingAttempts", vi => new CurrentDiagnosticsFlagBehavior(vi));

            ValveClosedDueToBatteryLevelBelowDefinedValue = new DeviceValueInfo<bool>(this, "ValveClosedDueToBatteryLevelBelowDefinedValue", vi => new CurrentDiagnosticsFlagBehavior(vi));

            ValveClosedDueToUnauthorizedBatteryChange = new DeviceValueInfo<bool>(this, "ValveClosedDueToUnauthorizedBatteryChange", vi => new CurrentDiagnosticsFlagBehavior(vi));
            ValveClosedDueToBatteryChangeTimeExceededMaximumLimit = new DeviceValueInfo<bool>(this, "ValveClosedDueToBatteryChangeTimeExceededMaximumLimit", vi => new CurrentDiagnosticsFlagBehavior(vi));
            ValveClosedDueToMeasuringSystemFault = new DeviceValueInfo<bool>(this, "ValveClosedDueToMeasuringSystemFault", vi => new CurrentDiagnosticsFlagBehavior(vi));
            ValveClosedDueToRemoteOrLocalCommand = new DeviceValueInfo<bool>(this, "ValveClosedDueToRemoteOrLocalCommand", vi => new CurrentDiagnosticsFlagBehavior(vi));

            Battery0RemainingUseTime = new DeviceValueInfo<long?>(this, "Battery0RemainingUseTime", vi => new DeviceDefaultBehavior(vi));
            Battery1RemainingUseTime = new DeviceValueInfo<long?>(this, "Battery1RemainingUseTime", vi => new DeviceDefaultBehavior(vi));
            BatteryM1RemainingUseTime = new DeviceValueInfo<long?>(this, "BatteryM1RemainingUseTime", vi => new DeviceDefaultBehavior(vi));
            BatteryM2RemainingUseTime = new DeviceValueInfo<long?>(this, "BatteryM2RemainingUseTime", vi => new DeviceDefaultBehavior(vi));
            BatteryM3RemainingUseTime = new DeviceValueInfo<long?>(this, "BatteryM3RemainingUseTime", vi => new DeviceDefaultBehavior(vi));
            BatteryM4RemainingUseTime = new DeviceValueInfo<long?>(this, "BatteryM4RemainingUseTime", vi => new DeviceDefaultBehavior(vi));

            InstantGSMSignalDB = new DeviceValueInfo<double>(this, "InstantGSMSignalDB", vi => new DeviceDefaultBehavior(vi));

            SACCommunicationEnabled = new DeviceValueInfo<bool>(this, "SACCommunicationEnabled", vi => new SACCommunicationEnabledBehavior(vi));

            PP3CellInfo = new DeviceValueInfo<string>(this, "PP3CellInfo", vi => new DeviceDefaultBehavior(vi));

            PM1RFMode = new DeviceValueInfo<bool>(this, "PM1RFMode", vi => new RedOrGreenBehavior(vi));
            PM1IsOrfano = new DeviceValueInfo<bool>(this, "PM1IsOrfano", vi => new GreenOrRedBehavior(vi));
            ModemStatus = new DeviceValueInfo<bool>(this, "ModemStatus", vi => new RedOrGreenBehavior(vi));

            ClockSynchronizationFailed = new DeviceValueInfo<bool>(this, "ClockSynchronizationFailed", vi => new CurrentDiagnosticsFlagBehavior(vi));

            MetrologicalEventLogComplete = new DeviceValueInfo<bool>(this, "MetrologicalEventLogComplete", vi => new CurrentDiagnosticsFlagBehavior(vi));

            MetrologicalEventLogEqualOrMoreThan90Percent = new DeviceValueInfo<bool>(this, "MetrologicalEventLogEqualOrMoreThan90Percent", vi => new CurrentDiagnosticsFlagBehavior(vi));

            MeasurementAlgorithmInError = new DeviceValueInfo<bool>(this, "MeasurementAlgorithmInError", vi => new CurrentDiagnosticsFlagBehavior(vi));

            GenericFailureOrSevereSoftwareError = new DeviceValueInfo<bool>(this, "GenericFailureOrSevereSoftwareError", vi => new CurrentDiagnosticsFlagBehavior(vi));

            OverOrReverseFlow = new DeviceValueInfo<bool>(this, "OverOrReverseFlow", vi => new CurrentDiagnosticsFlagBehavior(vi));

            MemoryError = new DeviceValueInfo<bool>(this, "MemoryError", vi => new CurrentDiagnosticsFlagBehavior(vi));

            BatteryLevelCritical = new DeviceValueInfo<bool>(this, "BatteryLevelCritical", vi => new CurrentDiagnosticsFlagBehavior(vi));

            BatteryLevelLessThan10Percent = new DeviceValueInfo<bool>(this, "BatteryLevelLessThan10Percent", vi => new CurrentDiagnosticsFlagBehavior(vi));

            TamperingDetected = new DeviceValueInfo<bool>(this, "TamperingDetected", vi => new CurrentDiagnosticsFlagBehavior(vi));

            ValveError = new DeviceValueInfo<bool>(this, "ValveError", vi => new CurrentDiagnosticsFlagBehavior(vi));

            Sync = new DeviceValueInfo<bool>(this, "SyncInProgress", vi => new CurrentDiagnosticsFlagBehavior(vi));

            ValveCloseWithLeak = new DeviceValueInfo<bool>(this, "ValveCloseWithLeak", vi => new CurrentDiagnosticsFlagBehavior(vi));

            NoCurrentDiagnosticsIssues = new DeviceValueInfo<bool>(this, "NoCurrentDiagnosticsIssues", vi => new CurrentDiagnosticsIssuePresenceBehavior(vi));

            GeneralDiagnostics = new DeviceValueInfo<string>(this, "GeneralDiagnostics", vi => new DeviceGeneralDiagnosticsBehavior(vi, IsDeviceIdentified, IsCurrentDiagnosticsValid));

            NotEnrolledDetectedListEntriesInfo = new DeviceValueInfo<string>(this, "NotEnrolledDetectedListEntriesInfo", vi => new DeviceDefaultBehavior(vi));
            EnrolledDetectedListEntriesInfo = new DeviceValueInfo<string>(this, "EnrolledDetectedListEntriesInfo", vi => new DeviceDefaultBehavior(vi));
            WhiteListEntriesInfo = new DeviceValueInfo<string>(this, "WhiteListEntriesInfo", vi => new DeviceDefaultBehavior(vi));

            PM1TransmittingERPower = new DeviceValueInfo<string>(this, "PM1TransmittingERPower", vi => new DeviceDefaultBehavior(vi));

            RFChannel = new DeviceValueInfo<string>(this, "RFChannel", vi => new DeviceDefaultBehavior(vi));

            GeneralAlarm = new DeviceValueInfo<bool>(this, "GeneralAlarm", vi => new CurrentDiagnosticsFlagBehavior(vi));

            ModemNetworkStatus = new DeviceValueInfo<string>(this, "ModemNetworkStatus", vi => new DeviceDefaultBehavior(vi));

            PowerMainPowerOutage = new DeviceValueInfo<bool>(this, "PowerMainPowerOutage", vi => new CurrentDiagnosticsFlagBehavior(vi));
            NoConnectionWithConverter = new DeviceValueInfo<bool>(this, "NoConnectionWithConverter", vi => new CurrentDiagnosticsFlagBehavior(vi));
            MisalignedClock = new DeviceValueInfo<bool>(this, "MisalignedClock", vi => new CurrentDiagnosticsFlagBehavior(vi));
            ConverterAlarm = new DeviceValueInfo<bool>(this, "ConverterAlarm", vi => new CurrentDiagnosticsFlagBehavior(vi));
            TempOutOfRange = new DeviceValueInfo<bool>(this, "TempOutOfRange", vi => new CurrentDiagnosticsFlagBehavior(vi));
            PressureOutOfRange = new DeviceValueInfo<bool>(this, "PressureOutOfRange", vi => new CurrentDiagnosticsFlagBehavior(vi));
            FlowOutOfRange = new DeviceValueInfo<bool>(this, "FlowOutOfRange", vi => new CurrentDiagnosticsFlagBehavior(vi));
            ValveErrorClosing = new DeviceValueInfo<bool>(this, "ValveErrorClosing", vi => new CurrentDiagnosticsFlagBehavior(vi));
            ValveErrorOpening = new DeviceValueInfo<bool>(this, "ValveErrorOpening", vi => new CurrentDiagnosticsFlagBehavior(vi));

            //Stato della Rete
            PP4ModemStatus = new DeviceValueInfo<bool>(this, "PP4ModemStatus", vi => new RedOrGreenBehavior(vi));
            NetworkStatusCommunicationSession = new DeviceValueInfo<bool>(this, "NetworkStatusCommunicationSession", vi => new GreenOrRedBehavior(vi));
            NetworkStatusConnectionState = new DeviceValueInfo<bool>(this, "NetworkStatusConnectionState", vi => new GreenOrRedBehavior(vi));
            NetworkStatusOrphanState = new DeviceValueInfo<bool>(this, "NetworkStatusOrphanState", vi => new GreenOrRedBehavior(vi));
            NetworkStatusStrategy = new DeviceValueInfo<string>(this, "NetworkStatusStrategy", vi => new DeviceDefaultBehavior(vi));

            //Moduli Radio
            LteEcl = new DeviceValueInfo<string>(this, "LteEcl", vi => new DeviceDefaultBehavior(vi));
            LteRSRP = new DeviceValueInfo<string>(this, "LteRSRP", vi => new DeviceDefaultBehavior(vi));
            LteRSRQ = new DeviceValueInfo<string>(this, "LteRSRQ", vi => new DeviceDefaultBehavior(vi));

            /*
            SocketOpeningError = new DeviceValueInfo<bool>(this, "SocketOpeningError", vi => new CurrentDiagnosticsFlagBehavior(vi));
            SIMCardLock = new DeviceValueInfo<bool>(this, "SIMCardLock", vi => new CurrentDiagnosticsFlagBehavior(vi));
            IncorrectPIN = new DeviceValueInfo<bool>(this, "IncorrectPIN", vi => new CurrentDiagnosticsFlagBehavior(vi));
            NetworkNotFound = new DeviceValueInfo<bool>(this, "NetworkNotFound", vi => new CurrentDiagnosticsFlagBehavior(vi));
            ModemClockSynchronizationFailed = new DeviceValueInfo<bool>(this, "ModemClockSynchronizationFailed", vi => new CurrentDiagnosticsFlagBehavior(vi));
            EventLogComplete = new DeviceValueInfo<bool>(this, "EventLogComplete", vi => new CurrentDiagnosticsFlagBehavior(vi));
            EventLogEqualOrMoreThan90Percent = new DeviceValueInfo<bool>(this, "EventLogEqualOrMoreThan90Percent", vi => new CurrentDiagnosticsFlagBehavior(vi));
            FCFWCRCError = new DeviceValueInfo<bool>(this, "FCFWCRCError", vi => new CurrentDiagnosticsFlagBehavior(vi));
            FCParametersCRCError = new DeviceValueInfo<bool>(this, "FCParametersCRCError", vi => new CurrentDiagnosticsFlagBehavior(vi));
            ParamLogFull = new DeviceValueInfo<bool>(this, "ParamLogFull", vi => new CurrentDiagnosticsFlagBehavior(vi));
            ParamLog90Percent = new DeviceValueInfo<bool>(this, "ParamLog90Percent", vi => new CurrentDiagnosticsFlagBehavior(vi));
            DatabaseCorrupt = new DeviceValueInfo<bool>(this, "DatabaseCorrupt", vi => new CurrentDiagnosticsFlagBehavior(vi));
            IncorrectRemoteIP = new DeviceValueInfo<bool>(this, "IncorrectRemoteIP", vi => new CurrentDiagnosticsFlagBehavior(vi));
            GSMGPRSRegistrationFailure = new DeviceValueInfo<bool>(this, "GSMGPRSRegistrationFailure", vi => new CurrentDiagnosticsFlagBehavior(vi));
            IncorrectRemotePort = new DeviceValueInfo<bool>(this, "IncorrectRemotePort", vi => new CurrentDiagnosticsFlagBehavior(vi));
            NoRegistration = new DeviceValueInfo<bool>(this, "NoRegistration", vi => new CurrentDiagnosticsFlagBehavior(vi));
            OtherSIMCardError = new DeviceValueInfo<bool>(this, "OtherSIMCardError", vi => new CurrentDiagnosticsFlagBehavior(vi));
            IncorrectPassword = new DeviceValueInfo<bool>(this, "IncorrectPassword", vi => new CurrentDiagnosticsFlagBehavior(vi));
            CCMBTimeSyncError = new DeviceValueInfo<bool>(this, "CCMBTimeSyncError", vi => new CurrentDiagnosticsFlagBehavior(vi));
            OtherNetworkFailures = new DeviceValueInfo<bool>(this, "OtherNetworkFailures", vi => new CurrentDiagnosticsFlagBehavior(vi));
            NetworkNoConnection = new DeviceValueInfo<bool>(this, "NetworkNoConnection", vi => new CurrentDiagnosticsFlagBehavior(vi));
            BlinkaAuthenticationFailure = new DeviceValueInfo<bool>(this, "BlinkaAuthenticationFailure", vi => new CurrentDiagnosticsFlagBehavior(vi));
            BlinkaError = new DeviceValueInfo<bool>(this, "BlinkaError", vi => new CurrentDiagnosticsFlagBehavior(vi));
            ExternalMemoryError = new DeviceValueInfo<bool>(this, "ExternalMemoryError", vi => new CurrentDiagnosticsFlagBehavior(vi));
            SelfCheckWDT = new DeviceValueInfo<bool>(this, "SelfCheckWDT", vi => new CurrentDiagnosticsFlagBehavior(vi));
            StackError = new DeviceValueInfo<bool>(this, "StackError", vi => new CurrentDiagnosticsFlagBehavior(vi));

            NoModemDiagnosticsIssues = new DeviceValueInfo<bool>(this, "NoModemDiagnosticsIssues", vi => new CurrentDiagnosticsIssuePresenceBehavior(vi));*/

            this.HeaderTitle = ResourcesHelper.FindResourceString("Device");
            this.HeaderIcon = ResourcesHelper.ImageHeaderDeviceMain;
        }

        private bool IsDeviceIdentified()
        {
            return WorkOrder.Device.CommSessionData.IsIdentified;
        }

        private bool IsCurrentDiagnosticsValid()
        {
            return AreAllValidAndExpectedFor(WorkOrder.Device.Model.CommProfile.Value)
                && AreNoCurrentDiagnosticsIssues();
        }

        protected override void Bind()
        {
            base.Bind();

            Bind(WorkOrder, Activity);
        }

        public void Bind(BLWorkOrder workOrder, IDeviceActivity activity)
        {
            HeaderSubTitle = string.Format("{0}", WorkOrder.Organizer.IDTLL);

            IDevice device = workOrder.Device;

            Connected = device.CommSessionData.IsConnected;

            if (device.Model != null)
            {
                string modelName = ContractsResources.GetLocalizedDeviceModelName(device.Model.Name);
                Model.SetValue(modelName, device.SerialNumber.ValueException, true);
                Model.Behavior.Description = !device.Model.IsUndefined ? modelName : null;
            }
            else
            {
                Model.SetValue(null);
                Model.Behavior.Description = null;
            }

            SerialNumber.GetValuesFrom(device.SerialNumber);
            SerialNumber.IsExpected = !IsIntegrationMode || workOrder.Organizer.IDTLL == null || device.SerialNumber.Value == workOrder.Organizer.IDTLL;
            SerialNumber.Behavior.Description = device.SerialNumber.Value;

            AssociatedMeterSerialNumber.GetValuesFrom(device.AssociatedMeterSerialNumber);
            AssociatedMeterSerialNumber.IsExpected = !IsIntegrationMode || workOrder.Organizer.SNCONT == null || device.AssociatedMeterSerialNumber.Value == workOrder.Organizer.SNCONT;
            AssociatedMeterSerialNumber.Behavior.Description = device.AssociatedMeterSerialNumber.Value;

            MeteringPointID.GetValuesFrom(device.MeteringPointID);
            MeteringPointID.IsExpected = !IsIntegrationMode || workOrder.Organizer.MeteringPointID.Value == null || device.MeteringPointID.Value == workOrder.Organizer.MeteringPointID.Value;
            MeteringPointID.Behavior.Description = device.MeteringPointID.Value;

            Disco.GetValuesFrom(device.Disco);
            Disco.IsExpected = !IsIntegrationMode
                                || workOrder.Organizer.Disco.Value.IsNullOrEmpty()
                                || device.Disco.Value == workOrder.Organizer.Disco.Value;
            Disco.Behavior.Description = device.Disco.Value;

            FirmwareVersion.GetValuesFrom(device.FirmwareVersion, true);
            FirmwareVersion.Behavior.Description = device.FirmwareVersion.Value;
            MetrologicalFirmwareVersion.GetValuesFrom(device.MetrologicalFirmwareVersion, true);
            MetrologicalFirmwareVersion.Behavior.Description = device.MetrologicalFirmwareVersion.Value;
            NonMetrologicalFirmwareVersion.GetValuesFrom(device.NonMetrologicalFirmwareVersion, true);
            NonMetrologicalFirmwareVersion.Behavior.Description = device.NonMetrologicalFirmwareVersion.Value;

            DaylightSavingsEnabled.GetValuesFrom(device.DaylightSavingsEnabled);
            DaylightSavingsEnabled.IsExpected = !IsIntegrationMode || activity == null
                                                || activity.DB.AutoDst.Value == null
                                                || device.DaylightSavingsEnabled.Value == (activity.DB.AutoDst.Value == AutoDSTValues.Automatica);

            DaylightSavingsEnabled.Behavior.Description = device.DaylightSavingsEnabled.IsValid ? (device.DaylightSavingsEnabled.Value ? ResourcesHelper.FindResourceString("MessageEnabled") : ResourcesHelper.FindResourceString("MessageDisabled")) : null;

            LocalTime.SetValue(device.LocalTime.IsValid ? device.LocalTime.Value : (DateTime?)null, device.LocalTime.ValueException, device.LocalTime.IsExpected);
            LocalTime.IsExpected = (DateTime.Now - device.LocalTime.Value).TotalMinutes < RETIAMMSettings.MaxDeviceDateTimeDeviationMinutes;

            KvpStringObservableCollection timeZones = ObservableCollectionsHelper.UITimezones();
            string timeZoneDBValue = device.TimeZone.Value != null ? DBEnum<KnownTimeZoneValues>.GetDBValue(device.TimeZone.Value.Value) : string.Empty;
            KVStringPair kvpTimeZone = timeZones.FirstOrDefault(x => x.Key == timeZoneDBValue);
            TimeZone.SetValue(device.TimeZone.IsValid && kvpTimeZone != null ? kvpTimeZone.Key : null, device.TimeZone.ValueException);
            TimeZone.IsExpected = !IsIntegrationMode || activity == null || activity.DB.TimeZone.Value == null || device.TimeZone.Value == activity.DB.TimeZone.Value;
            TimeZone.Behavior.Description = kvpTimeZone != null ? kvpTimeZone.Value : null;

            DeviceStatus.GetValuesFrom(device.Status);

            MetrologicalEventLogBookEntriesInUse.SetValue(device.MetrologicalEventLogBookEntriesInUse.Value.ToString(), device.MetrologicalEventLogBookEntriesInUse.ValueException);
            MetrologicalEventLogBookEntriesInUse.Behavior.Description = device.MetrologicalEventLogBookEntriesInUse.IsValid ? device.MetrologicalEventLogBookEntriesInUse.Value.ToString() : null;

            EventLogBookEntriesInUse.SetValue(device.EventLogBookEntriesInUse.Value.ToString(), device.EventLogBookEntriesInUse.ValueException);
            EventLogBookEntriesInUse.Behavior.Description = device.EventLogBookEntriesInUse.IsValid ? device.EventLogBookEntriesInUse.Value.ToString() : null;

            Func<IDeviceValue<uint>, IDeviceValue<uint>, string> enrollingDescription = (inUse, count) =>
            {
                return inUse.IsValid && count.IsValid ? string.Format("{0}/{1}", inUse.Value, count.Value) : null;
            };

            NotEnrolledDetectedListEntriesInfo.SetValue(string.Empty, device.NotEnrolledDetectedListEntriesInUse.ValueException ?? device.NotEnrolledDetectedListEntriesCount.ValueException);
            NotEnrolledDetectedListEntriesInfo.Behavior.Description = enrollingDescription(device.NotEnrolledDetectedListEntriesInUse,
                                                                                            device.NotEnrolledDetectedListEntriesCount);

            EnrolledDetectedListEntriesInfo.SetValue(string.Empty, device.EnrolledDetectedListEntriesInUse.ValueException ?? device.EnrolledDetectedListEntriesCount.ValueException);
            EnrolledDetectedListEntriesInfo.Behavior.Description = enrollingDescription(device.EnrolledDetectedListEntriesInUse,
                                                                                            device.EnrolledDetectedListEntriesCount);

            WhiteListEntriesInfo.SetValue(string.Empty, device.WhiteListEntriesInUse.ValueException ?? device.WhiteListEntriesCount.ValueException);
            WhiteListEntriesInfo.Behavior.Description = enrollingDescription(device.WhiteListEntriesInUse,
                                                                                    device.WhiteListEntriesCount);

            VB.GetValuesFrom(device.VB, true);
            VB.Behavior.Description = device.VB.IsValid ? device.VB.Value.FormatAsUIVolume() : null;

            VE.GetValuesFrom(device.VE, true);
            VE.Behavior.Description = device.VE.IsValid ? device.VE.Value.FormatAsUIVolume() : null;

            VM.GetValuesFrom(device.VM, true);
            VM.Behavior.Description = device.VM.IsValid ? device.VM.Value.FormatAsUIVolume() : null;

            VME.GetValuesFrom(device.VME, true);
            VME.Behavior.Description = device.VME.IsValid ? device.VME.Value.FormatAsUIVolume() : null;

            ActiveEnergyImport.GetValuesFrom(device.ActiveEnergyImport, true);
            ActiveEnergyImport.Behavior.Description = device.ActiveEnergyImport.IsValid ? device.ActiveEnergyImport.Value.FormatAsUIVolume() : null;

            ActiveEnergyExport.GetValuesFrom(device.ActiveEnergyExport, true);
            ActiveEnergyExport.Behavior.Description = device.ActiveEnergyExport.IsValid ? device.ActiveEnergyExport.Value.FormatAsUIVolume() : null;

            ReactiveEnergyQI.GetValuesFrom(device.ReactiveEnergyQI, true);
            ReactiveEnergyQI.Behavior.Description = device.ReactiveEnergyQI.IsValid ? device.ReactiveEnergyQI.Value.FormatAsUIVolume() : null;

            ReactiveEnergyQII.GetValuesFrom(device.ReactiveEnergyQII, true);
            ReactiveEnergyQII.Behavior.Description = device.ReactiveEnergyQII.IsValid ? device.ReactiveEnergyQII.Value.FormatAsUIVolume() : null;

            ReactiveEnergyQIII.GetValuesFrom(device.ReactiveEnergyQIII, true);
            ReactiveEnergyQIII.Behavior.Description = device.ReactiveEnergyQIII.IsValid ? device.ReactiveEnergyQIII.Value.FormatAsUIVolume() : null;

            ReactiveEnergyQIV.GetValuesFrom(device.ReactiveEnergyQIV, true);
            ReactiveEnergyQIV.Behavior.Description = device.ReactiveEnergyQIV.IsValid ? device.ReactiveEnergyQIV.Value.FormatAsUIVolume() : null;

            MaxDemandActivePowerImport.GetValuesFrom(device.MaximumDemandActivePowerImport, true);
            MaxDemandActivePowerImport.Behavior.Description = device.MaximumDemandActivePowerImport.IsValid ? GetJanzMaximumDemandActivePowerDescription(device.MaximumDemandActivePowerImport) : null;

            MaxDemandActivePowerExport.GetValuesFrom(device.MaximumDemandActivePowerExport, true);
            MaxDemandActivePowerExport.Behavior.Description = device.MaximumDemandActivePowerExport.IsValid ? GetJanzMaximumDemandActivePowerDescription(device.MaximumDemandActivePowerExport) : null;

            InstantaneousActivePowerImport.GetValuesFrom(device.InstantaneousActivePowerImport, true);
            InstantaneousActivePowerImport.Behavior.Description = device.InstantaneousActivePowerImport.IsValid ? device.InstantaneousActivePowerImport.Value.FormatAsUIVolume() : null;

            InstantaneousActivePowerExport.GetValuesFrom(device.InstantaneousActivePowerExport, true);
            InstantaneousActivePowerExport.Behavior.Description = device.InstantaneousActivePowerExport.IsValid ? device.InstantaneousActivePowerExport.Value.FormatAsUIVolume() : null;


            StartOfConventionalGasDay.GetValuesFrom(device.StartOfConventionalGasDay);
            StartOfConventionalGasDay.IsExpected = !IsIntegrationMode || activity == null
                                                        || activity.DB.StartOfConventionalGasDay.Value == null
                                                        || device.StartOfConventionalGasDay.IsValid
                                                        || device.StartOfConventionalGasDay.Value.PackTimeHHmm() == activity.DB.StartOfConventionalGasDay.Value.PackTimeHHmm();
            StartOfConventionalGasDay.Behavior.Description = device.StartOfConventionalGasDay.IsValid ? device.StartOfConventionalGasDay.Value.FormatAsUITime() : null;

            AverageHourConvertedFlow.GetValuesFrom(device.AverageHourConvertedFlow, true);
            AverageHourConvertedFlow.Behavior.Description = device.AverageHourConvertedFlow.IsValid ? device.AverageHourConvertedFlow.Value.FormatAsUINumeric() : null;

            AverageHourNotConvertedFlow.GetValuesFrom(device.AverageHourNotConvertedFlow, true);
            AverageHourNotConvertedFlow.Behavior.Description = device.AverageHourNotConvertedFlow.IsValid ? device.AverageHourNotConvertedFlow.Value.FormatAsUINumeric() : null;

            AverageHourPressure.GetValuesFrom(device.AverageHourPressure, true);
            AverageHourPressure.Behavior.Description = device.AverageHourPressure.IsValid ? device.AverageHourPressure.Value.FormatAsUINumeric() : null;

            AverageHourTemp.GetValuesFrom(device.AverageHourTemp, true);
            AverageHourTemp.Behavior.Description = device.AverageHourTemp.IsValid ? device.AverageHourTemp.Value.FormatAsUINumeric() : null;

            QB.GetValuesFrom(device.QB, true);
            QB.Behavior.Description = device.QB.IsValid ? device.QB.Value.FormatAsUINumeric() : null;

            QM.GetValuesFrom(device.QM, true);
            QM.Behavior.Description = device.QM.IsValid ? device.QM.Value.FormatAsUINumeric() : null;

            CurrentPressure.GetValuesFrom(device.CurrentPressure, true);
            CurrentPressure.Behavior.Description = device.CurrentPressure.IsValid ? device.CurrentPressure.Value.FormatAsUINumeric() : null;

            CurrentTemp.GetValuesFrom(device.CurrentTemp, true);
            CurrentTemp.Behavior.Description = device.CurrentTemp.IsValid ? device.CurrentTemp.Value.FormatAsUINumeric() : null;

            ValveOutputState.SetValue(device.ValveOutputState.Value, device.ValveOutputState.ValueException);
            ValveOutputState.Behavior.Description = device.ValveOutputState.IsValid ? CommResources.GetValveOutputStateDescription(device.ValveOutputState.Value) : null;

            ValveControlState.SetValue(device.ValveControlState.Value);
            ValveControlState.Behavior.Description = device.ValveControlState.IsValid && device.ValveControlState.Value != null ? CommResources.GetLocalizedDBDescription(device.ValveControlState.Value.Value) : null;

            bool isValveClosed = device.ValveOutputState.IsValid ? !device.ValveOutputState.Value : true;

            ValveClosedDueToCommunicationAbsenceForFewDays.SetValue(device.ValveClosedDueToCommunicationAbsenceForFewDays.Value && isValveClosed);
            ValveClosedDueToCommunicationAbsenceForFewDays.Behavior.Description = ResourcesHelper.FindResourceString("ValveClosedDueToCommunicationAbsenceForFewDays");

            ValveClosedDueToFewTamperingAttempts.SetValue(device.ValveClosedDueToFewTamperingAttempts.Value && isValveClosed);
            ValveClosedDueToFewTamperingAttempts.Behavior.Description = ResourcesHelper.FindResourceString("ValveClosedDueToFewTamperingAttempts");

            ValveClosedDueToBatteryLevelBelowDefinedValue.SetValue(device.ValveClosedDueToBatteryLevelBelowDefinedValue.Value && isValveClosed);
            ValveClosedDueToBatteryLevelBelowDefinedValue.Behavior.Description = ResourcesHelper.FindResourceString("ValveClosedDueToBatteryLevelBelowDefinedValue");

            ValveClosedDueToUnauthorizedBatteryChange.SetValue(device.ValveClosedDueToUnauthorizedBatteryChange.Value && isValveClosed);
            ValveClosedDueToUnauthorizedBatteryChange.Behavior.Description = ResourcesHelper.FindResourceString("ValveClosedDueToUnauthorizedBatteryChange");

            ValveClosedDueToBatteryChangeTimeExceededMaximumLimit.SetValue(device.ValveClosedDueToBatteryChangeTimeExceededMaximumLimit.Value && isValveClosed);
            ValveClosedDueToBatteryChangeTimeExceededMaximumLimit.Behavior.Description = ResourcesHelper.FindResourceString("ValveClosedDueToBatteryChangeTimeExceededMaximumLimit");

            ValveClosedDueToMeasuringSystemFault.SetValue(device.ValveClosedDueToMeasuringSystemFault.Value && isValveClosed);
            ValveClosedDueToMeasuringSystemFault.Behavior.Description = ResourcesHelper.FindResourceString("ValveClosedDueToMeasuringSystemFault");

            ValveClosedDueToRemoteOrLocalCommand.SetValue(device.ValveClosedDueToRemoteOrLocalCommand.Value && isValveClosed);
            ValveClosedDueToRemoteOrLocalCommand.Behavior.Description = ResourcesHelper.FindResourceString("ValveClosedDueToRemoteOrLocalCommand");

            Battery0RemainingUseTime.SetValue(device.Battery0.IsValid ? device.Battery0.Value.RemainingUseTime.Content : (long?)null, device.Battery0.ValueException);
            Battery1RemainingUseTime.SetValue(device.Battery1.IsValid ? device.Battery1.Value.RemainingUseTime.Content : (long?)null, device.Battery1.ValueException);
            BatteryM1RemainingUseTime.SetValue(device.BatteryM1.IsValid ? device.BatteryM1.Value.RemainingUseTime.Content : (long?)null, device.BatteryM1.ValueException);
            BatteryM2RemainingUseTime.SetValue(device.BatteryM2.IsValid ? device.BatteryM2.Value.RemainingUseTime.Content : (long?)null, device.BatteryM2.ValueException);
            BatteryM3RemainingUseTime.SetValue(device.BatteryM3.IsValid ? device.BatteryM3.Value.RemainingUseTime.Content : (long?)null, device.BatteryM3.ValueException);
            BatteryM4RemainingUseTime.SetValue(device.BatteryM4.IsValid ? device.BatteryM4.Value.RemainingUseTime.Content : (long?)null, device.BatteryM4.ValueException);

            InstantGSMSignalDB.GetValuesFrom(device.InstantGSMSignalDB, true);
            InstantGSMSignalDB.Behavior.Description = device.InstantGSMSignalDB.IsValid ? device.InstantGSMSignalDB.Value.FormatAsUINumeric() : null;

            SACCommunicationEnabled.SetValue(device.SACCommunicationEnabled.Value, device.SACCommunicationEnabled.ValueException, device.SACCommunicationEnabled.IsExpected);

            PP3CellInfo.GetValuesFrom(device.PP3CellInfo, true);
            PP3CellInfo.Behavior.Description = device.PP3CellInfo.Value;

            PM1RFMode.SetValue(device.PM1NetworkStatus.Value.With(x => x.GetFlag(DLMSPM1NetworkStatusMode.RFMode)), device.PM1NetworkStatus.ValueException);
            PM1RFMode.Behavior.Description = device.PM1NetworkStatus.IsValid
                                                ? CommResources.GetPM1RFModeDescription(device.PM1NetworkStatus.Value.With(x => x.GetFlag(DLMSPM1NetworkStatusMode.RFMode)))
                                                : null;

            PM1IsOrfano.SetValue(device.PM1NetworkStatus.Value.With(x => x.GetFlag(DLMSPM1NetworkStatusMode.Orfano)), device.PM1NetworkStatus.ValueException);
            PM1IsOrfano.Behavior.Description = device.PM1NetworkStatus.IsValid
                                                ? CommResources.GetPM1IsOrfanoDescription(device.PM1NetworkStatus.Value.With(x => x.GetFlag(DLMSPM1NetworkStatusMode.Orfano)))
                                                : null;

            ModemStatus.SetValue(device.ModemStatus.Value == Contracts.Devices.ModemStatus.On, device.ModemStatus.ValueException);
            ModemStatus.Behavior.Description = device.ModemStatus.IsValid
                                                ? CommResources.GetModemStatusDescription(device.ModemStatus.Value)
                                                : null;

            PM1TransmittingERPower.SetValue(device.PM1TransmittingERPower.IsValid ? device.PM1TransmittingERPower.Value.ToString() : null, device.PM1TransmittingERPower.ValueException);
            PM1TransmittingERPower.Behavior.Description = PM1TransmittingERPower.Value;

            string rfChannelDescription = device.RFChannel.IsValid && device.RFChannel.Value != null ? RETIAMM.Resources.Client.ResourcesHelper.FindResourceEnum(device.RFChannel.Value) : null;
            RFChannel.SetValue(rfChannelDescription, device.RFChannel.ValueException);
            RFChannel.Behavior.Description = rfChannelDescription;

            if (device.CurrentDiagnostics.Value == null)
                device.CurrentDiagnostics.SetValue(new CurrentDiagnosticsFlags(), device.CurrentDiagnostics.ValueException);

            ValueExceptionBase exDiagnostics = WorkOrder.Device.CurrentDiagnostics.ValueException;

            ClockSynchronizationFailed.SetValue(device.CurrentDiagnostics.Value.GetFlag(CurrentDiagnosticsValues.ClockSynchronizationFailed), exDiagnostics);
            ClockSynchronizationFailed.Behavior.Description = ResourcesHelper.FindResourceString("ClockSynchronizationFailed");

            MetrologicalEventLogComplete.SetValue(device.CurrentDiagnostics.Value.GetFlag(CurrentDiagnosticsValues.MetrologicalEventLogComplete), exDiagnostics);
            MetrologicalEventLogComplete.Behavior.Description = ResourcesHelper.FindResourceString("MetrologicalEventLogComplete");

            MetrologicalEventLogEqualOrMoreThan90Percent.SetValue(device.CurrentDiagnostics.Value.GetFlag(CurrentDiagnosticsValues.MetrologicalEventLogEqualOrMoreThan90Percent), exDiagnostics);
            MetrologicalEventLogEqualOrMoreThan90Percent.Behavior.Description = ResourcesHelper.FindResourceString("MetrologicalEventLogEqualOrMoreThan90Percent");

            MeasurementAlgorithmInError.SetValue(device.CurrentDiagnostics.Value.GetFlag(CurrentDiagnosticsValues.MeasurementAlgorithmInError), exDiagnostics);
            MeasurementAlgorithmInError.Behavior.Description = ResourcesHelper.FindResourceString("MeasurementAlgorithmInError");

            GenericFailureOrSevereSoftwareError.SetValue(device.CurrentDiagnostics.Value.GetFlag(CurrentDiagnosticsValues.GenericFailureOrSevereSoftwareError), exDiagnostics);
            GenericFailureOrSevereSoftwareError.Behavior.Description = ResourcesHelper.FindResourceString("GenericFailureOrSevereSoftwareError");

            OverOrReverseFlow.SetValue(device.CurrentDiagnostics.Value.GetFlag(CurrentDiagnosticsValues.OverOrReverseFlow), exDiagnostics);
            OverOrReverseFlow.Behavior.Description = ResourcesHelper.FindResourceString("OverOrReverseFlow");

            MemoryError.SetValue(device.CurrentDiagnostics.Value.GetFlag(CurrentDiagnosticsValues.MemoryError), exDiagnostics);
            MemoryError.Behavior.Description = ResourcesHelper.FindResourceString("MemoryError");

            BatteryLevelCritical.SetValue(device.CurrentDiagnostics.Value.GetFlag(CurrentDiagnosticsValues.BatteryLevelCritical), exDiagnostics);
            BatteryLevelCritical.Behavior.Description = ResourcesHelper.FindResourceString("BatteryLevelCritical");

            BatteryLevelLessThan10Percent.SetValue(device.CurrentDiagnostics.Value.GetFlag(CurrentDiagnosticsValues.BatteryLevelLessThan10Percent), exDiagnostics);
            BatteryLevelLessThan10Percent.Behavior.Description = ResourcesHelper.FindResourceString("BatteryLevelLessThan10Percent");

            TamperingDetected.SetValue(device.CurrentDiagnostics.Value.GetFlag(CurrentDiagnosticsValues.TamperingDetected), exDiagnostics);
            TamperingDetected.Behavior.Description = ResourcesHelper.FindResourceString("TamperingDetected");

            ValveError.SetValue(device.CurrentDiagnostics.Value.GetFlag(CurrentDiagnosticsValues.ValveError), exDiagnostics);
            ValveError.Behavior.Description = ResourcesHelper.FindResourceString("ValveError");

            Sync.SetValue(device.CurrentDiagnostics.Value.GetFlag(CurrentDiagnosticsValues.Sync), exDiagnostics);
            Sync.Behavior.Description = ResourcesHelper.FindResourceString("SyncInProgress");

            ValveCloseWithLeak.SetValue(device.CurrentDiagnostics.Value.GetFlag(CurrentDiagnosticsValues.ValveCloseWithLeak), exDiagnostics);
            ValveCloseWithLeak.Behavior.Description = ResourcesHelper.FindResourceString("ValveCloseWithLeak");

            GeneralAlarm.SetValue(device.CurrentDiagnostics.Value.GetFlag(CurrentDiagnosticsValues.GeneralAlarm), exDiagnostics);
            GeneralAlarm.Behavior.Description = ResourcesHelper.FindResourceString("GeneralAlarm");

            string modemNetworkStatusDescription = device.ModemNetworkStatus.IsValid ? ContractsResources.GetLocalizedDBDescription(device.ModemNetworkStatus.Value) : null;
            ModemNetworkStatus.SetValue(modemNetworkStatusDescription, device.ModemNetworkStatus.ValueException);
            ModemNetworkStatus.Behavior.Description = modemNetworkStatusDescription;

            PowerMainPowerOutage.SetValue(device.CurrentDiagnostics.Value.GetFlag(CurrentDiagnosticsValues.PowerMainPowerOutage), exDiagnostics);
            NoConnectionWithConverter.SetValue(device.CurrentDiagnostics.Value.GetFlag(CurrentDiagnosticsValues.NoConnectionWithConverter), exDiagnostics);
            MisalignedClock.SetValue(device.CurrentDiagnostics.Value.GetFlag(CurrentDiagnosticsValues.MisalignedClock), exDiagnostics);
            ConverterAlarm.SetValue(device.CurrentDiagnostics.Value.GetFlag(CurrentDiagnosticsValues.ConverterAlarm), exDiagnostics);
            TempOutOfRange.SetValue(device.CurrentDiagnostics.Value.GetFlag(CurrentDiagnosticsValues.TempOutOfRange), exDiagnostics);
            PressureOutOfRange.SetValue(device.CurrentDiagnostics.Value.GetFlag(CurrentDiagnosticsValues.PressureOutOfRange), exDiagnostics);
            FlowOutOfRange.SetValue(device.CurrentDiagnostics.Value.GetFlag(CurrentDiagnosticsValues.FlowOutOfRange), exDiagnostics);
            ValveErrorClosing.SetValue(device.CurrentDiagnostics.Value.GetFlag(CurrentDiagnosticsValues.ValveErrorClosing), exDiagnostics);
            ValveErrorOpening.SetValue(device.CurrentDiagnostics.Value.GetFlag(CurrentDiagnosticsValues.ValveErrorOpening), exDiagnostics);

            NoCurrentDiagnosticsIssues.SetValue(this.AreNoCurrentDiagnosticsIssues(), device.CurrentDiagnostics.ValueException);
            NoCurrentDiagnosticsIssues.Behavior.Description = device.CurrentDiagnostics.IsValid && NoCurrentDiagnosticsIssues.Value ? ResourcesHelper.FindResourceString("CurrentDiagnosticNoIssuesDetected") : null;

            if (device.ModemCurrentDiagnostics.Value == null)
                device.ModemCurrentDiagnostics.SetValue(new CurrentDiagnosticsFlags(), device.ModemCurrentDiagnostics.ValueException);

            PP4ModemStatus.SetValue(device.PP4NetworkStatus.Value.With(x => x.GetFlag(UniTSPP4NetworkStatusMode.RfMode)), device.PP4NetworkStatus.ValueException);
            PP4ModemStatus.Behavior.Description = device.PP4NetworkStatus.IsValid
                                                ? CommResources.GetPM1RFModeDescription(device.PP4NetworkStatus.Value.With(x => x.GetFlag(UniTSPP4NetworkStatusMode.RfMode)))
                                                : null;

            NetworkStatusConnectionState.SetValue(device.PP4NetworkStatus.Value.With(x => x.GetFlag(UniTSPP4NetworkStatusMode.NetworkAttachError)), device.PP4NetworkStatus.ValueException);
            NetworkStatusConnectionState.Behavior.Description = device.PP4NetworkStatus.IsValid
                                                ? CommResources.GetNetworkStatusConnectionStateDescription(device.PP4NetworkStatus.Value.With(x => x.GetFlag(UniTSPP4NetworkStatusMode.NetworkAttachError)))
                                                : null;

            NetworkStatusOrphanState.SetValue(device.PP4NetworkStatus.Value.With(x => x.GetFlag(UniTSPP4NetworkStatusMode.Orphan)), device.PP4NetworkStatus.ValueException);
            NetworkStatusOrphanState.Behavior.Description = device.PP4NetworkStatus.IsValid
                                                ? CommResources.GetPM1IsOrfanoDescription(device.PP4NetworkStatus.Value.With(x => x.GetFlag(UniTSPP4NetworkStatusMode.Orphan)))
                                                : null;

            NetworkStatusStrategy.Behavior.Description = device.PP4NetworkStatus.IsValid
                                                ? CommResources.GetNetworkStrategyDescription(device.PP4NetworkStatus.Value.GetUniTSPP4NetworkStrategy(
                                                    device.PP4NetworkStatus.Value.With(x => x.GetFlag(UniTSPP4NetworkStatusMode.StrategyBit4)),
                                                    device.PP4NetworkStatus.Value.With(x => x.GetFlag(UniTSPP4NetworkStatusMode.StrategyBit5))))
                                                : null;

            NetworkStatusCommunicationSession.SetValue(device.PP4NetworkStatus.Value.With(x => x.GetFlag(UniTSPP4NetworkStatusMode.CommunicationTimeout)), device.PP4NetworkStatus.ValueException);
            NetworkStatusCommunicationSession.Behavior.Description = device.PP4NetworkStatus.IsValid
                                                ? CommResources.GetNetworkStatusCommunicationSessionDescription(device.PP4NetworkStatus.Value.With(x => x.GetFlag(UniTSPP4NetworkStatusMode.CommunicationTimeout)))
                                                : null;

            LteEcl.Behavior.Description = device.LteEcl.IsValid && device.LteEcl.Value != null ? device.LteEcl.Value.Value.FormatAsUINumeric() : null;

            if (device.LteQualityOfService.IsValid)
            {
                string msgRadioSignalNotKnownOrNotDetectable = ResourcesHelper.FindResourceString("RadioSignalNotKnownOrNotDetectable");
                LteRSRP.Behavior.Description = device.LteQualityOfService.With(x => x.Value).Rsrp != null ?
                    device.LteQualityOfService.Value.Rsrp.Value.FormatAsUINumeric() : msgRadioSignalNotKnownOrNotDetectable;
                LteRSRQ.Behavior.Description = device.LteQualityOfService.With(x => x.Value).Rsrq != null
                    ? device.LteQualityOfService.Value.Rsrq.Value.FormatAsUINumeric() : msgRadioSignalNotKnownOrNotDetectable;
            }

            /*
            ValueExceptionBase exModemDiagnostics = WorkOrder.Device.ModemCurrentDiagnostics.ValueException;
            SocketOpeningError.SetValue(device.ModemCurrentDiagnostics.Value.GetFlag(CurrentDiagnosticsValues.SocketOpeningError), exModemDiagnostics);
            SIMCardLock.SetValue(device.ModemCurrentDiagnostics.Value.GetFlag(CurrentDiagnosticsValues.SIMCardLock), exModemDiagnostics);
            IncorrectPIN.SetValue(device.ModemCurrentDiagnostics.Value.GetFlag(CurrentDiagnosticsValues.IncorrectPIN), exModemDiagnostics);
            NetworkNotFound.SetValue(device.ModemCurrentDiagnostics.Value.GetFlag(CurrentDiagnosticsValues.NetworkNotFound), exModemDiagnostics);
            ModemClockSynchronizationFailed.SetValue(device.ModemCurrentDiagnostics.Value.GetFlag(CurrentDiagnosticsValues.ModemClockSynchronizationFailed), exModemDiagnostics);
            EventLogComplete.SetValue(device.ModemCurrentDiagnostics.Value.GetFlag(CurrentDiagnosticsValues.EventLogComplete), exModemDiagnostics);
            EventLogEqualOrMoreThan90Percent.SetValue(device.ModemCurrentDiagnostics.Value.GetFlag(CurrentDiagnosticsValues.EventLogEqualOrMoreThan90Percent), exModemDiagnostics);
            FCFWCRCError.SetValue(device.ModemCurrentDiagnostics.Value.GetFlag(CurrentDiagnosticsValues.FCFWCRCError), exModemDiagnostics);
            FCParametersCRCError.SetValue(device.ModemCurrentDiagnostics.Value.GetFlag(CurrentDiagnosticsValues.FCParametersCRCError), exModemDiagnostics);
            ParamLogFull.SetValue(device.ModemCurrentDiagnostics.Value.GetFlag(CurrentDiagnosticsValues.ParamLogFull), exModemDiagnostics);
            ParamLog90Percent.SetValue(device.ModemCurrentDiagnostics.Value.GetFlag(CurrentDiagnosticsValues.ParamLog90Percent), exModemDiagnostics);
            DatabaseCorrupt.SetValue(device.ModemCurrentDiagnostics.Value.GetFlag(CurrentDiagnosticsValues.DatabaseCorrupt), exModemDiagnostics);
            IncorrectRemoteIP.SetValue(device.ModemCurrentDiagnostics.Value.GetFlag(CurrentDiagnosticsValues.IncorrectRemoteIP), exModemDiagnostics);
            GSMGPRSRegistrationFailure.SetValue(device.ModemCurrentDiagnostics.Value.GetFlag(CurrentDiagnosticsValues.GSMGPRSRegistrationFailure), exModemDiagnostics);
            IncorrectRemotePort.SetValue(device.ModemCurrentDiagnostics.Value.GetFlag(CurrentDiagnosticsValues.IncorrectRemotePort), exModemDiagnostics);
            NoRegistration.SetValue(device.ModemCurrentDiagnostics.Value.GetFlag(CurrentDiagnosticsValues.NoRegistration), exModemDiagnostics);
            OtherSIMCardError.SetValue(device.ModemCurrentDiagnostics.Value.GetFlag(CurrentDiagnosticsValues.OtherSIMCardError), exModemDiagnostics);
            IncorrectPassword.SetValue(device.ModemCurrentDiagnostics.Value.GetFlag(CurrentDiagnosticsValues.IncorrectPassword), exModemDiagnostics);
            CCMBTimeSyncError.SetValue(device.ModemCurrentDiagnostics.Value.GetFlag(CurrentDiagnosticsValues.CCMBTimeSyncError), exModemDiagnostics);
            OtherNetworkFailures.SetValue(device.ModemCurrentDiagnostics.Value.GetFlag(CurrentDiagnosticsValues.OtherNetworkFailures), exModemDiagnostics);
            NetworkNoConnection.SetValue(device.ModemCurrentDiagnostics.Value.GetFlag(CurrentDiagnosticsValues.NetworkNoConnection), exModemDiagnostics);
            BlinkaAuthenticationFailure.SetValue(device.ModemCurrentDiagnostics.Value.GetFlag(CurrentDiagnosticsValues.BlinkaAuthenticationFailure), exModemDiagnostics);
            BlinkaError.SetValue(device.ModemCurrentDiagnostics.Value.GetFlag(CurrentDiagnosticsValues.BlinkaError), exModemDiagnostics);
            ExternalMemoryError.SetValue(device.ModemCurrentDiagnostics.Value.GetFlag(CurrentDiagnosticsValues.ExternalMemoryError), exModemDiagnostics);
            SelfCheckWDT.SetValue(device.ModemCurrentDiagnostics.Value.GetFlag(CurrentDiagnosticsValues.SelfCheckWDT), exModemDiagnostics);
            StackError.SetValue(device.ModemCurrentDiagnostics.Value.GetFlag(CurrentDiagnosticsValues.StackError), exModemDiagnostics);

            NoModemDiagnosticsIssues.SetValue(this.AreNoModemDiagnosticsIssues(), device.CurrentDiagnostics.ValueException);
            NoModemDiagnosticsIssues.Behavior.Description = device.ModemCurrentDiagnostics.IsValid && NoModemDiagnosticsIssues.Value ? ResourcesHelper.FindResourceString("CurrentDiagnosticNoIssuesDetected") : null;
        
            */

            Validate();
        }

        private string GetJanzMaximumDemandActivePowerDescription(IDeviceValue<double> maximumDemandActivePower)
        {
            string maximumDemandActivePowerDescription = maximumDemandActivePower.Value.FormatAsUIVolume();
            return maximumDemandActivePower.Timestamp != null ?
                string.Format("{0} ({1})", maximumDemandActivePowerDescription, maximumDemandActivePower.Timestamp.FormatAsUIDateTime())
                : maximumDemandActivePowerDescription;
        }

        public bool AreAllValidAndExpectedFor(CommunicationProfile commProfile)
        {
            bool isValid = true;

            if (commProfile == CommunicationProfile.PP4 || commProfile == CommunicationProfile.NBIoT)
            {
                isValid &= InstantGSMSignalDB.IsValidAndExpected;
                isValid &= PP3CellInfo.IsValidAndExpected;
                isValid &= SACCommunicationEnabled.IsValidAndExpected;
            }
            else
            {
                isValid &= PM1RFMode.IsValidAndExpected;
                isValid &= PM1TransmittingERPower.IsValidAndExpected;
                isValid &= RFChannel.IsValidAndExpected;
            }

            isValid &= SerialNumber.IsValidAndExpected;
            isValid &= AssociatedMeterSerialNumber.IsValidAndExpected;
            isValid &= MeteringPointID.IsValidAndExpected;
            isValid &= FirmwareVersion.IsValidAndExpected;
            isValid &= MetrologicalFirmwareVersion.IsValidAndExpected;
            isValid &= NonMetrologicalFirmwareVersion.IsValidAndExpected;
            isValid &= Disco.IsValidAndExpected;
            isValid &= LocalTime.IsValidAndExpected;
            isValid &= DaylightSavingsEnabled.IsValidAndExpected;
            isValid &= TimeZone.IsValidAndExpected;

            isValid &= StartOfConventionalGasDay.IsValidAndExpected;
            isValid &= ValveOutputState.Value;
            isValid &= VB.IsValidAndExpected;
            isValid &= VE.IsValidAndExpected;

            isValid &= AverageHourConvertedFlow.IsValidAndExpected;
            isValid &= AverageHourNotConvertedFlow.IsValidAndExpected;
            isValid &= AverageHourPressure.IsValidAndExpected;
            isValid &= AverageHourTemp.IsValidAndExpected;
            isValid &= QB.IsValidAndExpected;
            isValid &= QM.IsValidAndExpected;
            isValid &= CurrentPressure.IsValidAndExpected;
            isValid &= CurrentTemp.IsValidAndExpected;

            isValid &= ClockSynchronizationFailed.IsValidAndExpected;
            isValid &= MetrologicalEventLogComplete.IsValidAndExpected;
            isValid &= MetrologicalEventLogEqualOrMoreThan90Percent.IsValidAndExpected;
            isValid &= MeasurementAlgorithmInError.IsValidAndExpected;
            isValid &= GenericFailureOrSevereSoftwareError.IsValidAndExpected;

            isValid &= OverOrReverseFlow.IsValidAndExpected;
            isValid &= MemoryError.IsValidAndExpected;
            //isValid &= CopyOfLeastSignificantBitOfTheRegisterUNIOrTSDeviceStatus.IsValidAndExpected; //currently not considered as issue
            isValid &= BatteryLevelLessThan10Percent.IsValidAndExpected;
            isValid &= BatteryLevelCritical.IsValidAndExpected;
            //isValid &= DaylightSavingsActive.IsValidAndExpected;//currently not considered as issue

            isValid &= TamperingDetected.IsValidAndExpected;
            isValid &= ValveError.IsValidAndExpected;
            isValid &= GeneralAlarm.IsValidAndExpected;
            isValid &= PowerMainPowerOutage.IsValidAndExpected;
            isValid &= NoConnectionWithConverter.IsValidAndExpected;
            isValid &= MisalignedClock.IsValidAndExpected;
            isValid &= ConverterAlarm.IsValidAndExpected;
            isValid &= TempOutOfRange.IsValidAndExpected;
            isValid &= PressureOutOfRange.IsValidAndExpected;
            isValid &= FlowOutOfRange.IsValidAndExpected;
            isValid &= ValveErrorClosing.IsValidAndExpected;
            isValid &= ValveErrorOpening.IsValidAndExpected;
            isValid &= ValveCloseWithLeak.IsValidAndExpected;
            isValid &= Sync.IsValidAndExpected;

            isValid &= Calibro.IsValidAndExpected;
            isValid &= ModemStatus.IsValidAndExpected;
            return isValid;
        }

        public bool AreNoCurrentDiagnosticsIssues()
        {
            bool anyIssue = false;

            anyIssue |= ClockSynchronizationFailed.Value;
            anyIssue |= MetrologicalEventLogComplete.Value;
            anyIssue |= MetrologicalEventLogEqualOrMoreThan90Percent.Value;
            anyIssue |= MeasurementAlgorithmInError.Value;
            anyIssue |= GenericFailureOrSevereSoftwareError.Value;

            anyIssue |= OverOrReverseFlow.Value;
            anyIssue |= MemoryError.Value;
            anyIssue |= BatteryLevelLessThan10Percent.Value;
            anyIssue |= BatteryLevelCritical.Value;
            anyIssue |= TamperingDetected.Value;
            anyIssue |= ValveError.Value;
            anyIssue |= GeneralAlarm.Value;
            anyIssue |= PowerMainPowerOutage.Value;
            anyIssue |= NoConnectionWithConverter.Value;
            anyIssue |= MisalignedClock.Value;
            anyIssue |= ConverterAlarm.Value;
            anyIssue |= TempOutOfRange.Value;
            anyIssue |= PressureOutOfRange.Value;
            anyIssue |= FlowOutOfRange.Value;
            anyIssue |= ValveErrorClosing.Value;
            anyIssue |= ValveErrorOpening.Value;
            anyIssue |= ValveCloseWithLeak.Value;
            anyIssue |= Sync.Value;

            return !anyIssue;
        }

        public bool AreNoModemDiagnosticsIssues()
        {
            bool anyIssue = false;

            /*
            anyIssue |= BatteryLevelLessThan10Percent.Value;
            anyIssue |= SocketOpeningError.Value;
            anyIssue |= SIMCardLock.Value;
            anyIssue |= IncorrectPIN.Value;
            anyIssue |= NetworkNotFound.Value;
            anyIssue |= ModemClockSynchronizationFailed.Value;
            anyIssue |= EventLogComplete.Value;
            anyIssue |= EventLogEqualOrMoreThan90Percent.Value;
            anyIssue |= FCFWCRCError.Value;
            anyIssue |= FCParametersCRCError.Value;
            anyIssue |= ParamLogFull.Value;
            anyIssue |= ParamLog90Percent.Value;
            anyIssue |= DatabaseCorrupt.Value;
            anyIssue |= GeneralAlarm.Value;
            anyIssue |= IncorrectRemoteIP.Value;
            anyIssue |= GSMGPRSRegistrationFailure.Value;
            anyIssue |= IncorrectRemotePort.Value;
            anyIssue |= NoRegistration.Value;
            anyIssue |= OtherSIMCardError.Value;
            anyIssue |= IncorrectPassword.Value;
            anyIssue |= CCMBTimeSyncError.Value;
            anyIssue |= OtherNetworkFailures.Value;
            anyIssue |= NetworkNoConnection.Value;
            anyIssue |= BlinkaAuthenticationFailure.Value;
            anyIssue |= BlinkaError.Value;
            anyIssue |= ExternalMemoryError.Value;
            anyIssue |= SelfCheckWDT.Value;
            anyIssue |= StackError.Value;*/

            return !anyIssue;
        }

        protected override void OnDeviceContentChanged()
        {
            try
            {
                Bind();
            }
            catch (Exception ex)
            {
                TULogger.WriteError(ex);
                MessageBoxEx.ShowError(ex);
            }
        }
    }
}