using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Windows.Media;
using DBEnum;
using RETIAMM.BL.Settings;
using RETIAMM.BL.WorkOrder;
using RETIAMM.Common.Extensions;
using RETIAMM.Common.Observable;
using RETIAMM.Contracts;
using RETIAMM.Contracts.Devices;
using RETIAMM.CustomUI;
using RETIAMM.MVVM.Helpers;
using System.Windows;
using System.Linq.Expressions;
using ContractsResources = RETIAMM.Resources.Contracts.ResourcesHelper;
using RETIAMM.Common.IValue;
using RETIAMM.Contracts.WorkOrder;
using RETIAMM.Common;
using RETIAMM.Contracts.Comm.Layers;
using RETIAMM.BL.WorkOrder.Activities;
using RETIAMM.WorkOrder;
using RETIAMM.Common.Helpers;

namespace RETIAMM.Device.ViewModels.Gateway
{
    public class DeviceMainForGatewayViewModel : DeviceActivityReadBaseViewModel
    {
        public DeviceValueInfo<string> GeneralDiagnostics { get; protected set; }
        public DeviceValueInfo<string> Model { get; protected set; }
        public DeviceValueInfo<string> SerialNumber { get; protected set; }

        public DeviceValueInfo<string> NonMetrologicalFirmwareVersion { get; protected set; }
        public DeviceValueInfo<bool> DaylightSavingsEnabled { get; protected set; }
        public DeviceValueInfo<DateTime?> LocalTime { get; protected set; }
        public DeviceValueInfo<string> TimeZone { get; protected set; }
        public DeviceValueInfo<DeviceStatus> DeviceStatus { get; protected set; }
        public DeviceValueInfo<string> EventLogBookEntriesInUse { get; protected set; }

        public DeviceValueInfo<long?> Battery0RemainingUseTime { get; protected set; }
        public DeviceValueInfo<long?> Battery1RemainingUseTime { get; protected set; }
        public DeviceValueInfo<bool> SACCommunicationEnabled { get; protected set; }
        public DeviceValueInfo<string> PP3CellInfo { get; protected set; }

        public DeviceValueInfo<bool> ClockSynchronizationFailed { get; protected set; }
        public DeviceValueInfo<bool> GenericFailureOrSevereSoftwareError { get; protected set; }
        public DeviceValueInfo<bool> MemoryError { get; protected set; }
        public DeviceValueInfo<bool> BatteryLevelLessThan10Percent { get; protected set; }
        public DeviceValueInfo<bool> TamperingDetected { get; protected set; }
        public DeviceValueInfo<bool> NoCurrentDiagnosticsIssues { get; protected set; }

        public DeviceValueInfo<string> NotEnrolledDetectedListEntriesInfo { get; protected set; }
        public DeviceValueInfo<string> EnrolledDetectedListEntriesInfo { get; protected set; }
        public DeviceValueInfo<string> WhiteListEntriesInfo { get; protected set; }

        public DeviceValueInfo<string> PM1TransmittingERPower { get; protected set; }
        public DeviceValueInfo<string> PM1TransmittingERPower2 { get; protected set; }
        public DeviceValueInfo<string> PM1TransmittingERPower3 { get; protected set; }
        public DeviceValueInfo<string> PM1TransmittingERPower4 { get; protected set; }
        public DeviceValueInfo<string> PM1TransmittingERPower5 { get; protected set; }
        public DeviceValueInfo<string> PM1TransmittingERPower6 { get; protected set; }

        public DeviceMainForGatewayViewModel(WorkOrderPerformViewModel parent)
            : base(parent, null, validateAfterUILoaded: false)
        {
        }

        protected override void Initialize()
        {
            Model = new DeviceValueInfo<string>(this, "Model", vi => new DeviceDefaultBehavior(vi));

            SerialNumber = new DeviceValueInfo<string>(this, "SerialNumber", vi => new DeviceDefaultBehavior(vi));

            NonMetrologicalFirmwareVersion = new DeviceValueInfo<string>(this, "NonMetrologicalFirmwareVersion", vi => new DeviceDefaultBehavior(vi));

            DaylightSavingsEnabled = new DeviceValueInfo<bool>(this, "DaylightSavingsEnabled", vi => new DeviceDefaultBehavior(vi));

            LocalTime = new DeviceValueInfo<DateTime?>(this, "LocalTime", vi => new DeviceLocalTimeBehavior(vi));
            TimeZone = new DeviceValueInfo<string>(this, "TimeZone", vi => new DeviceDefaultBehavior(vi));

            DeviceStatus = new DeviceValueInfo<DeviceStatus>(this, "DeviceStatus", vi => new DeviceStatusBehavior(vi));

            EventLogBookEntriesInUse = new DeviceValueInfo<string>(this, "EventLogBookEntriesInUse", vi => new DeviceDefaultBehavior(vi));

            Battery0RemainingUseTime = new DeviceValueInfo<long?>(this, "Battery0RemainingUseTime", vi => new DeviceDefaultBehavior(vi));
            Battery1RemainingUseTime = new DeviceValueInfo<long?>(this, "Battery1RemainingUseTime", vi => new DeviceDefaultBehavior(vi));

            SACCommunicationEnabled = new DeviceValueInfo<bool>(this, "SACCommunicationEnabled", vi => new SACCommunicationEnabledBehavior(vi));

            PP3CellInfo = new DeviceValueInfo<string>(this, "PP3CellInfo", vi => new DeviceDefaultBehavior(vi));

            //Diagnostica
            ClockSynchronizationFailed = new DeviceValueInfo<bool>(this, "ClockSynchronizationFailed", vi => new CurrentDiagnosticsFlagBehavior(vi));

            GenericFailureOrSevereSoftwareError = new DeviceValueInfo<bool>(this, "GenericFailureOrSevereSoftwareError", vi => new CurrentDiagnosticsFlagBehavior(vi));

            MemoryError = new DeviceValueInfo<bool>(this, "MemoryError", vi => new CurrentDiagnosticsFlagBehavior(vi));

            BatteryLevelLessThan10Percent = new DeviceValueInfo<bool>(this, "BatteryLevelLessThan10Percent", vi => new CurrentDiagnosticsFlagBehavior(vi));

            TamperingDetected = new DeviceValueInfo<bool>(this, "TamperingDetected", vi => new CurrentDiagnosticsFlagBehavior(vi));

            NoCurrentDiagnosticsIssues = new DeviceValueInfo<bool>(this, "NoCurrentDiagnosticsIssues", vi => new CurrentDiagnosticsIssuePresenceBehavior(vi));

            GeneralDiagnostics = new DeviceValueInfo<string>(this, "GeneralDiagnostics", vi => new DeviceGeneralDiagnosticsBehavior(vi, IsDeviceConnected, IsCurrentDiagnosticsValid));


            NotEnrolledDetectedListEntriesInfo = new DeviceValueInfo<string>(this, "NotEnrolledDetectedListEntriesInfo", vi => new DeviceDefaultBehavior(vi));
            EnrolledDetectedListEntriesInfo = new DeviceValueInfo<string>(this, "EnrolledDetectedListEntriesInfo", vi => new DeviceDefaultBehavior(vi));
            WhiteListEntriesInfo = new DeviceValueInfo<string>(this, "WhiteListEntriesInfo", vi => new DeviceDefaultBehavior(vi));

            PM1TransmittingERPower = new DeviceValueInfo<string>(this, "PM1TransmittingERPower", vi => new DeviceDefaultBehavior(vi));
            PM1TransmittingERPower2 = new DeviceValueInfo<string>(this, "PM1TransmittingERPower2", vi => new DeviceDefaultBehavior(vi));
            PM1TransmittingERPower3 = new DeviceValueInfo<string>(this, "PM1TransmittingERPower3", vi => new DeviceDefaultBehavior(vi));
            PM1TransmittingERPower4 = new DeviceValueInfo<string>(this, "PM1TransmittingERPower4", vi => new DeviceDefaultBehavior(vi));
            PM1TransmittingERPower5 = new DeviceValueInfo<string>(this, "PM1TransmittingERPower5", vi => new DeviceDefaultBehavior(vi));
            PM1TransmittingERPower6 = new DeviceValueInfo<string>(this, "PM1TransmittingERPower6", vi => new DeviceDefaultBehavior(vi));

            this.HeaderTitle = ResourcesHelper.FindResourceString("Device");
            this.HeaderIcon = ResourcesHelper.ImageHeaderDeviceMain;
        }

        private bool IsDeviceConnected()
        {
            return WorkOrder.Device.CommSessionData.IsConnected;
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

            NonMetrologicalFirmwareVersion.GetValuesFrom(device.NonMetrologicalFirmwareVersion, true);
            NonMetrologicalFirmwareVersion.Behavior.Description = device.NonMetrologicalFirmwareVersion.Value;

            DaylightSavingsEnabled.GetValuesFrom(device.DaylightSavingsEnabled);
            DaylightSavingsEnabled.IsExpected = !IsIntegrationMode || activity == null
                                                || activity.DB.AutoDst.Value == null
                                                || device.DaylightSavingsEnabled.Value == (activity.DB.AutoDst.Value == AutoDSTValues.Automatica);

            DaylightSavingsEnabled.Behavior.Description = device.DaylightSavingsEnabled.IsValid ? (device.DaylightSavingsEnabled.Value ? ResourcesHelper.FindResourceString("MessageEnabled") : ResourcesHelper.FindResourceString("MessageDisabled")) : null;

            LocalTime.SetValue(device.LocalTime.IsValid ? device.LocalTime.Value : (DateTime?)null, device.LocalTime.ValueException);
            LocalTime.IsExpected = (DateTime.Now - device.LocalTime.Value).TotalMinutes < RETIAMMSettings.MaxDeviceDateTimeDeviationMinutes;

            KvpStringObservableCollection timeZones = ObservableCollectionsHelper.UITimezones();
            string timeZoneDBValue = device.TimeZone.Value != null ? DBEnum<KnownTimeZoneValues>.GetDBValue(device.TimeZone.Value.Value) : string.Empty;
            KVStringPair kvpTimeZone = timeZones.FirstOrDefault(x => x.Key == timeZoneDBValue);
            TimeZone.SetValue(device.TimeZone.IsValid && kvpTimeZone != null ? kvpTimeZone.Key : null, device.TimeZone.ValueException);
            TimeZone.IsExpected = !IsIntegrationMode || activity == null || activity.DB.TimeZone.Value == null || device.TimeZone.Value == activity.DB.TimeZone.Value;
            TimeZone.Behavior.Description = kvpTimeZone != null ? kvpTimeZone.Value : null;

            DeviceStatus.GetValuesFrom(device.Status);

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

            Battery0RemainingUseTime.SetValue(device.Battery0.IsValid ? device.Battery0.Value.RemainingUseTime.Content : (long?)null, device.Battery0.ValueException);
            Battery1RemainingUseTime.SetValue(device.Battery1.IsValid ? device.Battery1.Value.RemainingUseTime.Content : (long?)null, device.Battery1.ValueException);

            SACCommunicationEnabled.SetValue(device.SACCommunicationEnabled.Value, device.SACCommunicationEnabled.ValueException, device.SACCommunicationEnabled.IsExpected);

            PP3CellInfo.GetValuesFrom(device.PP3CellInfo, true);
            PP3CellInfo.Behavior.Description = device.PP3CellInfo.Value;

            PM1TransmittingERPower.SetValue(device.PM1TransmittingERPower.IsValid ? device.PM1TransmittingERPower.Value.ToString() : null, device.PM1TransmittingERPower.ValueException);
            PM1TransmittingERPower2.SetValue(device.PM1TransmittingERPower2.IsValid ? device.PM1TransmittingERPower2.Value.ToString() : null, device.PM1TransmittingERPower2.ValueException);
            PM1TransmittingERPower3.SetValue(device.PM1TransmittingERPower3.IsValid ? device.PM1TransmittingERPower3.Value.ToString() : null, device.PM1TransmittingERPower3.ValueException);
            PM1TransmittingERPower4.SetValue(device.PM1TransmittingERPower4.IsValid ? device.PM1TransmittingERPower4.Value.ToString() : null, device.PM1TransmittingERPower4.ValueException);
            PM1TransmittingERPower5.SetValue(device.PM1TransmittingERPower5.IsValid ? device.PM1TransmittingERPower5.Value.ToString() : null, device.PM1TransmittingERPower5.ValueException);
            PM1TransmittingERPower6.SetValue(device.PM1TransmittingERPower6.IsValid ? device.PM1TransmittingERPower6.Value.ToString() : null, device.PM1TransmittingERPower6.ValueException);

            PM1TransmittingERPower.Behavior.Description = PM1TransmittingERPower.Value;
            PM1TransmittingERPower2.Behavior.Description = PM1TransmittingERPower2.Value;
            PM1TransmittingERPower3.Behavior.Description = PM1TransmittingERPower3.Value;
            PM1TransmittingERPower4.Behavior.Description = PM1TransmittingERPower4.Value;
            PM1TransmittingERPower5.Behavior.Description = PM1TransmittingERPower5.Value;
            PM1TransmittingERPower6.Behavior.Description = PM1TransmittingERPower6.Value;

            if (device.CurrentDiagnostics.Value == null)
                device.CurrentDiagnostics.SetValue(new CurrentDiagnosticsFlags(), device.CurrentDiagnostics.ValueException);

            ValueExceptionBase exDiagnostics = WorkOrder.Device.CurrentDiagnostics.ValueException;

            ClockSynchronizationFailed.SetValue(device.CurrentDiagnostics.Value.GetFlag(CurrentDiagnosticsValues.ClockSynchronizationFailed), exDiagnostics);
            ClockSynchronizationFailed.Behavior.Description = ResourcesHelper.FindResourceString("ClockSynchronizationFailed");

            GenericFailureOrSevereSoftwareError.SetValue(device.CurrentDiagnostics.Value.GetFlag(CurrentDiagnosticsValues.GenericFailureOrSevereSoftwareError), exDiagnostics);
            GenericFailureOrSevereSoftwareError.Behavior.Description = ResourcesHelper.FindResourceString("GenericFailureOrSevereSoftwareError");

            MemoryError.SetValue(device.CurrentDiagnostics.Value.GetFlag(CurrentDiagnosticsValues.MemoryError), exDiagnostics);
            MemoryError.Behavior.Description = ResourcesHelper.FindResourceString("MemoryError");

            BatteryLevelLessThan10Percent.SetValue(device.CurrentDiagnostics.Value.GetFlag(CurrentDiagnosticsValues.BatteryLevelLessThan10Percent), exDiagnostics);
            BatteryLevelLessThan10Percent.Behavior.Description = ResourcesHelper.FindResourceString("BatteryLevelLessThan10Percent");

            TamperingDetected.SetValue(device.CurrentDiagnostics.Value.GetFlag(CurrentDiagnosticsValues.TamperingDetected), exDiagnostics);
            TamperingDetected.Behavior.Description = ResourcesHelper.FindResourceString("TamperingDetected");

            NoCurrentDiagnosticsIssues.SetValue(this.AreNoCurrentDiagnosticsIssues(), device.CurrentDiagnostics.ValueException);
            NoCurrentDiagnosticsIssues.Behavior.Description = device.CurrentDiagnostics.IsValid && NoCurrentDiagnosticsIssues.Value ? ResourcesHelper.FindResourceString("CurrentDiagnosticNoIssuesDetected") : null;

            Validate();
        }

        public bool AreAllValidAndExpectedFor(CommunicationProfile commProfile)
        {
            bool isValid = true;

            isValid &= PP3CellInfo.IsValidAndExpected;

            isValid &= PM1TransmittingERPower.IsValidAndExpected;
            isValid &= PM1TransmittingERPower2.IsValidAndExpected;
            isValid &= PM1TransmittingERPower3.IsValidAndExpected;
            isValid &= PM1TransmittingERPower4.IsValidAndExpected;
            isValid &= PM1TransmittingERPower5.IsValidAndExpected;
            isValid &= PM1TransmittingERPower6.IsValidAndExpected;

            isValid &= SerialNumber.IsValidAndExpected;
            isValid &= NonMetrologicalFirmwareVersion.IsValidAndExpected;
            isValid &= LocalTime.IsValidAndExpected;
            isValid &= DaylightSavingsEnabled.IsValidAndExpected;
            isValid &= TimeZone.IsValidAndExpected;

            isValid &= ClockSynchronizationFailed.IsValidAndExpected;
            isValid &= GenericFailureOrSevereSoftwareError.IsValidAndExpected;
            isValid &= MemoryError.IsValidAndExpected;
            //isValid &= CopyOfLeastSignificantBitOfTheRegisterUNIOrTSDeviceStatus.IsValidAndExpected; //currently not considered as issue
            isValid &= BatteryLevelLessThan10Percent.IsValidAndExpected;
            isValid &= TamperingDetected.IsValidAndExpected;
            //isValid &= DaylightSavingsActive.IsValidAndExpected;//currently not considered as issue

            isValid &= SACCommunicationEnabled.IsValidAndExpected;

            return isValid;
        }

        public bool AreNoCurrentDiagnosticsIssues()
        {
            bool anyIssue = false;

            anyIssue |= ClockSynchronizationFailed.Value;
            anyIssue |= GenericFailureOrSevereSoftwareError.Value;
            anyIssue |= MemoryError.Value;
            //anyIssue |= CopyOfLeastSignificantBitOfTheRegisterUNIOrTSDeviceStatus.Value; //currently not considered as issue
            anyIssue |= BatteryLevelLessThan10Percent.Value;
            //anyIssue |= DaylightSavingsActive.Value; //currently not considered as issue
            anyIssue |= TamperingDetected.Value;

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