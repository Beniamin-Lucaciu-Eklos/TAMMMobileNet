using DBEnum;
using RETIAMM.BL.WorkOrder;
using RETIAMM.Common.Devices;
using RETIAMM.Common.Events;
using RETIAMM.Common.Extensions;
using RETIAMM.Common.IValue;
using RETIAMM.Common.Observable;
using RETIAMM.Contracts;
using RETIAMM.Contracts.Devices;
using RETIAMM.Contracts.Devices.Enigma;
using RETIAMM.Contracts.Devices.Readings.Logging;
using RETIAMM.Contracts.IValue;
using RETIAMM.CustomUI;
using RETIAMM.Device;
using RETIAMM.Device.Controls.Communication;
using RETIAMM.Device.Controls.Communication.Sim;
using RETIAMM.Device.Controls.WakeUp;
using RETIAMM.Device.ViewModels.Enigma;
using RETIAMM.Device.ViewModels.Meter;
using RETIAMM.MVVM.Helpers;
using RETIAMM.MVVM.ModernUI.Behaviors;
using RETIAMM.MVVM.ViewModels;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Expressions;
using System.Net;
using System.Windows.Media;
using ClientResources = RETIAMM.Resources.ResourcesHelper;

namespace RETIAMM.Extensions
{
    public enum ValidationErrorSymbol
    {
        [DBValue("/")]
        Mismatch,
        [DBValue("-")]
        Warning,
        [DBValue("i")]
        Info,
        [DBValue("!")]
        Fatal,
    }

    public static class ValidationExtensions
    {
        public static IValueInfoRule AddValidationForAlwaysInWarning<TProperty>(this ViewModelBase vm, Expression<Func<TProperty>> property)
            where TProperty : IValueInfo
        {
            return vm.AddValidationFor<TProperty>(property)
                .When(() => true)
                .UseAsWarning()
                .UseStyleForMismatch();
        }

        public static IValueInfoRule AddValidationForAlwaysInFatalError<TProperty>(this ViewModelBase vm, Expression<Func<TProperty>> property)
            where TProperty : IValueInfo
        {
            return vm.AddValidationFor<TProperty>(property)
                .When(() => true)
                .UseBrokenDescription(() => "AlwaysInFatalError")
                .UseStyleForFatal<TProperty>();
        }

        public static IValueInfoRule AddValidationForFatal<TProperty>(this ViewModelBase vm, Expression<Func<TProperty>> property)
            where TProperty : IValueInfo
        {
            return vm.AddValidationFor<TProperty>(property)
                .UseBrokenDescription(() => ResourcesHelper.UIMessage_ThisFiedIsRequired)
                .UseStyleForFatal<TProperty>();

        }

        public static IValueInfoRule AddValidationForWarning<TProperty>(this ViewModelBase vm, Expression<Func<TProperty>> property, Func<string> errorMessage)
            where TProperty : IValueInfo
        {
            return vm.AddValidationFor<TProperty>(property)
                            .UseBrokenDescription(errorMessage)
                            .UseAsWarning()
                            .UseStyleForMismatch();
        }

        public static IValueInfoRule AddValidationForMismatch<TProperty>(this ViewModelBase vm, Expression<Func<TProperty>> property)
            where TProperty : IValueInfo
        {
            return vm.AddValidationFor<TProperty>(property)
                            .UseBrokenDescription(() => ResourcesHelper.WARNINGTheValueEnteredIsDifferentFromThatSeenInTheDevice)
                            .UseAsWarning()
                            .UseStyleForMismatch();
        }

        public static IValueInfoRule AddValidationForLengthConstraint<TProperty>(this ViewModelBase vm, Expression<Func<TProperty>> property, int constraintLength, bool asWarning)
            where TProperty : IValueInfo<string>
        {
            Func<TProperty> getProperty = property.Compile();
            string errorMessage = string.Format(ResourcesHelper.FindResourceString("UIMessage_ThisFieldHasLengthConstraint"), constraintLength);

            return vm.AddValidationFor<TProperty>(property)
                            .When(() => getProperty().Value.Length != constraintLength)
                            .ExceptWhen(() => getProperty().Value.IsNullOrWhiteSpace())
                            .UseBrokenDescription(() => errorMessage)
                            .UseAsWarningIf(asWarning)
                            .OnBehavior(x =>
                            {
                                x.ErrorBackground = ResourcesHelper.DeviceErrorBrush;
                                x.ErrorForeground = new SolidColorBrush(Colors.White);
                                x.ErrorSymbol = constraintLength.ToString();
                            });
        }

        public static IValueInfoRule AddValidationForMandatorySelection<TProperty>(this ViewModelBase vm, Expression<Func<TProperty>> property)
            where TProperty : IValueInfo
        {
            return vm.AddValidationFor<TProperty>(property)
                             .UseBrokenDescription(ResourcesHelper.MessageSelectionMandatory)
                             .UseStyleForFatal<TProperty>();
        }

        public static IValueInfoRule AddValidationForWorkOrderCompletion<TProperty>(this ViewModelBase vm, Expression<Func<TProperty>> property)
            where TProperty : IValueInfo
        {
            return vm.AddValidationFor<TProperty>(property)
                        .UseBrokenDescription(() => ResourcesHelper.UIMessage_ThisFiedIsRequiredForCompletion)
                        .UseAsWarning()
                        .OnBehavior(x => x.ErrorSymbol = DBEnum<ValidationErrorSymbol>.GetDBValue(ValidationErrorSymbol.Warning));
        }

        public static void AddValidationForMeteringPointID(this ViewModelBase vm, Expression<Func<IValueInfo<string>>> meteringPointID,
                                                bool isDelayedValidation, Func<IDevice> fDevice, RETIAMMValueInfo<string> viMeteringPointID)
        {
            int maxLength = fDevice().Model.Service != DeviceService.Electric ? (new Organizer()).GetPdrMaxLength(x => x.MeteringPointID) : (new Organizer()).GetPodMaxLength(x => x.MeteringPointID);
            Func<IValueInfo<string>> getMeteringPointID = meteringPointID.Compile();

            getMeteringPointID().MaxLength = maxLength;

            if (fDevice().Model.Service != DeviceService.Electric)
            {
                vm.AddValidationForFatal(meteringPointID)
                        .When(() => getMeteringPointID().Value.IsNullOrWhiteSpace())
                        .ExceptWhenNot(() => UIDeviceRules.IsMeteringPointIDSupported(fDevice().Model))
                        .UseDelayedValidation(isDelayedValidation);

                vm.AddValidationForLengthConstraint(meteringPointID, maxLength, false)
                        .ExceptWhenNot(() => UIDeviceRules.IsMeteringPointIDSupported(fDevice().Model))
                        .UseDelayedValidation(isDelayedValidation);
            }

            vm.AddValidationForMismatch(() => getMeteringPointID())
                    .When(() =>
                    {
                        bool isMismatch = false;
                        if (fDevice().MeteringPointID.IsValid)
                            isMismatch = viMeteringPointID.Value != fDevice().MeteringPointID.Value;

                        return isMismatch;
                    })
                    .ExceptWhenNot(() => UIDeviceRules.IsMeteringPointIDSupported(fDevice().Model));
        }

        public static void AddValidationForPin<TProperty>(this ViewModelBase vm, Expression<Func<TProperty>> targetProperty, Func<string> getPin, Func<string> getMismatchPin, IDeviceValue deviceValuePin, bool useAsMandatory, Func<bool> fExceptFromValidation)
            where TProperty : IValueInfo<string>
        {
            int maxLength = new OrganizerRows().GetMaxLength(x => x.SimPin);

            vm.AddValidationForLengthConstraint(targetProperty, maxLength, false)
                    .ExceptWhen(() => fExceptFromValidation())
                    .ExceptWhen(() => getPin().IsNullOrWhiteSpace());

            vm.AddValidationForFatal(targetProperty)
                    .When(() => getPin().IsNullOrWhiteSpace())
                    .ExceptWhenNot(() => useAsMandatory)
                    .ExceptWhen(fExceptFromValidation);

            vm.AddValidationForMismatch(targetProperty)
              .When(() =>
              {
                  bool isMismatch = false;
                  if (deviceValuePin.IsValid)
                      isMismatch = getPin().FormatAsUIPin() != getMismatchPin().FormatAsUIPin();

                  return isMismatch;
              })
              .ExceptWhen(fExceptFromValidation);
        }

        public static void AddValidationForPPPUsernameAndPassword(this ViewModelBase vm, Expression<Func<IValueInfo<string>>> username, Expression<Func<IValueInfo<string>>> password, Func<BLWorkOrder> getWorkOrder, bool isDelayedValidation, Func<bool> fExceptFromValidation)
        {
            Func<IValueInfo<string>> getUsername = username.Compile();
            Func<IValueInfo<string>> getPassword = password.Compile();

            OrganizerRows organizerRows = new OrganizerRows();

            getUsername().MaxLength = organizerRows.GetMaxLength(x => x.ApnUsn);
            vm.AddValidationForFatal(username)
                .When(() => getUsername().Value.IsNullOrWhiteSpace() && !getPassword().Value.IsNullOrWhiteSpace())
                .UseDelayedValidation(isDelayedValidation)
                .ExceptWhen(fExceptFromValidation);

            vm.AddValidationForMismatch(username)
              .When(() =>
              {
                  bool isMismatch = false;
                  if (getWorkOrder().Device.Username.IsValid)
                      isMismatch = getUsername().Value.NullIfEmpty() != getWorkOrder().Device.Username.Value.NullIfEmpty();

                  return isMismatch;
              })
              .UseDelayedValidation(isDelayedValidation)
              .ExceptWhen(fExceptFromValidation);

            getPassword().MaxLength = organizerRows.GetMaxLength(x => x.ApnPwd);

            vm.AddValidationForMismatch(password)
              .When(() =>
              {
                  bool isMismatch = false;
                  if (getWorkOrder().Device.Password.IsValid)
                      isMismatch = getPassword().Value.NullIfEmpty() != getWorkOrder().Device.Password.Value.NullIfEmpty();

                  return isMismatch;
              })
              .UseDelayedValidation(isDelayedValidation)
              .ExceptWhen(fExceptFromValidation);
        }

        private static IValueInfoRule UseStyleForFatal<TProperty>(this IValueInfoRule rule)
            where TProperty : IValueInfo
        {
            return rule.OnBehavior(x =>
            {
                x.ErrorBackground = ResourcesHelper.DeviceErrorBrush;
                x.ErrorForeground = new SolidColorBrush(Colors.White);
                x.ErrorSymbol = DBEnum<ValidationErrorSymbol>.GetDBValue(ValidationErrorSymbol.Fatal);
            });
        }

        private static IValueInfoRule UseStyleForMismatch(this IValueInfoRule rule)
        {
            return rule.OnBehavior(x =>
            {
                x.ErrorBackground = ResourcesHelper.FindResourceAs<SolidColorBrush>("UWPValidationWarningBrush");
                x.ErrorForeground = new SolidColorBrush(Colors.White);
                x.ErrorSymbol = DBEnum<ValidationErrorSymbol>.GetDBValue(ValidationErrorSymbol.Mismatch);
            });
        }

        public static IValueInfoRule UseStyleForWarning(this IValueInfoRule rule)
        {
            return rule.OnBehavior(x =>
            {
                x.ErrorBackground = ResourcesHelper.FindResourceAs<SolidColorBrush>("UWPValidationWarningBrush");
                x.ErrorForeground = new SolidColorBrush(Colors.White);
                x.ErrorSymbol = DBEnum<ValidationErrorSymbol>.GetDBValue(ValidationErrorSymbol.Warning);
            });
        }

        public static IValueInfoRule UseStyleForInfo(this IValueInfoRule rule)
        {
            return rule.OnBehavior(x =>
            {
                x.ErrorBackground = ResourcesHelper.FindResourceAs<SolidColorBrush>("UWPValidationWarningBrush");
                x.ErrorForeground = new SolidColorBrush(Colors.White);
                x.ErrorSymbol = DBEnum<ValidationErrorSymbol>.GetDBValue(ValidationErrorSymbol.Info);
            });
        }

        private static bool HasDeviceMismatch<TValue>(IDeviceValue<TValue> deviceValue, TValue currentValue)
        {
            return deviceValue != null
                && deviceValue.IsValid
                && !EqualityComparer<TValue>.Default.Equals(currentValue, deviceValue.Value);
        }

        private static bool HasDeviceMismatch<TValue>(IDeviceValue<TValue> deviceValue, Func<TValue> getCurrentValue)
        {
            return deviceValue != null
                && deviceValue.IsValid
                && !EqualityComparer<TValue>.Default.Equals(getCurrentValue(), deviceValue.Value);
        }

        public static void AddValidationForSelectedDeviceStatus(this ViewModelBase vm, IValueInfo<KVDeviceStatusPair> selectedDeviceStatus, Func<BLWorkOrder> getWorkOrder)
        {
            vm.AddValidationForFatal(() => selectedDeviceStatus)
              .When(() => selectedDeviceStatus.Value == null);

            vm.AddValidationForMismatch(() => selectedDeviceStatus)
            .When(() =>
            {
                var deviceStatus = getWorkOrder().Device.Status;
                return selectedDeviceStatus.Value == null || HasDeviceMismatch(deviceStatus, selectedDeviceStatus.Value.Key);
            });
        }

        public static void AddValidationForSelectedBattery(this ViewModelBase vm, IValueInfo<KVPair<Batteries, string>> selectedBattery)
        {
            selectedBattery.SetValidationContext(vm);
            vm.AddValidationForFatal(() => selectedBattery)
              .When(() => selectedBattery.Value == null);
        }

        public static void AddValidationForBatteryCapacity(this ViewModelBase vm, IValueInfo<int?> batteryCapacity)
        {
            vm.AddValidationForFatal(() => batteryCapacity)
              .UseBrokenDescription(ResourcesHelper.NotInRangeMessageMask(1, int.MaxValue))
              .When(() => batteryCapacity.Value == null);
        }

        public static void AddValidationForTotOperationDurationMinutes(this ViewModelBase vm, IValueInfo<ushort?> totOperationDurationMinutes)
        {
            vm.AddValidationForFatal(() => totOperationDurationMinutes)
              .When(() => totOperationDurationMinutes.Value == null);
        }

        public static void AddValidationForNotInRangeTotOperationDurationMinutes(this ViewModelBase vm, IDeviceModel model, IValueInfo<ushort?> totOperationDurationMinutes)
        {
            vm.AddValidationForFatal(() => totOperationDurationMinutes)
              .UseBrokenDescription(ResourcesHelper.NotInRangeMessageMask(1, int.MaxValue))
              .When(() => totOperationDurationMinutes.Value == null || !totOperationDurationMinutes.Value.HasValue || totOperationDurationMinutes.Value.Value < 1)
              .ExceptWhenNot(() => UIDeviceRules.IsBatteryChangeDLMSUniTSSupported(model));
        }

        public static void AddValidationForAnyBatterySelected(this ViewModelBase vm, IValueInfo<bool> anyBatterySelected)
        {
            vm.AddValidationForFatal(() => anyBatterySelected)
              .WhenNot(() => anyBatterySelected.Value);
        }

        public static void AddValidationForSelectedBatteryType(this ViewModelBase vm, IValueInfo<KVPair<BatteryTypes, string>> selectedBatteryType)
        {
            vm.AddValidationForFatal(() => selectedBatteryType)
              .When(() => selectedBatteryType.Value == null);
        }

        public static void AddValidationForBattery(this ViewModelBase vm, IValueInfo<bool> battery, Func<BLWorkOrder> getWorkOrder, bool authorization, bool isBatterySupported)
        {
            vm.AddValidationForMismatch(() => battery)
              .When(() =>
              {
                  bool isMismatch = false;
                  if (getWorkOrder().Device.BatteryChangeSettings.IsValid)
                      isMismatch = battery.Value != authorization;

                  return isMismatch;
              })
              .ExceptWhenNot(() => isBatterySupported);
        }

        public static void AddValidationForCapacity(this ViewModelBase vm, IValueInfo<int?> capacity, Func<BLWorkOrder> getWorkOrder)
        {
            vm.AddValidationForFatal(() => capacity)
              .UseBrokenDescription(ResourcesHelper.NotInRangeMessageMask(1, int.MaxValue))
              .When(() => capacity.Value == null)
              .ExceptWhenNot(() => UIDeviceRules.IsBatteryChangeDLMSUniTSSupported(getWorkOrder().Device.Model));
        }

        public static void AddValidationForCloneConfiguration(this ViewModelBase vm, IValueInfo<KVStringPair> selectedCloneConfigurationMode,
            IValueInfo<string> xmlImportFileName, IValueInfo<string> xmlExportFileName)
        {
            vm.AddValidationForFatal(() => selectedCloneConfigurationMode)
              .When(() => selectedCloneConfigurationMode.Value == null);

            vm.AddValidationForFatal(() => xmlImportFileName)
              .When(() => xmlImportFileName.Value.IsNullOrWhiteSpace())
              .ExceptWhenNot(() => selectedCloneConfigurationMode.Value.With(x => x.Key) == DBEnum<CloneConfigurationMode>.GetDBValue(CloneConfigurationMode.Import));

            vm.AddValidationForFatal(() => xmlExportFileName)
              .When(() => xmlExportFileName.Value.IsNullOrWhiteSpace())
              .ExceptWhenNot(() => selectedCloneConfigurationMode.Value.With(x => x.Key) == DBEnum<CloneConfigurationMode>.GetDBValue(CloneConfigurationMode.Export));
        }

        public static void AddValidationForClientItemSelectedCommunicationType(this ClientItemViewModel vm, RETIAMMViewModelBase context,
                                                                                DeviceValueInfo<RemoteClient> originalValue, bool isSupported)
        {
            vm.SelectedCommunicationType.SetValidationContext(context);

            context.AddValidationForFatal(() => vm.SelectedCommunicationType)
              .ExceptWhenNot(() => isSupported)
              .When(() => vm.SelectedCommunicationType.Value == null);

            context.AddValidationForMismatch(() => vm.SelectedCommunicationType)
              .ExceptWhenNot(() => isSupported)
              .When(() =>
              {
                  bool isMismatch = false;
                  if (originalValue.IsValid)
                      isMismatch = vm.SelectedCommunicationType.Value.With(x => x.Key) != DBEnum<CommunicationTypes>.GetDBValue(originalValue.Value.Type);

                  return isMismatch;
              })
              .ExceptWhen(() => vm.SelectedCommunicationType.Value == null);
        }

        public static void AddValidationForClientItemIPAddress(this ClientItemViewModel vm, RETIAMMViewModelBase context,
                                                                DeviceValueInfo<RemoteClient> originalValue, bool isSupported)
        {
            vm.IPAddress.SetValidationContext(context);

            context.AddValidationForFatal(() => vm.IPAddress)
                   .ExceptWhenNot(() => isSupported)
                   .When(() => vm.ShowGprsView.Value && vm.IPAddress.Value.IsNullOrWhiteSpace());

            context.AddValidationForMismatch(() => vm.IPAddress)
                   .ExceptWhenNot(() => isSupported)
                   .When(() =>
                   {
                       bool isMismatch = false;
                       bool isGPRSCommunicationType = vm.ShowGprsView.Value;

                       if (isGPRSCommunicationType && originalValue.IsValid)
                           isMismatch = vm.IPAddress.Value != originalValue.Value.With(x => x.IPAddress);
                       else if (isGPRSCommunicationType)
                           isMismatch = true;

                       return isMismatch;
                   })
                   .ExceptWhen(() => vm.SelectedCommunicationType.Value == null);
        }

        public static void AddValidationForClientItemPort(this ClientItemViewModel vm, RETIAMMViewModelBase context,
                                                            DeviceValueInfo<RemoteClient> originalValue, bool isSupported)
        {
            vm.Port.SetValidationContext(context);

            context.AddValidationForFatal(() => vm.Port)
                   .ExceptWhenNot(() => isSupported)
                   .When(() => vm.ShowGprsView.Value && vm.Port.Value.IsNullOrWhiteSpace());

            context.AddValidationForMismatch(() => vm.Port)
                   .ExceptWhenNot(() => isSupported)
                   .When(() =>
                   {
                       bool isMismatch = false;
                       bool isGPRSCommunicationType = vm.ShowGprsView.Value;

                       if (isGPRSCommunicationType && originalValue.IsValid)
                           isMismatch = vm.Port.Value != originalValue.Value.With(y => y.Port);
                       else if (isGPRSCommunicationType)
                           isMismatch = true;

                       return isMismatch;
                   })
                   .ExceptWhen(() => vm.SelectedCommunicationType.Value == null);
        }

        public static void AddValidationForClientItemTelephone(this ClientItemViewModel vm, RETIAMMViewModelBase context,
                                                                DeviceValueInfo<RemoteClient> originalValue, bool isSupported)
        {
            vm.Telephone.SetValidationContext(context);

            context.AddValidationForFatal(() => vm.Telephone)
                   .ExceptWhenNot(() => isSupported)
                   .When(() => vm.ShowGsmView.Value && vm.Telephone.Value.IsNullOrWhiteSpace());

            context.AddValidationForMismatch(() => vm.Telephone)
                   .ExceptWhenNot(() => isSupported)
                   .When(() =>
                   {
                       bool isMismatch = false;
                       bool isGSMCommunicationType = vm.ShowGsmView.Value;

                       if (isGSMCommunicationType && originalValue.IsValid)
                           isMismatch = vm.Telephone.Value != originalValue.Value.With(x => x.Telephone);
                       else if (isGSMCommunicationType)
                           isMismatch = true;

                       return isMismatch;
                   })
                   .ExceptWhen(() => vm.SelectedCommunicationType.Value == null);
        }

        public static void AddValidationForSACCommunicationEnabled(this ViewModelBase vm, IValueInfo<bool> sacCommunicationEnabled, Func<BLWorkOrder> getWorkOrder)
        {
            vm.AddValidationFor(() => sacCommunicationEnabled)
              .UseBrokenDescription(ResourcesHelper.UIMessage_WarningSACCommunicationDisabled)
              .WhenNot(() => sacCommunicationEnabled.Value)
              .UseAsWarning()
              .ExceptWhenNot(() => UIDeviceRules.IsEnableSACCommunicationSupported(getWorkOrder().Device.Model))
              .UseStyleForWarning();

            vm.AddValidationForMismatch(() => sacCommunicationEnabled)
              .When(() =>
              {
                  bool isMismatch = false;
                  if (getWorkOrder().Device.SACCommunicationEnabled.IsValid)
                      isMismatch = sacCommunicationEnabled.Value != getWorkOrder().Device.SACCommunicationEnabled.Value;

                  return isMismatch;
              })
              .ExceptWhenNot(() => UIDeviceRules.IsEnableSACCommunicationSupported(getWorkOrder().Device.Model));
        }

        public static void AddValidationForPM1RFMode(this ViewModelBase vm, IValueInfo<bool> pm1RFMode, Func<BLWorkOrder> getWorkOrder)
        {
            vm.AddValidationFor(() => pm1RFMode)
              .UseBrokenDescription(ResourcesHelper.UIMessage_WarningGatewayCommunicationDisabled)
              .WhenNot(() => pm1RFMode.Value)
              .UseAsWarning()
              .UseStyleForWarning()
              .ExceptWhenNot(() => UIDeviceRules.IsRadioModuleSupported(getWorkOrder().Device.Model));

            vm.AddValidationForMismatch(() => pm1RFMode)
              .When(() =>
              {
                  bool isMismatch = false;
                  if (getWorkOrder().Device.PM1NetworkStatus.IsValid)
                      isMismatch = pm1RFMode.Value != getWorkOrder().Device.PM1NetworkStatus.Value.With(x => x.GetFlag(DLMSPM1NetworkStatusMode.RFMode));
                  return isMismatch;
              })
              .ExceptWhenNot(() => UIDeviceRules.IsRadioModuleSupported(getWorkOrder().Device.Model));
        }

        public static void AddValidationForModemStatus(this ViewModelBase vm, IValueInfo<bool> status, Func<BLWorkOrder> getWorkOrder)
        {
            vm.AddValidationFor(() => status)
              .UseBrokenDescription(ResourcesHelper.UIMessage_WarningGatewayCommunicationDisabled)
              .WhenNot(() => status.Value)
              .UseAsWarning()
              .UseStyleForWarning()
              .ExceptWhenNot(() => UIDeviceRules.IsModemStatusSupported(getWorkOrder().Device.Model));

            vm.AddValidationForMismatch(() => status)
              .When(() =>
              {
                  bool isMismatch = false;
                  if (getWorkOrder().Device.ModemStatus.IsValid)
                      isMismatch = status.Value != (getWorkOrder().Device.ModemStatus.Value == ModemStatus.On ? true : false);
                  return isMismatch;
              })
              .ExceptWhenNot(() => UIDeviceRules.IsModemStatusSupported(getWorkOrder().Device.Model));
        }

        public static void AddValidationForWakeUps(this WakeUpsViewModel vmWakeUps, RETIAMMViewModelBase context, Func<BLWorkOrder> getWorkOrder)
        {
            vmWakeUps.AwakeningTimeChange.SetValidationContext(context);

            context.AddValidationForFatal(() => vmWakeUps.AwakeningTimeChange)
                    .When(() => UIDeviceRules.IsWakeUp1Supported(getWorkOrder().Device.Model) && vmWakeUps.AwakeningTime1.Value == null);

            context.AddValidationForMismatch(() => vmWakeUps.AwakeningTimeChange)
                   .When(() =>
                   {
                       BLWorkOrder workOrder = getWorkOrder();
                       bool atLeastOneDifferent = false;

                       if (UIDeviceRules.IsWakeUp1Supported(workOrder.Device.Model)
                           && workOrder.With(x => x.Device).With(x => x.AwakeningTime1).IsValid
                           && vmWakeUps.AwakeningTime1.Value != workOrder.With(x => x.Device).With(x => x.AwakeningTime1).With(x => x.Value))
                       {
                           atLeastOneDifferent = true;
                       }

                       if (UIDeviceRules.IsWakeUp2Supported(workOrder.Device.Model)
                           && workOrder.With(x => x.Device).With(x => x.AwakeningTime2).IsValid
                           && vmWakeUps.AwakeningTime2.Value != workOrder.With(x => x.Device).With(x => x.AwakeningTime2).With(x => x.Value))
                       {
                           atLeastOneDifferent = true;
                       }

                       if (UIDeviceRules.IsWakeUp3Supported(workOrder.Device.Model)
                           && workOrder.With(x => x.Device).With(x => x.AwakeningTime3).IsValid
                           && vmWakeUps.AwakeningTime3.Value != workOrder.With(x => x.Device).With(x => x.AwakeningTime3).With(x => x.Value))
                       {
                           atLeastOneDifferent = true;
                       }

                       if (UIDeviceRules.IsWakeUp4Supported(workOrder.Device.Model)
                           && workOrder.With(x => x.Device).With(x => x.AwakeningTime4).IsValid
                           && vmWakeUps.AwakeningTime4.Value != workOrder.With(x => x.Device).With(x => x.AwakeningTime4).With(x => x.Value))
                       {
                           atLeastOneDifferent = true;
                       }

                       return atLeastOneDifferent;
                   });
        }

        public static void AddValidationForSchedulePushSettings(this PushSchedulerExecutionTimeViewModel vmSchedulePushSettings, RETIAMMViewModelBase context, IDeviceValue<PushSchedulerExecutionTime> deviceValue, Func<bool> isSupported)
        {
            vmSchedulePushSettings.AwakeningTimeChange.SetValidationContext(context);

            context.AddValidationForFatal(() => vmSchedulePushSettings.AwakeningTimeChange)
                    .When(() =>
                    {
                        if (vmSchedulePushSettings.IsScheduleEnabled.Value)
                        {
                            //bool isInValid |= vmSchedulePushSettings.SelectedYear.Value.With(x => x.Key) == null;
                            //isInValid |= vmSchedulePushSettings.SelectedMonthName.Value.With(x => x.Key) == null;
                            bool isInValid = vmSchedulePushSettings.SelectedDayOfMonth.Value.With(x => x.Key) == null;
                            isInValid |= vmSchedulePushSettings.SelectedDayOfWeek.Value.With(x => x.Key) == null;
                            isInValid |= vmSchedulePushSettings.AwakeningTime1.Value == null;
                            return isInValid;
                        }
                        else
                            return false;
                    })
                   .ExceptWhenNot(isSupported);

            context.AddValidationForMismatch(() => vmSchedulePushSettings.AwakeningTimeChange)
                   .When(() =>
                   {
                       bool atLeastOneDifferent = false;
                       if (vmSchedulePushSettings.IsScheduleEnabled.Value)
                       {
                           //if (isSupported()
                           //    && deviceValue.SelectedYear.IsValid
                           //    && vmSchedulePushSettings.SelectedYear.Value.With(x => x.Key) != deviceValue.SelectedYear.Value)
                           //{
                           //    atLeastOneDifferent = true;
                           //}

                           //if (isSupported()
                           //    && deviceValue.SelectedMonthName.IsValid
                           //    && vmSchedulePushSettings.SelectedMonthName.Value.With(x => x.Key) != deviceValue.SelectedMonthName.Value)
                           //{
                           //    atLeastOneDifferent = true;
                           //}

                           if (isSupported()
                               && deviceValue.IsValid
                               && vmSchedulePushSettings.SelectedDayOfMonth.Value.With(x => x.Key) != deviceValue.Value.With(x => x.DayOfMonth))
                           {
                               atLeastOneDifferent = true;
                           }

                           if (isSupported()
                               && deviceValue.IsValid
                               && vmSchedulePushSettings.SelectedDayOfWeek.Value.With(x => x.Key) != deviceValue.Value.With(x => x.DayOfWeek))
                           {
                               atLeastOneDifferent = true;
                           }

                           if (isSupported()
                               && deviceValue.IsValid
                               && vmSchedulePushSettings.AwakeningTime1.Value != deviceValue.Value.With(x => x.AwakeningTime))
                           {
                               atLeastOneDifferent = true;
                           }
                       }

                       return atLeastOneDifferent;
                   });
        }

        public static void AddValidationForRandomisationStartIntervalUnitsPushScheduler(this UnitsPushSchedulerStrategiesViewModel vm, RETIAMMViewModelBase context, IValueInfo<TimeSpan?> randomisationStartInterval, IValueInfo<TimeSpan?> deviceValue, Func<bool> isSupported)
        {
            vm.RandomisationStartInterval.SetValidationContext(context);

            context.AddValidationForFatal(() => randomisationStartInterval)
              .When(() => randomisationStartInterval.Value == null)
              .ExceptWhenNot(isSupported);


            context.AddValidationForMismatch(() => randomisationStartInterval)
              .When(() =>
              {
                  bool isMismatch = false;
                  if (deviceValue.IsValid)
                      isMismatch = randomisationStartInterval.Value.With(x => x.Value) != deviceValue.Value;

                  return isMismatch;
              })
              .ExceptWhenNot(isSupported);
        }

        public static void AddValidationForWakeUpDurationMinutes(this ViewModelBase vm, IValueInfo<int?> wakeUpDurationMinutes, Func<BLWorkOrder> getWorkOrder, int minValue, int maxValue, RETIAMMValueInfo<bool> sacCommunicationEnabled)
        {
            Func<bool> exceptWhen = () => !UIDeviceRules.IsWakeUpDurationSupported(getWorkOrder().Device.Model);
            if (sacCommunicationEnabled != null)
            {
                exceptWhen = () => !UIDeviceRules.IsWakeUpDurationSupported(getWorkOrder().Device.Model) || !sacCommunicationEnabled.Value;
                sacCommunicationEnabled.ValueChanged += new EventHandler<EventArgs>((s, e) =>
                {
                    wakeUpDurationMinutes.ValidationContext.Validate(wakeUpDurationMinutes.PropertyName, wakeUpDurationMinutes);
                }).MakeWeak(eh => sacCommunicationEnabled.ValueChanged -= eh);
            }

            vm.AddValidationForFatal(() => wakeUpDurationMinutes)
              .UseBrokenDescription(ResourcesHelper.NotInRangeMessageMask(minValue, maxValue))
              .When(() => wakeUpDurationMinutes.Value == null)
              .ExceptWhen(exceptWhen);

            vm.AddValidationForMismatch(() => wakeUpDurationMinutes)
              .When(() => HasDeviceMismatch(getWorkOrder().Device.WakeUpDurationMinutes, () => wakeUpDurationMinutes.Value.With(x => x.Value)))
              .ExceptWhen(exceptWhen);
        }

        public static void AddValidationForRandomisationStartInterval(this ViewModelBase vm, IValueInfo<TimeSpan?> randomisationStartInterval, Func<BLWorkOrder> getWorkOrder)
        {
            vm.AddValidationForFatal(() => randomisationStartInterval)
              .When(() => randomisationStartInterval.Value == null)
              .ExceptWhenNot(() => UIDeviceRules.IsWakeUpRandomisationStartIntervalSupported(getWorkOrder().Device.Model));


            vm.AddValidationForMismatch(() => randomisationStartInterval)
              .When(() => HasDeviceMismatch(getWorkOrder().Device.PM1RandomAwakeningTime, () => randomisationStartInterval.Value.With(x => x.Value)))
              .ExceptWhenNot(() => UIDeviceRules.IsWakeUpRandomisationStartIntervalSupported(getWorkOrder().Device.Model));
        }

        public static void AddValidationForSimPin(this SimPinViewModel vmSimPin, RETIAMMViewModelBase context)
        {
            vmSimPin.SimPinValue.SetValidationContext(context);
            context.AddValidationForPin(() => vmSimPin.SimPinValue, () => vmSimPin.SimPinValue.Value, () => vmSimPin.WorkOrder.Device.SimPin.Value, vmSimPin.WorkOrder.Device.SimPin, vmSimPin.UseAsMandatory, () => !UIDeviceRules.IsPinSupported(vmSimPin.WorkOrder.Device.Model));
        }

        public static void AddValidationForPLMN(this ViewModelBase vm, RETIAMMValueInfo<string> plmn, Func<BLWorkOrder> getWorkOrder, bool addValidationForFatal)
        {
            OrganizerRows organizerRows = new OrganizerRows();
            plmn.MaxLength = organizerRows.GetMaxLength(x => x.PLMN);

            if (addValidationForFatal)
            {
                vm.AddValidationForFatal(() => plmn)
                  .When(() => plmn.Value.IsNullOrWhiteSpace())
                  .ExceptWhenNot(() => UIDeviceRules.IsPLMNSupported(getWorkOrder().Device.Model));
            }

            vm.AddValidationForMismatch(() => plmn)
              .When(() =>
              {
                  bool isMismatch = false;
                  if (getWorkOrder().Device.PLMN.IsValid)
                      isMismatch = plmn.Value != getWorkOrder().Device.PLMN.Value;

                  return isMismatch;
              })
              .ExceptWhenNot(() => UIDeviceRules.IsPLMNSupported(getWorkOrder().Device.Model));

        }

        public static void AddValidationForAPN(this ViewModelBase vm, RETIAMMValueInfo<string> apn, Func<BLWorkOrder> getWorkOrder, bool addValidationForFatal)
        {
            OrganizerRows organizerRows = new OrganizerRows();
            apn.MaxLength = organizerRows.GetMaxLength(x => x.Apn);

            if (addValidationForFatal)
            {
                vm.AddValidationForFatal(() => apn)
                  .When(() => apn.Value.IsNullOrWhiteSpace())
                  .ExceptWhenNot(() => UIDeviceRules.IsApnSupported(getWorkOrder().Device.Model));
            }

            vm.AddValidationForMismatch(() => apn)
              .When(() =>
              {
                  bool isMismatch = false;
                  if (getWorkOrder().Device.Apn.IsValid)
                      isMismatch = apn.Value != getWorkOrder().Device.Apn.Value;

                  return isMismatch;
              })
              .ExceptWhenNot(() => UIDeviceRules.IsApnSupported(getWorkOrder().Device.Model));
        }

        private static bool IsHostValid(string ipAddress, string port)
        {
            bool isValid;

            try
            {
                int portNumber = GetPortNumber(port);
                IPEndPoint endpoint = new IPEndPoint(System.Net.IPAddress.Parse(ipAddress), portNumber);
                isValid = true;
            }
            catch
            {
                isValid = Uri.CheckHostName(ipAddress) != UriHostNameType.Unknown;
            }

            return isValid;
        }

        private static int GetPortNumber(string port)
        {
            int portNumber = 0;
            if (!port.IsNullOrWhiteSpace())
            {
                int parsedPort;
                if (int.TryParse(port, out parsedPort))
                    portNumber = parsedPort;
            }

            return portNumber;
        }

        public static void AddValidationForHostAddress(this HostAddressViewModel vm, RETIAMMViewModelBase context)
        {
            OrganizerRows organizerRows = new OrganizerRows();

            bool isSupported = UIDeviceRules.IsHostAddressSupported(vm.WorkOrder.Device.Model);

            vm.IPAddress.SetValidationContext(context);
            vm.IPAddress.MaxLength = organizerRows.GetMaxLength(x => x.SacIp);

            context.AddValidationForFatal(() => vm.IPAddress)
                   .ExceptWhenNot(() => isSupported)
                   .WhenNot(() => IsHostValid(vm.IPAddress.Value, vm.Port.Value))
                   .UseBrokenDescription(() => ResourcesHelper.FindResourceString("IpAddressMandatory"));

            context.AddValidationForMismatch(() => vm.IPAddress)
                   .ExceptWhenNot(() => isSupported)
                   .When(() =>
                   {
                       bool isMismatch = false;
                       if (vm.WorkOrder.With(x => x.Device.IPAddress.IsValid))
                           isMismatch = vm.IPAddress.Value != vm.WorkOrder.With(x => x.Device.IPAddress.Value);

                       return isMismatch;
                   });

            vm.Port.SetValidationContext(context);
            vm.Port.MaxLength = organizerRows.GetMaxLength(x => x.SacPort);

            context.AddValidationForFatal(() => vm.Port)
                   .ExceptWhenNot(() => isSupported)
                   .When(() => vm.Port.Value.IsNullOrWhiteSpace());

            context.AddValidationForMismatch(() => vm.Port)
                   .ExceptWhenNot(() => isSupported)
                   .When(() =>
                   {
                       bool isMismatch = false;
                       if (vm.WorkOrder.With(x => x.Device.Port.IsValid))
                           isMismatch = vm.Port.Value != vm.WorkOrder.With(x => x.Device.Port.Value);

                       return isMismatch;
                   });
        }

        public static void AddValidationForJanzInternalIpPortReference(this JanzInternalIpPortReferenceViewModel vm, RETIAMMViewModelBase context)
        {
            OrganizerRows organizerRows = new OrganizerRows();

            bool isSupported = UIDeviceRules.IsJANZInternalIPPortSupported(vm.WorkOrder.Device.Model);

            vm.Port.SetValidationContext(context);
            vm.Port.MaxLength = organizerRows.GetMaxLength(x => x.SacPort);

            context.AddValidationForFatal(() => vm.Port)
                   .ExceptWhenNot(() => isSupported)
                   .When(() => vm.Port.Value.IsNullOrWhiteSpace());

            context.AddValidationForMismatch(() => vm.Port)
                   .ExceptWhenNot(() => isSupported)
                   .When(() =>
                   {
                       bool isMismatch = false;
                       if (vm.WorkOrder.With(x => x.Device.InternalPort.IsValid))
                           isMismatch = vm.Port.Value != vm.WorkOrder.With(x => x.Device.InternalPort.Value);

                       return isMismatch;
                   });
        }

        public static void AddValidationForPushFrequency1(this ViewModelBase vm, IValueInfo<TimeSpan?> pushFrequency, Func<BLWorkOrder> getWorkOrder)
        {
            vm.AddValidationForFatal(() => pushFrequency)
              .When(() => pushFrequency == null)
              .ExceptWhenNot(() => (UIDeviceRules.IsPushFrequency1Supported(getWorkOrder().Device.Model)));

            if (UIDeviceRules.IsPushFrequency1Supported(getWorkOrder().Device.Model))
            {
                TimeSpan minValue = new TimeSpan(0, 0, 0);
                TimeSpan maxValue = new TimeSpan(0, 0, 359999);

                vm.AddValidationForFatal(() => pushFrequency)
                  .WhenNot(() => pushFrequency.Value >= minValue && pushFrequency.Value <= maxValue)
                .UseBrokenDescription(() => ResourcesHelper.NotInRangeMessageMask((decimal)minValue.TotalSeconds, (decimal)maxValue.TotalSeconds));

                vm.AddValidationForMismatch(() => pushFrequency)
                  .When(() =>
                  {
                      bool isMismatched = false;
                      if (getWorkOrder().Device.PushFrequency1.IsValid)
                          isMismatched = pushFrequency.Value != null
                                            && pushFrequency.Value.Value.TotalSeconds != getWorkOrder().Device.PushFrequency1.Value;
                      return isMismatched;
                  });
            }
        }

        public static void AddValidationForPushFrequency2(this ViewModelBase vm, IValueInfo<TimeSpan?> pushFrequency, Func<BLWorkOrder> getWorkOrder)
        {
            vm.AddValidationForFatal(() => pushFrequency)
              .When(() => pushFrequency == null)
              .ExceptWhenNot(() => (UIDeviceRules.IsPushFrequency2Supported(getWorkOrder().Device.Model)));

            if (UIDeviceRules.IsPushFrequency2Supported(getWorkOrder().Device.Model))
            {
                TimeSpan minValue = new TimeSpan(0, 0, 0);
                TimeSpan maxValue = new TimeSpan(0, 0, 359999);

                vm.AddValidationForFatal(() => pushFrequency)
                  .WhenNot(() => pushFrequency.Value >= minValue && pushFrequency.Value <= maxValue)
                .UseBrokenDescription(() => ResourcesHelper.NotInRangeMessageMask((decimal)minValue.TotalSeconds, (decimal)maxValue.TotalSeconds));

                vm.AddValidationForMismatch(() => pushFrequency)
                  .When(() =>
                  {
                      bool isMismatched = false;
                      if (getWorkOrder().Device.PushFrequency2.IsValid)
                          isMismatched = pushFrequency.Value != null
                                            && pushFrequency.Value.Value.TotalSeconds != getWorkOrder().Device.PushFrequency2.Value;
                      return isMismatched;
                  });
            }
        }

        public static void AddValidationPhysicalChannelInformationPlanForChannel(this ViewModelBase vm, IValueInfo<KVChannelPair> channelValueInfo, PhysicalChannels channelType, IValueInfo<PhysicalChannelInformationPlan> devicePhysicalChannelInformationPlan, Func<bool> exceptWhen)
        {
            vm.AddValidationForMismatch(() => channelValueInfo)
              .When(() =>
              {
                  bool isMismatch = false;
                  if (devicePhysicalChannelInformationPlan.IsValid)
                  {
                      PhysicalChannelBaudRates baudRate = channelValueInfo.Value != null ? channelValueInfo.Value.Key : PhysicalChannelBaudRates.Disabled;
                      isMismatch = baudRate != devicePhysicalChannelInformationPlan.Value.With(x => x.GetChannelBaudRate(channelType));
                  }

                  return isMismatch;
              })
              .ExceptWhenNot(exceptWhen);
        }

        public static void AddValidationForSelectedOperation(this ViewModelBase vm, IValueInfo<KVStringPair> selectedOperation)
        {
            vm.AddValidationForFatal(() => selectedOperation)
             .When(() => selectedOperation.Value == null);
        }

        public static void AddValidationForSelectedOperation(this ViewModelBase vm, IValueInfo<KVStringPair> selectedOperation, KvpStringObservableCollection operations)
        {
            vm.AddValidationForFatal(() => selectedOperation)
              .When(() => selectedOperation.Value == null)
              .ExceptWhen(() => operations == null || operations.Count == 0);
        }

        public static void AddValidationForSelectedModality(this ViewModelBase vm, IValueInfo<KVStringPair> selectedModality)
        {
            AddValidationForSelectedModality(vm, selectedModality, () => false);
        }

        public static void AddValidationForSelectedModality(this ViewModelBase vm, IValueInfo<KVStringPair> selectedModality, Func<bool> exceptWhen)
        {
            vm.AddValidationForFatal(() => selectedModality)
              .When(() => selectedModality.Value == null)
              .ExceptWhen(exceptWhen);
        }

        public static void AddValidationForImageFileName(this ViewModelBase vm, IValueInfo<string> imageFileName)
        {
            vm.AddValidationForFatal(() => imageFileName)
              .When(() => imageFileName.Value.IsNullOrWhiteSpace());
        }

        public static void AddValidationForFirmwareVersion(this ViewModelBase vm, IValueInfo<string> firmwareVersion, Func<BLWorkOrder> getWorker)
        {
            vm.AddValidationForFatal(() => firmwareVersion)
              .When(() => firmwareVersion.Value.IsNullOrWhiteSpace())
              .ExceptWhen(() => !UIDeviceRules.IsFWUpdateVersionSupported(getWorker().Device.Model));
        }

        public static void AddValidationForKDL(this ViewModelBase vm, IValueInfo<string> kdl, int kdlMaxLength)
        {
            vm.AddValidationForFatal(() => kdl)
              .When(() => kdl.Value.IsNullOrWhiteSpace());

            vm.AddValidationForLengthConstraint(() => kdl, kdlMaxLength, false)
              .ExceptWhen(() => kdl.Value.IsNullOrWhiteSpace())
              .UseDelayedValidation(false);
        }

        public static void AddValidationForKDL(this ViewModelBase vm, IValueInfo<string> kdl, IValueInfo<bool> isManagementSelectedModality, int kdlMaxLength)
        {
            vm.AddValidationForFatal(() => kdl)
              .When(() => kdl.Value.IsNullOrWhiteSpace())
              .ExceptWhenNot(() => isManagementSelectedModality.Value);

            vm.AddValidationForLengthConstraint(() => kdl, kdlMaxLength, false)
              .ExceptWhen(() => !isManagementSelectedModality.Value || kdl.Value.IsNullOrWhiteSpace())
              .UseDelayedValidation(false);
        }

        public static void AddValidationForHashTag(this ViewModelBase vm, IValueInfo<string> hashTag, int hasTagMaxLength)
        {
            vm.AddValidationForFatal(() => hashTag)
              .When(() => hashTag.Value.IsNullOrWhiteSpace());

            vm.AddValidationForLengthConstraint(() => hashTag, hasTagMaxLength, false)
              .ExceptWhen(() => hashTag.Value.IsNullOrWhiteSpace())
              .UseDelayedValidation(false);
        }

        public static void AddValidationForHashTag(this ViewModelBase vm, IValueInfo<string> hashTag, IValueInfo<bool> isManagementSelectedModality, int hasTagMaxLength)
        {
            vm.AddValidationForFatal(() => hashTag)
              .When(() => hashTag.Value.IsNullOrWhiteSpace())
              .ExceptWhenNot(() => isManagementSelectedModality.Value);

            vm.AddValidationForLengthConstraint(() => hashTag, hasTagMaxLength, false)
              .ExceptWhen(() => !isManagementSelectedModality.Value || hashTag.Value.IsNullOrWhiteSpace())
              .UseDelayedValidation(false);
        }

        public static void AddValidationForKeyC(this ViewModelBase vm, IValueInfo<string> keyC, int keyCMaxLength)
        {
            vm.AddValidationForFatal(() => keyC)
              .When(() => keyC.Value.IsNullOrWhiteSpace());

            vm.AddValidationForLengthConstraint(() => keyC, keyCMaxLength, false)
              .ExceptWhen(() => keyC.Value.IsNullOrWhiteSpace())
              .UseDelayedValidation(false);
        }

        public static void AddValidationForKeyC(this ViewModelBase vm, IValueInfo<string> keyC, IValueInfo<bool> isManagementSelectedModality, int keyCMaxLength)
        {
            vm.AddValidationForFatal(() => keyC)
              .When(() => keyC.Value.IsNullOrWhiteSpace())
              .ExceptWhenNot(() => isManagementSelectedModality.Value);

            vm.AddValidationForLengthConstraint(() => keyC, keyCMaxLength, false)
              .ExceptWhen(() => !isManagementSelectedModality.Value || keyC.Value.IsNullOrWhiteSpace())
              .UseDelayedValidation(false);
        }

        public static void AddValidationForPreProtectedStatus(this ViewModelBase vm, IValueInfo<string> preProtectedStatus, IValueInfo<KVStringPair> selectedModality, IValueInfo<bool> isManagementSelectedModality, List<PreProtectedInfo> preProtectedMessages)
        {
            vm.AddValidationForFatal(() => preProtectedStatus)
              .When(() => preProtectedMessages.Count == 0)
              .ExceptWhen(() => selectedModality.Value == null || isManagementSelectedModality.Value);
        }

        public static void AddValidationForLeakageTestDuration(this ViewModelBase vm, IValueInfo<TimeSpan?> leakageTestDuration, Func<BLWorkOrder> getWorkOrder)
        {
            vm.AddValidationForFatal(() => leakageTestDuration)
              .When(() => leakageTestDuration == null)
              .ExceptWhenNot(() => (UIDeviceRules.IsLeakageTestDurationSupported(getWorkOrder().Device.Model)));


            if (UIDeviceRules.IsLeakageTestDurationSupported(getWorkOrder().Device.Model))
            {
                TimeSpan minValue = new TimeSpan(0, 0, 1);
                TimeSpan maxValue = new TimeSpan(0, 30, 0);

                vm.AddValidationForFatal(() => leakageTestDuration)
                  .WhenNot(() =>
                  {

                      if (getWorkOrder().Device.Model.LeakageTestMinDurationSec.HasValue && getWorkOrder().Device.Model.LeakageTestMaxDurationSec.HasValue)
                      {
                          minValue = new TimeSpan(0, 0, getWorkOrder().Device.Model.LeakageTestMinDurationSec.Value);
                          maxValue = new TimeSpan(0, 0, getWorkOrder().Device.Model.LeakageTestMaxDurationSec.Value);
                      }

                      return leakageTestDuration.Value >= minValue && leakageTestDuration.Value <= maxValue;
                  })
                .UseBrokenDescription(() => string.Format("{0} {1}", ResourcesHelper.NotInRangeMessageMask((decimal)minValue.TotalSeconds, (decimal)maxValue.TotalSeconds),
                                                                     ResourcesHelper.FindResourceString("TotalSecondsSuffix"))); ;

                vm.AddValidationForMismatch(() => leakageTestDuration)
                  .When(() =>
                  {
                      bool isMismatched = false;
                      if (getWorkOrder().Device.LeakageTestDuration.IsValid)
                          isMismatched = leakageTestDuration.Value != null && leakageTestDuration.Value.Value.TotalSeconds != getWorkOrder().Device.LeakageTestDuration.Value;
                      return isMismatched;
                  });
            }
        }

        public static void AddValidationForLeakageGasFlow(this ViewModelBase vm, IValueInfo<ushort?> leakageGasFlow, Func<BLWorkOrder> getWorkOrder)
        {
            BLWorkOrder workOrder = getWorkOrder();
            if (UIDeviceRules.IsLeakageTestFlowSupported(workOrder.Device.Model))
            {
                vm.AddValidationForFatal(() => leakageGasFlow)
                  .When(() => leakageGasFlow.Value == null);

                int minFlow = 1;
                int maxFlow = 30;

                if (workOrder.Device.Model.LeakageTestMinFlowLh.HasValue && workOrder.Device.Model.LeakageTestMaxFlowLh.HasValue)
                {
                    minFlow = workOrder.Device.Model.LeakageTestMinFlowLh.Value;
                    maxFlow = workOrder.Device.Model.LeakageTestMaxFlowLh.Value;
                }

                vm.AddValidationForFatal(() => leakageGasFlow)
                  .WhenNot(() =>
                  {
                      return leakageGasFlow.Value >= minFlow && leakageGasFlow.Value <= maxFlow;
                  })
                  .UseBrokenDescription(ResourcesHelper.NotInRangeMessageMask(minFlow, maxFlow));

                vm.AddValidationForMismatch(() => leakageGasFlow)
                  .When(() =>
                  {
                      bool isMismatched = false;
                      if (workOrder.Device.LeakageGasFlow.IsValid)
                      {
                          ushort? leakageGasFlowVal = leakageGasFlow.Value == null ? null : leakageGasFlow.Value;
                          isMismatched = leakageGasFlowVal != workOrder.Device.LeakageGasFlow.Value;
                      }

                      return isMismatched;
                  });
            }
        }

        public static void AddValidationForDisco(this ViewModelBase vm, IValueInfo<string> disco, Func<BLWorkOrder> getWorker)
        {
            vm.AddValidationForMismatch(() => disco)
              .When(() =>
              {
                  bool isMismatch = false;
                  if (getWorker().Device.Disco.IsValid)
                      isMismatch = disco.Value != getWorker().Device.Disco.Value;

                  return isMismatch;
              })
              .ExceptWhenNot(() => UIDeviceRules.IsDiscoDLMSSupported(getWorker().Device.Model)
                                  || UIDeviceRules.IsDiscoCTRSupported(getWorker().Device.Model));
        }

        public static void AddValidationForDiscoEnigma(this DiscoForDroneKompactViewModel vm, RETIAMMViewModelBase context)
        {
            Action<RETIAMMValueInfo<KVStringPair>> configureValidation = vi =>
            {
                vi.SetValidationContext(context);
                vi.InputType = IValueInfoInputType.NumericRange;
                vi.MinIntValue = 0;
                vi.MaxIntValue = 255;
            };

            configureValidation(vm.MeasurePointAttribute);
            configureValidation(vm.InternalShunt);
            configureValidation(vm.ExternalShunt);

            vm.DiscoValuesChange.SetValidationContext(context);

            context.AddValidationForFatal(() => vm.DiscoValuesChange)
            .When(() =>
            {
                Func<RETIAMMValueInfo<KVStringPair>, bool> checkforNumericRange = field =>
                {
                    if (field.Value != null)
                    {
                        if (field.Value.IsAdded
                            && !field.Value.Value.IsBetweenNumericRange(field.MinIntValue, field.MaxIntValue))
                        {
                            return false;
                        }
                    }
                    return true;
                };

                if (!checkforNumericRange(vm.MeasurePointAttribute))
                    return true;

                if (!checkforNumericRange(vm.InternalShunt))
                    return true;

                if (!checkforNumericRange(vm.ExternalShunt))
                    return true;

                return false;
            })
            .UseBrokenDescription(ClientResources.FindResourceString("DiscoEnigmaInvalidValue"))
            .ExceptWhenNot(() => UIDeviceRules.IsDiscoEnigmaSupported(vm.Parent.Device.Model));

            context.AddValidationForMismatch(() => vm.DiscoValuesChange)
            .When(() =>
            {
                bool isMismatch = false;
                if (vm.OriginalValue.With(x => x.IsValid))
                {
                    var currentValue = vm.GetValue();
                    isMismatch = currentValue != vm.OriginalValue.Value;
                }

                return isMismatch;
            })
            .ExceptWhenNot(() => UIDeviceRules.IsDiscoEnigmaSupported(vm.Parent.Device.Model));
        }

        public static void AddValidationForAssociatedMeterSerialNumber(this ViewModelBase vm, IValueInfo<string> associatedMeterSerialNumber, Func<BLWorkOrder> getWorker)
        {
            vm.AddValidationForMismatch(() => associatedMeterSerialNumber)
              .When(() =>
              {
                  bool isMismatch = false;
                  if (getWorker().Device.AssociatedMeterSerialNumber.IsValid)
                      isMismatch = associatedMeterSerialNumber.Value != getWorker().Device.AssociatedMeterSerialNumber.Value;

                  return isMismatch;
              })
              .ExceptWhenNot(() => (UIDeviceRules.IsAssociatedMeterSerialNumberSupported(getWorker().Device.Model)));
        }

        public static void AddValidationForTimezone(this ViewModelBase vm, IValueInfo<KVStringPair> timeZone, KvpStringObservableCollection timeZones, Func<BLWorkOrder> getWorkOrder)
        {
            vm.AddValidationForFatal(() => timeZone)
              .ExceptWhenNot(() => UIDeviceRules.IsAtLeastTimeZoneFeaturesSupported(getWorkOrder().Device.Model))
              .When(() => timeZone.Value == null);

            vm.AddValidationForMismatch(() => timeZone)
              .ExceptWhenNot(() => UIDeviceRules.IsAtLeastTimeZoneFeaturesSupported(getWorkOrder().Device.Model))
              .When(() =>
              {
                  bool isMismatch = false;
                  if (getWorkOrder().Device.TimeZone.IsValid)
                  {
                      KVStringPair deviceTimeZone = timeZones.FirstOrDefault(x => x.Key == DBEnum<KnownTimeZoneValues>.GetDBValue(getWorkOrder().Device.TimeZone.Value.Value));
                      isMismatch = timeZone.Value.With(x => x.Key) != deviceTimeZone.With(x => x.Key);
                  }

                  return isMismatch;
              })
              .ExceptWhen(() => getWorkOrder().Device.TimeZone.Value == null);
        }

        public static void AddValidationForDaylightSavingsEnabled(this ViewModelBase vm, IValueInfo<bool> daylightSavingsEnabled, Func<BLWorkOrder> getWorker)
        {
            vm.AddValidationForMismatch(() => daylightSavingsEnabled)
              .When(() =>
              {
                  bool isMismatch = false;
                  if (getWorker().Device.DaylightSavingsEnabled.IsValid)
                      isMismatch = daylightSavingsEnabled.Value != getWorker().Device.DaylightSavingsEnabled.Value;

                  return isMismatch;
              })
              .ExceptWhenNot(() => UIDeviceRules.IsDaylightSavingsEnabledReadSupported(getWorker().Device.Model));
        }

        public static void AddValidationForStartOfConventionalGasDay(this ViewModelBase vm, IValueInfo<KVPair<TimeSpan?, string>> startOfConventionalGasDay, Func<BLWorkOrder> getWorker)
        {
            vm.AddValidationForFatal(() => startOfConventionalGasDay)
              .When(() => startOfConventionalGasDay.Value.With(x => x.Key) == null)
              .ExceptWhenNot(() => UIDeviceRules.IsStartOfConventionalGasDaySupported(getWorker().Device.Model));

            vm.AddValidationForMismatch(() => startOfConventionalGasDay)
              .When(() =>
              {
                  bool isMismatch = false;
                  if (getWorker().Device.StartOfConventionalGasDay.IsValid)
                      isMismatch = startOfConventionalGasDay.Value.With(x => x.Key.PackTimeHHmm()) != getWorker().Device.StartOfConventionalGasDay.Value.PackTimeHHmm();

                  return isMismatch;
              })
              .ExceptWhenNot(() => UIDeviceRules.IsStartOfConventionalGasDaySupported(getWorker().Device.Model));
        }

        public static void AddValidationForMustBeClosedWhenCommAbsenceForAConfigurableTime(this ViewModelBase vm, IValueInfo<bool> mustBeClosedWhenCommAbsenceForAConfigurableTime, IValueInfo<string> numberOfDaysWithoutCommsThreshold, Func<BLWorkOrder> getWorker)
        {
            vm.AddValidationForMismatch(() => mustBeClosedWhenCommAbsenceForAConfigurableTime)
              .When(() =>
              {
                  bool isMismatch = false;
                  if (getWorker().Device.ValveMustBeClosedWhenCommAbsenceForAConfigurableTime.IsValid)
                      isMismatch = mustBeClosedWhenCommAbsenceForAConfigurableTime.Value != getWorker().Device.ValveMustBeClosedWhenCommAbsenceForAConfigurableTime.Value;

                  return isMismatch;
              })
              .ExceptWhen(() => !mustBeClosedWhenCommAbsenceForAConfigurableTime.Value || !UIDeviceRules.IsValveConfigurationPGVSupported(getWorker().Device.Model));

            vm.AddValidationForMismatch(() => mustBeClosedWhenCommAbsenceForAConfigurableTime)
              .When(() =>
              {
                  bool isMismatch = false;
                  if (getWorker().Device.ValveNumberOfDaysWithoutCommsThreshold.IsValid)
                      isMismatch = numberOfDaysWithoutCommsThreshold.Value != getWorker().Device.ValveNumberOfDaysWithoutCommsThreshold.Value.With(x => x.ToString());

                  return isMismatch;
              })
              .ExceptWhen(() => !mustBeClosedWhenCommAbsenceForAConfigurableTime.Value || !UIDeviceRules.IsValveConfigurationPGVSupported(getWorker().Device.Model));

            vm.AddValidationForFatal(() => mustBeClosedWhenCommAbsenceForAConfigurableTime)
              .When(() => numberOfDaysWithoutCommsThreshold.Value.IsNullOrWhiteSpace())
              .ExceptWhen(() => !mustBeClosedWhenCommAbsenceForAConfigurableTime.Value || !UIDeviceRules.IsValveConfigurationPGVSupported(getWorker().Device.Model) || !UIDeviceRules.IsValveNumberOfDaysWithoutCommsThresholdSupported(getWorker().Device.Model));
        }

        public static void AddValidationForMustBeClosedWhenTamperingAttemptsAboveThreshold(this ViewModelBase vm, IValueInfo<bool> mustBeClosedWhenTamperingAttemptsAboveThreshold, Func<BLWorkOrder> getWorker)
        {
            vm.AddValidationForMismatch(() => mustBeClosedWhenTamperingAttemptsAboveThreshold)
              .When(() =>
              {
                  bool isMismatch = false;
                  if (getWorker().Device.ValveMustBeClosedWhenTamperingAttemptsAboveThreshold.IsValid)
                      isMismatch = mustBeClosedWhenTamperingAttemptsAboveThreshold.Value != getWorker().Device.ValveMustBeClosedWhenTamperingAttemptsAboveThreshold.Value;

                  return isMismatch;
              })
              .ExceptWhenNot(() => UIDeviceRules.IsValveConfigurationPGVSupported(getWorker().Device.Model));
        }

        public static void AddValidationForTamperingAttemptsThreshold(this ViewModelBase vm, IValueInfo<uint?> tamperingAttemptsThreshold, Func<BLWorkOrder> getWorker)
        {
            vm.AddValidationForMismatch(() => tamperingAttemptsThreshold)
              .When(() =>
              {
                  bool isMismatch = false;
                  if (getWorker().Device.ValveTamperingAttemptsThreshold.IsValid)
                      isMismatch = tamperingAttemptsThreshold.Value != getWorker().Device.ValveTamperingAttemptsThreshold.Value;

                  return isMismatch;
              })
              .ExceptWhenNot(() => UIDeviceRules.IsValveConfigurationPGVSupported(getWorker().Device.Model));
        }

        public static void AddValidationForMustBeClosedWhenCriticalBatteryLevel(this ViewModelBase vm, IValueInfo<bool> mustBeClosedWhenCriticalBatteryLevel, Func<BLWorkOrder> getWorker)
        {
            vm.AddValidationForMismatch(() => mustBeClosedWhenCriticalBatteryLevel)
              .When(() =>
              {
                  bool isMismatch = false;
                  if (getWorker().Device.ValveMustBeClosedWhenCriticalBatteryLevel.IsValid)
                      isMismatch = mustBeClosedWhenCriticalBatteryLevel.Value != getWorker().Device.ValveMustBeClosedWhenCriticalBatteryLevel.Value;

                  return isMismatch;
              })
              .ExceptWhenNot(() => UIDeviceRules.IsValveConfigurationPGVSupported(getWorker().Device.Model));
        }

        public static void AddValidationForMustBeClosedWhenUnauthorizedBatteryChange(this ViewModelBase vm, IValueInfo<bool> mustBeClosedWhenUnauthorizedBatteryChange, Func<BLWorkOrder> getWorker)
        {
            vm.AddValidationForMismatch(() => mustBeClosedWhenUnauthorizedBatteryChange)
              .When(() =>
              {
                  bool isMismatch = false;
                  if (getWorker().Device.ValveMustBeClosedWhenUnauthorizedBatteryChange.IsValid)
                      isMismatch = mustBeClosedWhenUnauthorizedBatteryChange.Value != getWorker().Device.ValveMustBeClosedWhenUnauthorizedBatteryChange.Value;

                  return isMismatch;
              })
              .ExceptWhenNot(() => UIDeviceRules.IsValveConfigurationPGVSupported(getWorker().Device.Model));
        }

        public static void AddValidationForMustBeClosedWhenTooLongBatteryChange(this ViewModelBase vm, IValueInfo<bool> mstBeClosedWhenTooLongBatteryChange, Func<BLWorkOrder> getWorker)
        {
            vm.AddValidationForMismatch(() => mstBeClosedWhenTooLongBatteryChange)
              .When(() =>
              {
                  bool isMismatch = false;
                  if (getWorker().Device.ValveMustBeClosedWhenTooLongBatteryChange.IsValid)
                      isMismatch = mstBeClosedWhenTooLongBatteryChange.Value != getWorker().Device.ValveMustBeClosedWhenTooLongBatteryChange.Value;

                  return isMismatch;
              })
              .ExceptWhenNot(() => UIDeviceRules.IsValveConfigurationPGVSupported(getWorker().Device.Model));
        }

        public static void AddValidationForMustBeClosedWhenMeasuringSystemFault(this ViewModelBase vm, IValueInfo<bool> mustBeClosedWhenMeasuringSystemFault, Func<BLWorkOrder> getWorker)
        {
            vm.AddValidationForMismatch(() => mustBeClosedWhenMeasuringSystemFault)
              .When(() =>
              {
                  bool isMismatch = false;
                  if (getWorker().Device.ValveMustBeClosedWhenMeasuringSystemFault.IsValid)
                      isMismatch = mustBeClosedWhenMeasuringSystemFault.Value != getWorker().Device.ValveMustBeClosedWhenMeasuringSystemFault.Value;

                  return isMismatch;
              })
              .ExceptWhenNot(() => UIDeviceRules.IsValveConfigurationPGVSupported(getWorker().Device.Model));
        }

        public static void AddValidationForCannotBeClosedOnSpecialDays(this ViewModelBase vm, IValueInfo<bool> cannotBeClosedOnSpecialDays, Func<BLWorkOrder> getWorker)
        {
            vm.AddValidationForMismatch(() => cannotBeClosedOnSpecialDays)
              .When(() =>
              {
                  bool isMismatch = false;
                  if (getWorker().Device.ValveCannotBeClosedOnSpecialDays.IsValid)
                      isMismatch = cannotBeClosedOnSpecialDays.Value != getWorker().Device.ValveCannotBeClosedOnSpecialDays.Value;

                  return isMismatch;
              })
              .ExceptWhenNot(() => UIDeviceRules.IsValveConfigurationPGVSupported(getWorker().Device.Model));
        }

        public static void AddValidationForValveEnablePin(this ViewModelBase vm, IValueInfo<string> valveEnablePin, IValueInfo<bool> pinNeededForOpening, Func<BLWorkOrder> getWorker)
        {
            vm.AddValidationForPin(() => valveEnablePin, () => valveEnablePin.Value, () => getWorker().Device.ValveEnablePin.Value.FormatAsUINotNullablePin(), getWorker().Device.ValveEnablePin, true, () => !pinNeededForOpening.Value);

            vm.AddValidationForMismatch(() => valveEnablePin)
              .When(() =>
              {
                  bool isMismatch = false;
                  if (getWorker().Device.ValvePINNeededForOpening.IsValid)
                      isMismatch = pinNeededForOpening.Value != getWorker().Device.ValvePINNeededForOpening.Value;

                  return isMismatch;
              })
              .ExceptWhenNot(() => UIDeviceRules.IsValveConfigurationPGVSupported(getWorker().Device.Model));
        }

        public static void AddValidationForMandatoryTestOnLossInOpening(this ViewModelBase vm, IValueInfo<bool> mandatoryTestOnLossInOpening, Func<BLWorkOrder> getWorker)
        {
            vm.AddValidationForMismatch(() => mandatoryTestOnLossInOpening)
              .When(() =>
              {
                  bool isMismatch = false;
                  if (getWorker().Device.ValveMandatoryTestOnLossInOpening.IsValid)
                      isMismatch = mandatoryTestOnLossInOpening.Value != getWorker().Device.ValveMandatoryTestOnLossInOpening.Value;

                  return isMismatch;
              })
              .ExceptWhenNot(() => UIDeviceRules.IsValveConfigurationPGVSupported(getWorker().Device.Model));
        }


        public static void AddValidationForMustBeClosedWhenTamperingEventg(this ViewModelBase vm, IValueInfo<bool> mustBeClosedWhenTamperingEvent, Func<BLWorkOrder> getWorker)
        {
            vm.AddValidationForMismatch(() => mustBeClosedWhenTamperingEvent)
              .When(() =>
              {
                  bool isMismatch = false;
                  if (getWorker().Device.ValveMustBeClosedWhenTamperingEvent.IsValid)
                      isMismatch = mustBeClosedWhenTamperingEvent.Value != getWorker().Device.ValveMustBeClosedWhenTamperingEvent.Value;

                  return isMismatch;
              })
              .ExceptWhenNot(() => UIDeviceRules.IsItronValveConfigurationAdditionalSettingsSupported(getWorker().Device.Model));
        }


        public static void AddValidationForMustBeClosedWhenOverflowEvent(this ViewModelBase vm, IValueInfo<bool> mustBeClosedWhenOverflowEvent, Func<BLWorkOrder> getWorker)
        {
            vm.AddValidationForMismatch(() => mustBeClosedWhenOverflowEvent)
              .When(() =>
              {
                  bool isMismatch = false;
                  if (getWorker().Device.ValveMustBeClosedWhenOverflowEvent.IsValid)
                      isMismatch = mustBeClosedWhenOverflowEvent.Value != getWorker().Device.ValveMustBeClosedWhenOverflowEvent.Value;

                  return isMismatch;
              })
              .ExceptWhenNot(() => UIDeviceRules.IsItronValveConfigurationAdditionalSettingsSupported(getWorker().Device.Model));
        }

        public static void AddValidationForMustBeClosedWhenBackflowEvent(this ViewModelBase vm, IValueInfo<bool> mustBeClosedWhenBackflowEvent, Func<BLWorkOrder> getWorker)
        {
            vm.AddValidationForMismatch(() => mustBeClosedWhenBackflowEvent)
              .When(() =>
              {
                  bool isMismatch = false;
                  if (getWorker().Device.ValveMustBeClosedWhenBackflowEvent.IsValid)
                      isMismatch = mustBeClosedWhenBackflowEvent.Value != getWorker().Device.ValveMustBeClosedWhenBackflowEvent.Value;

                  return isMismatch;
              })
              .ExceptWhenNot(() => UIDeviceRules.IsItronValveConfigurationAdditionalSettingsSupported(getWorker().Device.Model));
        }

        public static void AddValidationForMustBeClosedWhenBatteryLowEvent(this ViewModelBase vm, IValueInfo<bool> mustBeClosedWhenBatteryLowEvent, Func<BLWorkOrder> getWorker)
        {
            vm.AddValidationForMismatch(() => mustBeClosedWhenBatteryLowEvent)
              .When(() =>
              {
                  bool isMismatch = false;
                  if (getWorker().Device.ValveMustBeClosedWhenBatteryLowEvent.IsValid)
                      isMismatch = mustBeClosedWhenBatteryLowEvent.Value != getWorker().Device.ValveMustBeClosedWhenBatteryLowEvent.Value;

                  return isMismatch;
              })
              .ExceptWhenNot(() => UIDeviceRules.IsItronValveConfigurationAdditionalSettingsSupported(getWorker().Device.Model));
        }

        public static void AddValidationForSelectedPostCardReasonValue(this ViewModelBase vm,
           IValueInfo<KVPair<EnigmaPostCardReasonValues, string>> selectedPostCardReasonValue,
           Func<BLWorkOrder> getWorker)
        {
            vm.AddValidationForFatal(() => selectedPostCardReasonValue)
              .When(() => selectedPostCardReasonValue.Value == null)
              .ExceptWhenNot(() => UIDeviceRules.IsDroneKompactSupported(getWorker().Device.Model));

            vm.AddValidationForMismatch(() => selectedPostCardReasonValue)
                .When(() =>
                {
                    bool isMismatch = false;
                    if (getWorker().Device.Enigma.PostCardReasonValue.IsValid)
                        isMismatch = selectedPostCardReasonValue.Value.With(x => x.Key) != getWorker().Device.Enigma.PostCardReasonValue.Value;

                    return isMismatch;
                })
                .ExceptWhenNot(() => UIDeviceRules.IsDroneKompactSupported(getWorker().Device.Model));
        }

        public static void AddValidationForVM(this ViewModelBase viewModel, IValueInfo<int?> vm, Func<BLWorkOrder> getWorkOrder)
        {
            viewModel.AddValidationForFatal(() => vm)
                     .When(() => vm.Value == null);

            viewModel.AddValidationForMismatch(() => vm)
                     .When(() =>
                     {
                         bool isMismatch = false;
                         if (getWorkOrder().Device.VM.IsValid)
                             isMismatch = vm.Value != getWorkOrder().Device.VM.Value;
                         return isMismatch;
                     });
        }

        public static void AddValidationForSelectedPowerSupplyModeValue(this ViewModelBase vm, IValueInfo<KVPair<EnigmaPowerSupplyModeValues, string>> selectedPowerSupplyModeValue,
            Func<BLWorkOrder> getWorkOrder)
        {
            vm.AddValidationForFatal(() => selectedPowerSupplyModeValue)
              .When(() => selectedPowerSupplyModeValue.Value == null)
              .ExceptWhenNot(() => UIDeviceRules.IsDroneKompactSupported(getWorkOrder().Device.Model));

            vm.AddValidationForMismatch(() => selectedPowerSupplyModeValue)
              .When(() =>
              {
                  bool isMismatch = false;
                  if (getWorkOrder().Device.Enigma.PowerSupplyModeValue.IsValid)
                      isMismatch = selectedPowerSupplyModeValue.Value.With(x => x.Key) != getWorkOrder().Device.Enigma.PowerSupplyModeValue.Value;

                  return isMismatch;
              })
              .ExceptWhenNot(() => UIDeviceRules.IsDroneKompactSupported(getWorkOrder().Device.Model));
        }

        public static void AddValidationForPrimaryDataClientNumber(this ViewModelBase vm, IValueInfo<string> primaryDataClientNumber, Func<BLWorkOrder> getWorkOrder)
        {
            vm.AddValidationForMismatch(() => primaryDataClientNumber)
              .When(() =>
              {
                  bool isMismatch = false;
                  if (getWorkOrder().Device.Enigma.PrimaryDataClientNumber.IsValid)
                      isMismatch = primaryDataClientNumber.Value != getWorkOrder().Device.Enigma.PrimaryDataClientNumber.Value;

                  return isMismatch;
              })
              .ExceptWhenNot(() => UIDeviceRules.IsNextOrDroneKompactSupported(getWorkOrder().Device.Model));
        }

        public static void AddValidationForSMSMainClientNumber(this ViewModelBase vm, IValueInfo<string> smsMainClientNumber, Func<BLWorkOrder> getWorkOrder)
        {
            vm.AddValidationForMismatch(() => smsMainClientNumber)
              .When(() =>
              {
                  bool isMismatch = false;
                  if (getWorkOrder().Device.Enigma.SMSMainClientNumber.IsValid)
                      isMismatch = smsMainClientNumber.Value != getWorkOrder().Device.Enigma.SMSMainClientNumber.Value;

                  return isMismatch;
              })
              .ExceptWhenNot(() => UIDeviceRules.IsNextOrDroneKompactSupported(getWorkOrder().Device.Model));
        }

        public static void AddValidationForSMSAlarmsClientNumber(this ViewModelBase vm, IValueInfo<string> smsAlarmsClientNumber, Func<BLWorkOrder> getWorkOrder)
        {
            vm.AddValidationForMismatch(() => smsAlarmsClientNumber)
              .When(() =>
              {
                  bool isMismatch = false;
                  if (getWorkOrder().Device.Enigma.SMSAlarmsClientNumber.IsValid)
                      isMismatch = smsAlarmsClientNumber.Value != getWorkOrder().Device.Enigma.SMSAlarmsClientNumber.Value;

                  return isMismatch;
              })
              .ExceptWhenNot(() => UIDeviceRules.IsNextOrDroneKompactSupported(getWorkOrder().Device.Model));
        }

        public static void AddValidationForSMSPostcardsClientNumber(this ViewModelBase vm, IValueInfo<string> smsPostcardsClientNumber, Func<BLWorkOrder> getWorkOrder)
        {
            vm.AddValidationForMismatch(() => smsPostcardsClientNumber)
              .When(() =>
              {
                  bool isMismatch = false;
                  if (getWorkOrder().Device.Enigma.SMSPostcardsClientNumber.IsValid)
                      isMismatch = smsPostcardsClientNumber.Value != getWorkOrder().Device.Enigma.SMSPostcardsClientNumber.Value;

                  return isMismatch;
              })
             .ExceptWhenNot(() => UIDeviceRules.IsNextOrDroneKompactSupported(getWorkOrder().Device.Model));
        }

        public static void AddValidationForDataLoggerSimTelephoneNumber(this ViewModelBase vm, IValueInfo<string> simTelephonenumber, Func<BLWorkOrder> getWorkOrder)
        {
            vm.AddValidationForMismatch(() => simTelephonenumber)
              .When(() =>
              {
                  bool isMismatch = false;
                  if (getWorkOrder().Device.SimTelephoneNumber.IsValid)
                      isMismatch = simTelephonenumber.Value != getWorkOrder().Device.SimTelephoneNumber.Value;

                  return isMismatch;
              });
        }

        public static void AddValidationForDroneSimTelephoneNumber(this ViewModelBase vm, IValueInfo<string> simTelephonenumber, Func<BLWorkOrder> getWorkOrder)
        {
            vm.AddValidationForMismatch(() => simTelephonenumber)
              .When(() =>
              {
                  bool isMismatch = false;
                  if (getWorkOrder().Device.SimTelephoneNumber.IsValid)
                      isMismatch = simTelephonenumber.Value != getWorkOrder().Device.SimTelephoneNumber.Value;

                  return isMismatch;
              })
              .ExceptWhenNot(() => UIDeviceRules.IsDroneKompactSupported(getWorkOrder().Device.Model));
        }

        public static void AddValidationForSimTelephoneNumber(this ViewModelBase vm, IValueInfo<string> simTelephonenumber, Func<BLWorkOrder> getWorkOrder)
        {
            vm.AddValidationForMismatch(() => simTelephonenumber)
              .When(() =>
              {
                  bool isMismatch = false;
                  if (getWorkOrder().Device.SimTelephoneNumber.IsValid)
                      isMismatch = simTelephonenumber.Value != getWorkOrder().Device.SimTelephoneNumber.Value;

                  return isMismatch;
              })
              .ExceptWhenNot(() => UIDeviceRules.IsSimTelephoneSupported(getWorkOrder().Device.Model));
        }

        public static void AddValidationForSelectedNetworkCouplingStrategy(this ViewModelBase vm, IValueInfo<KVPair<EnigmaNetworkCouplingStrategy, string>> selectedNetworkCouplingStrategy, Func<BLWorkOrder> getWorkOrder)
        {
            vm.AddValidationForFatal(() => selectedNetworkCouplingStrategy)
               .When(() => selectedNetworkCouplingStrategy.Value == null)
               .ExceptWhenNot(() => UIDeviceRules.IsNextOrDroneKompactSupported(getWorkOrder().Device.Model));

            vm.AddValidationForMismatch(() => selectedNetworkCouplingStrategy)
                .When(() =>
                {
                    bool isMismatch = false;
                    if (getWorkOrder().Device.Enigma.GSMNetworkCouplingStrategy.IsValid)
                        isMismatch = selectedNetworkCouplingStrategy.Value.With(x => x.Key) != getWorkOrder().Device.Enigma.GSMNetworkCouplingStrategy.Value;

                    return isMismatch;
                })
                .ExceptWhenNot(() => UIDeviceRules.IsNextOrDroneKompactSupported(getWorkOrder().Device.Model));
        }

        public static void AddValidationForTelephoneOperatorRoamingCode(this ViewModelBase vm, IValueInfo<string> telephoneOperatorRoamingCode, Func<BLWorkOrder> getWorkOrder)
        {
            vm.AddValidationForFatal(() => telephoneOperatorRoamingCode)
              .When(() => telephoneOperatorRoamingCode.Value == null)
              .ExceptWhenNot(() => UIDeviceRules.IsNextOrDroneKompactSupported(getWorkOrder().Device.Model));

            vm.AddValidationForMismatch(() => telephoneOperatorRoamingCode)
              .When(() =>
              {
                  bool isMismatch = false;
                  if (getWorkOrder().Device.Enigma.TelephoneOperatorsRoamingCodes.IsValid)
                      isMismatch = telephoneOperatorRoamingCode.Value != getWorkOrder().Device.Enigma.TelephoneOperatorsRoamingCodes.Value;

                  return isMismatch;
              })
              .ExceptWhenNot(() => UIDeviceRules.IsNextOrDroneKompactSupported(getWorkOrder().Device.Model));
        }

        public static void AddValidationForSelectedDeviceWorkingModeValue(this ViewModelBase vm, IValueInfo<KVPair<EnigmaDeviceWorkingModeValues, string>> selectedDeviceWorkingModeValue, Func<BLWorkOrder> getWorkOrder)
        {
            vm.AddValidationForFatal(() => selectedDeviceWorkingModeValue)
             .When(() => selectedDeviceWorkingModeValue.Value == null)
             .ExceptWhenNot(() => UIDeviceRules.IsDroneKompactSupported(getWorkOrder().Device.Model));

            vm.AddValidationForMismatch(() => selectedDeviceWorkingModeValue)
              .When(() =>
              {
                  bool isMismatch = false;
                  if (getWorkOrder().Device.Enigma.DeviceWorkingModeValue.IsValid)
                      isMismatch = selectedDeviceWorkingModeValue.Value.With(x => x.Key) != getWorkOrder().Device.Enigma.DeviceWorkingModeValue.Value;

                  return isMismatch;
              })
              .ExceptWhenNot(() => UIDeviceRules.IsDroneKompactSupported(getWorkOrder().Device.Model));
        }

        public static void AddValidationForSimICCID(this ViewModelBase vm, IValueInfo<string> simICCID, Func<BLWorkOrder> getWorkOrder, bool IsMandatory)
        {
            if (IsMandatory)
            {
                OrganizerRows organizerRows = new OrganizerRows();
                simICCID.MaxLength = organizerRows.GetMaxLength(x => x.Iccid);

                vm.AddValidationForFatal(() => simICCID)
              .When(() => simICCID.Value.IsNullOrWhiteSpace())
              .ExceptWhenNot(() => UIDeviceRules.IsSimICCIDSupported(getWorkOrder().Device.Model));
            }


            vm.AddValidationForMismatch(() => simICCID)
              .When(() =>
              {
                  bool isMismatch = false;
                  if (getWorkOrder().Device.ICCID.IsValid)
                      isMismatch = simICCID.Value != getWorkOrder().Device.ICCID.Value;

                  return isMismatch;
              })
             .ExceptWhenNot(() => UIDeviceRules.IsSimICCIDSupported(getWorkOrder().Device.Model));
        }

        public static void AddValidationForIsSimOnChip(this ViewModelBase vm, IValueInfo<bool> IsSimOnChip, Func<BLWorkOrder> getWorkOrder)
        {
            vm.AddValidationForMismatch(() => IsSimOnChip)
              .When(() =>
              {
                  bool isMismatch = false;
                  if (getWorkOrder().Device.IsSimOnChip.IsValid)
                      isMismatch = IsSimOnChip.Value != getWorkOrder().Device.IsSimOnChip.Value;

                  return isMismatch;
              })
             .ExceptWhenNot(() => UIDeviceRules.IsSimOnChipSupported(getWorkOrder().Device.Model));
        }

        public static void AddValidationForUsername(this ViewModelBase vm, IValueInfo<string> username, Func<BLWorkOrder> getWorkOrder)
        {
            OrganizerRows organizerRows = new OrganizerRows();
            username.MaxLength = organizerRows.GetMaxLength(x => x.ApnUsn);

            vm.AddValidationForMismatch(() => username)
              .When(() =>
              {
                  bool isMismatch = false;
                  if (getWorkOrder().Device.Username.IsValid)
                      isMismatch = username.Value != getWorkOrder().Device.Username.Value;

                  return isMismatch;
              });
        }

        public static void AddValidationForPassword(this ViewModelBase vm, IValueInfo<string> password, Func<BLWorkOrder> getWorkOrder)
        {
            OrganizerRows organizerRows = new OrganizerRows();
            password.MaxLength = organizerRows.GetMaxLength(x => x.ApnPwd);

            vm.AddValidationForMismatch(() => password)
              .When(() =>
              {
                  bool isMismatch = false;
                  if (getWorkOrder().Device.Password.IsValid)
                      isMismatch = password.Value != getWorkOrder().Device.Password.Value;

                  return isMismatch;
              });
        }

        public static void AddValidationForPlantCode(this ViewModelBase vm, IValueInfo<string> plantCode, Func<BLWorkOrder> getWorkOrder)
        {
            vm.AddValidationForMismatch(() => plantCode)
              .When(() =>
              {
                  bool isMismatch = false;
                  if (getWorkOrder().Device.MiniDL.PlantCode.IsValid)
                      isMismatch = plantCode.Value.NullIfEmpty() != getWorkOrder().Device.MiniDL.PlantCode.Value.ToStringNullIfZero();

                  return isMismatch;
              });
        }

        public static void AddValidationForSelectedRetryStrategy(this ViewModelBase vm, IValueInfo<KVStringPair> SelectedRetryStrategy, Func<BLWorkOrder> getWorkOrder)
        {
            vm.AddValidationForFatal(() => SelectedRetryStrategy)
              .When(() => SelectedRetryStrategy.Value == null);

            vm.AddValidationForMismatch(() => SelectedRetryStrategy)
              .When(() =>
              {
                  bool isMismatch = false;
                  if (getWorkOrder().Device.MiniDL.RetryStrategy.IsValid)
                      isMismatch = (SelectedRetryStrategy.Value == null ? (ushort)0 : Convert.ToUInt16(SelectedRetryStrategy.Value.Key)) != getWorkOrder().Device.MiniDL.RetryStrategy.Value;

                  return isMismatch;
              });
        }

        public static void AddValidationForMiniDLAddressesSettingSelectedAddressType(this ViewModelBase vm,
            RETIAMMViewModelBase context,
            IValueInfo<KVPair<MiniDLAddressTypes, string>> selectedAddressType,
            Func<MiniDLAddressTypes> getOriginalDeviceAddressType)
        {
            OrganizerRows organizerRows = new OrganizerRows();

            selectedAddressType.SetValidationContext(context);

            context.AddValidationForFatal(() => selectedAddressType)
                   .When(() => selectedAddressType.Value == null);

            context.AddValidationForMismatch(() => selectedAddressType)
                   .When(() => selectedAddressType.Value.With(x => x.Key) != getOriginalDeviceAddressType());
        }

        private static bool IsAddressValid(bool IsAddressPortVisible, string address, string port)
        {
            bool isValid = true;

            if (IsAddressPortVisible)
            {
                if (!address.IsNullOrWhiteSpace())
                {
                    isValid = IsHostValid(address, port);
                }
                else
                {
                    isValid = false;
                }
            }

            return isValid;
        }

        public static void AddValidationForMiniDLAddressesSettingAddress(this ViewModelBase vm, RETIAMMViewModelBase context,
            IValueInfo<string> address,
            IValueInfo<string> port,
            Func<bool> isAddressVisible,
            Func<string> getOriginalDeviceAddress)
        {
            address.SetValidationContext(context);

            context.AddValidationForFatal(() => address)
                   .WhenNot(() => IsAddressValid(isAddressVisible(), address.Value, port.Value))
                   .When(() => isAddressVisible() && address.Value.IsNullOrWhiteSpace());

            context.AddValidationForMismatch(() => address)
                   .When(() => (isAddressVisible()) && (address.Value != getOriginalDeviceAddress()));
        }

        public static void AddValidationForMiniDLAddressesSettingPort(this ViewModelBase vm, RETIAMMViewModelBase context,
           IValueInfo<string> port,
           Func<bool> isPortVisibile,
           Func<string> getOriginalDevicePort)
        {
            OrganizerRows organizerRows = new OrganizerRows();

            port.MaxLength = organizerRows.GetMaxLength(x => x.SacPort);

            port.SetValidationContext(context);

            context.AddValidationForFatal(() => port)
                   .When(() => isPortVisibile() && port.Value.IsNullOrWhiteSpace());

            context.AddValidationForMismatch(() => port)
                   .When(() => (isPortVisibile()) && (port.Value != getOriginalDevicePort()));
        }

        public static void AddValidationForPeriodicStrategyDelayBetweenCallsMinutes(this ViewModelBase vm, IValueInfo<ushort?> periodicStrategyDelayBetweenCallsMinutes, Func<BLWorkOrder> getWorkOrder)
        {
            vm.AddValidationForMismatch(() => periodicStrategyDelayBetweenCallsMinutes)
              .When(() =>
              {
                  bool isMismatch = false;
                  if (getWorkOrder().Device.MiniDL.PeriodicStrategyDelayBetweenCallsMinutes.IsValid)
                      isMismatch = periodicStrategyDelayBetweenCallsMinutes.Value != getWorkOrder().Device.MiniDL.PeriodicStrategyDelayBetweenCallsMinutes.Value;

                  return isMismatch;
              });

            vm.AddValidationForFatal(() => periodicStrategyDelayBetweenCallsMinutes)
              .When(() => !periodicStrategyDelayBetweenCallsMinutes.Value.HasValue);
        }

        public static void AddValidationForPeriodicStrategyDelayBetweenCallRetriesSeconds(this ViewModelBase vm, IValueInfo<ushort?> periodicStrategyDelayBetweenCallRetriesSeconds, Func<BLWorkOrder> getWorkOrder)
        {
            vm.AddValidationForMismatch(() => periodicStrategyDelayBetweenCallRetriesSeconds)
              .When(() =>
              {
                  bool isMismatch = false;
                  if (getWorkOrder().Device.MiniDL.PeriodicStrategyDelayBetweenCallRetriesSeconds.IsValid)
                      isMismatch = periodicStrategyDelayBetweenCallRetriesSeconds.Value != getWorkOrder().Device.MiniDL.PeriodicStrategyDelayBetweenCallRetriesSeconds.Value;

                  return isMismatch;
              });

            vm.AddValidationForFatal(() => periodicStrategyDelayBetweenCallRetriesSeconds)
              .When(() => !periodicStrategyDelayBetweenCallRetriesSeconds.Value.HasValue);
        }

        public static void AddValidationForPeriodicStrategyNumberOfCallRetries(this ViewModelBase vm, IValueInfo<ushort?> periodicStrategyNumberOfCallRetries, Func<BLWorkOrder> getWorkOrder)
        {
            vm.AddValidationForMismatch(() => periodicStrategyNumberOfCallRetries)
              .When(() =>
              {
                  bool isMismatch = false;
                  if (getWorkOrder().Device.MiniDL.PeriodicStrategyNumberOfCallRetries.IsValid)
                      isMismatch = periodicStrategyNumberOfCallRetries.Value != getWorkOrder().Device.MiniDL.PeriodicStrategyNumberOfCallRetries.Value;

                  return isMismatch;
              });

            vm.AddValidationForFatal(() => periodicStrategyNumberOfCallRetries)
              .When(() => !periodicStrategyNumberOfCallRetries.Value.HasValue);
        }

        public static void AddValidationForSensor1UpThreshold(this ViewModelBase vm, IValueInfo<string> sensor1UpThreshold, Func<BLWorkOrder> getWorkOrder)
        {
            vm.AddValidationForMismatch(() => sensor1UpThreshold)
              .When(() =>
              {
                  bool isMismatch = false;
                  if (getWorkOrder().Device.MiniDL.Sensor1UpperThreshold.IsValid)
                      isMismatch = sensor1UpThreshold.Value.ToStringZeroIfNull().TryParseAsFloat() != getWorkOrder().Device.MiniDL.Sensor1UpperThreshold.Value;

                  return isMismatch;
              });
        }

        public static void AddValidationForSensor1LowThreshold(this ViewModelBase vm, IValueInfo<string> sensor1LowThreshold, Func<BLWorkOrder> getWorkOrder)
        {
            vm.AddValidationForMismatch(() => sensor1LowThreshold)
              .When(() =>
              {
                  bool isMismatch = false;
                  if (getWorkOrder().Device.MiniDL.Sensor1LowerThreshold.IsValid)
                      isMismatch = sensor1LowThreshold.Value.ToStringZeroIfNull().TryParseAsFloat() != getWorkOrder().Device.MiniDL.Sensor1LowerThreshold.Value;

                  return isMismatch;
              });
        }

        public static void AddValidationForSensor2UpThreshold(this ViewModelBase vm, IValueInfo<string> sensor2UpThreshold, Func<BLWorkOrder> getWorkOrder)
        {
            vm.AddValidationForMismatch(() => sensor2UpThreshold)
              .When(() =>
              {
                  bool isMismatch = false;
                  if (getWorkOrder().Device.MiniDL.Sensor2UpperThreshold.IsValid)
                      isMismatch = sensor2UpThreshold.Value.ToStringZeroIfNull().TryParseAsFloat() != getWorkOrder().Device.MiniDL.Sensor2UpperThreshold.Value;

                  return isMismatch;
              });
        }

        public static void AddValidationForSensor2LowThreshold(this ViewModelBase vm, IValueInfo<string> sensor2LowThreshold, Func<BLWorkOrder> getWorkOrder)
        {
            vm.AddValidationForMismatch(() => sensor2LowThreshold)
              .When(() =>
              {
                  bool isMismatch = false;
                  if (getWorkOrder().Device.MiniDL.Sensor2LowerThreshold.IsValid)
                      isMismatch = sensor2LowThreshold.Value.ToStringZeroIfNull().TryParseAsFloat() != getWorkOrder().Device.MiniDL.Sensor2LowerThreshold.Value;

                  return isMismatch;
              });
        }

        public static void AddValidationForSelectedNetworkCommunicationProtocol(this ViewModelBase vm, RETIAMMViewModelBase context, Func<IDeviceModel> getModel, IValueInfo<KVPair<NetworkCommunicationProtocols, string>> selectedNetworkCommunicationProtocol, IDeviceValue<EnigmaGprsCommunication> gprsCommunication)
        {
            selectedNetworkCommunicationProtocol.SetValidationContext(context);

            context.AddValidationForFatal(() => selectedNetworkCommunicationProtocol)
                   .When(() => selectedNetworkCommunicationProtocol.Value == null)
                  .ExceptWhenNot(() => UIDeviceRules.IsNextOrDroneKompactSupported(getModel()));

            context.AddValidationForMismatch(() => selectedNetworkCommunicationProtocol)
                   .When(() => selectedNetworkCommunicationProtocol.Value.With(x => x.Key) != gprsCommunication.Value.With(x => x.Protocol))
                   .ExceptWhenNot(() => UIDeviceRules.IsNextOrDroneKompactSupported(getModel()));
        }

        public static void AddValidationForEnigmaIpAddress(this ViewModelBase vm, RETIAMMViewModelBase context, Func<IDeviceModel> getModel, IValueInfo<string> ipAddress, IDeviceValue<EnigmaGprsCommunication> gprsCommunication)
        {
            IPAddressValidator ipAddressValidator = new IPAddressValidator();
            ipAddress.SetValidationContext(context);

            context.AddValidationForFatal(() => ipAddress)
                   .WhenNot(() => ipAddressValidator.IsValid(ipAddress.Value))
                   .When(() => ipAddress.Value.IsNullOrWhiteSpace())
                   .ExceptWhenNot(() => UIDeviceRules.IsNextOrDroneKompactSupported(getModel()));

            context.AddValidationForMismatch(() => ipAddress)
                   .When(() => ipAddress.Value != gprsCommunication.Value.With(x => x.IpAddress))
                   .ExceptWhenNot(() => UIDeviceRules.IsNextOrDroneKompactSupported(getModel()));
        }

        public static void AddValidationForEnigmaPort(this ViewModelBase vm, RETIAMMViewModelBase context, Func<IDeviceModel> getModel, IValueInfo<string> port, IDeviceValue<EnigmaGprsCommunication> gprsCommunication)
        {
            OrganizerRows organizerRows = new OrganizerRows();

            port.SetValidationContext(context);
            port.MaxLength = organizerRows.GetMaxLength(x => x.SacPort);

            context.AddValidationForFatal(() => port)
                   .When(() => port.Value.IsNullOrWhiteSpace())
                   .ExceptWhenNot(() => UIDeviceRules.IsNextOrDroneKompactSupported(getModel()));

            context.AddValidationForMismatch(() => port)
                   .When(() => port.Value != gprsCommunication.Value.With(x => x.Port))
                   .ExceptWhenNot(() => UIDeviceRules.IsNextOrDroneKompactSupported(getModel()));
        }

        public static void AddValidationForChannelEnableStatus(this ViewModelBase vm, RETIAMMViewModelBase context, IValueInfo<byte?> channelEnableStatus, IValueInfo<byte?> deviceChannelEnableStatus, bool isSupported)
        {
            channelEnableStatus.SetValidationContext(context);

            context.AddValidationForFatal(() => channelEnableStatus)
                   .ExceptWhenNot(() => isSupported)
                   .When(() => channelEnableStatus.Value == null);

            context.AddValidationForMismatch(() => channelEnableStatus)
                   .ExceptWhenNot(() => isSupported)
                   .When(() =>
                   {
                       bool isMismatch = false;

                       if (deviceChannelEnableStatus.IsValid)
                           isMismatch = channelEnableStatus.Value != deviceChannelEnableStatus.Value;

                       return isMismatch;
                   })
                   .ExceptWhenNot(() => isSupported);
        }

        public static void AddValidationForSelectedCalibrationSensor(this ViewModelBase vm, IValueInfo<KVPair<MiniDLSensors, string>> selectedCalibrationSensor)
        {
            vm.AddValidationForFatal(() => selectedCalibrationSensor)
              .When(() => selectedCalibrationSensor.Value == null);
        }

        public static void AddValidationForCalibrationValue(this ViewModelBase vm, IValueInfo<string> calibrationValue)
        {
            vm.AddValidationForFatal(() => calibrationValue)
              .When(() => calibrationValue.Value.TryParseAsFloat() == null);
        }

        public static void AddValidationForFirmwareLImageFileName(this ViewModelBase vm, IValueInfo<string> firmwareLImageFileName, Func<bool> isFirmwareLImageChosen, Func<bool> isFirmwareLImageAppropriated, Func<bool> isFirmwareHImageChosen)
        {
            vm.AddValidationForFatal(() => firmwareLImageFileName)
              .When(() => !isFirmwareLImageChosen())
              .ExceptWhen(() => isFirmwareHImageChosen());

            vm.AddValidationForFatal(() => firmwareLImageFileName)
              .When(() => isFirmwareLImageChosen() && !isFirmwareLImageAppropriated())
              .UseBrokenDescription(() => ResourcesHelper.FindResourceString("InvalidFirmwareImageFileForFirmwareL"));
        }

        public static void AddValidationForFirmwareHImageFileName(this ViewModelBase vm, IValueInfo<string> firmwareHImageFileName, Func<bool> isFirmwareHImageChosen, Func<bool> isFirmwareLImageChosen, Func<bool> isFirmwareHImageAppropriated)
        {
            vm.AddValidationForFatal(() => firmwareHImageFileName)
              .When(() => !isFirmwareHImageChosen())
              .ExceptWhen(() => isFirmwareLImageChosen());

            vm.AddValidationForFatal(() => firmwareHImageFileName)
              .When(() => isFirmwareHImageChosen() && !isFirmwareHImageAppropriated())
              .UseBrokenDescription(() => ResourcesHelper.FindResourceString("InvalidFirmwareImageFileForFirmwareH"));
        }

        public static void AddValidationForAnalysisDataFloatProperty(this ViewModelBase vm, RETIAMMViewModelBase context, IValueInfo<string> vmProperty, IDeviceValue<float> deviceFloatProperty)
        {
            vmProperty.SetValidationContext(context);
            context.AddValidationForFatal(() => vmProperty)
                   .When(() => vmProperty.Value.TryParseAsFloat() == null);
            context.AddValidationForMismatch(() => vmProperty)
                   .When(() =>
                   {
                       bool isMismatch = false;
                       if (deviceFloatProperty.IsValid)
                           isMismatch = vmProperty.Value.TryParseAsFloat() != deviceFloatProperty.Value;
                       return isMismatch;
                   });
        }

        public static void AddValidationForAnalysisDataWithRangeFloatProperty(this ViewModelBase vm, RETIAMMViewModelBase context, IValueInfo<string> vmProperty, IDeviceValue<float> deviceFloatProperty, float minValue, float maxValue)
        {
            vmProperty.SetValidationContext(context);

            context.AddValidationForFatal(() => vmProperty)
                   .WhenNot(() =>
                   {
                       float? parseVal = vmProperty.Value.TryParseAsFloat();
                       return parseVal >= minValue && parseVal <= maxValue;
                   })
                  .UseBrokenDescription(ResourcesHelper.NotInRangeMessageMask((decimal)minValue, (decimal)maxValue));

            context.AddValidationForMismatch(() => vmProperty)
                   .When(() =>
                   {
                       bool isMismatch = false;
                       if (deviceFloatProperty.IsValid)
                           isMismatch = vmProperty.Value.TryParseAsFloat() != deviceFloatProperty.Value;
                       return isMismatch;
                   });
        }

        public static void AddValidationForSelectedZFormula(this ViewModelBase vm, RETIAMMViewModelBase context, IValueInfo<KVPair<MiniDLCompressibilityFormula, string>> zFormula, IDeviceValue<MiniDLCompressibilityFormula> deviceZFormula)
        {
            zFormula.SetValidationContext(context);
            context.AddValidationForFatal(() => zFormula)
                   .When(() => zFormula.Value == null);
            context.AddValidationForMismatch(() => zFormula)
                   .When(() =>
                   {
                       bool isMismatch = false;
                       if (deviceZFormula.IsValid)
                           isMismatch = zFormula.Value.With(x => x.Key) != deviceZFormula.Value;
                       return isMismatch;
                   });
        }

        public static void AddValidationForMaxNumberOfLogRecords(this ViewModelBase vm, RETIAMMViewModelBase context, IValueInfo<ushort?> maxNumberOfLogRecords)
        {
            maxNumberOfLogRecords.SetValidationContext(context);
        }

        public static void AddValidationForLogRateFrequency(this ViewModelBase vm, RETIAMMViewModelBase context, IValueInfo<ushort?> logRateFrequency, IValueInfo<bool> isLogActive, IDeviceValue<MiniDLSlaveLoggingSettings> slaveLoggingSettings)
        {
            logRateFrequency.SetValidationContext(context);

            context.AddValidationForFatal(() => logRateFrequency)
                    .When(() => logRateFrequency.Value == null)
                    .ExceptWhenNot(() => isLogActive.Value);

            context.AddValidationForFatal(() => logRateFrequency)
                    .WhenNot(() => logRateFrequency.Value % 30 == 0)
                    .ExceptWhenNot(() => isLogActive.Value)
                    .UseBrokenDescription(string.Format(ResourcesHelper.FindResourceString("LogRateMultipleOfValueSecondsMask"), 30));

            context.AddValidationForMismatch(() => logRateFrequency)
                    .When(() =>
                    {
                        bool isMismatch = false;
                        if (slaveLoggingSettings.IsValid)
                            isMismatch = logRateFrequency.Value != slaveLoggingSettings.Value.With(x => x.Rate);
                        return isMismatch;
                    })
                    .ExceptWhenNot(() => isLogActive.Value);
        }

        public static void AddValidationForSelectedLoggingType(this ViewModelBase vm, RETIAMMViewModelBase context, IValueInfo<KVPair<MiniDLLoggingTypes, string>> selectedLoggingType, IValueInfo<bool> isLogActive, IDeviceValue<MiniDLSlaveLoggingSettings> slaveLoggingSettings)
        {
            selectedLoggingType.SetValidationContext(context);

            context.AddValidationForFatal(() => selectedLoggingType)
                   .When(() => selectedLoggingType.Value == null)
                   .ExceptWhenNot(() => isLogActive.Value);

            context.AddValidationForMismatch(() => selectedLoggingType)
                   .When(() =>
                   {
                       bool isMismatch = false;
                       if (slaveLoggingSettings.IsValid)
                           isMismatch = selectedLoggingType.Value.With(x => x.Key) != slaveLoggingSettings.Value.With(z => z.Type);
                       return isMismatch;
                   })
                   .ExceptWhenNot(() => isLogActive.Value);
        }

        public static void AddValidationForSelectedOrphanNetworkStatusMode(this ViewModelBase vm, IValueInfo<KVPair<DLMSPM1OrphanNetworkStatusMode, string>> selectedOrphanNetworkStatusMode, Func<BLWorkOrder> getWorkOrder)
        {
            vm.AddValidationForFatal(() => selectedOrphanNetworkStatusMode)
              .When(() => selectedOrphanNetworkStatusMode.Value == null)
              .ExceptWhenNot(() => UIDeviceRules.IsPM1OrfanoSupported(getWorkOrder().Device.Model));

            vm.AddValidationForMismatch(() => selectedOrphanNetworkStatusMode)
                .When(() =>
                {
                    bool isMismatch = false;
                    if (getWorkOrder().Device.PM1NetworkStatus.IsValid)
                    {
                        var selectedValue = selectedOrphanNetworkStatusMode.Value.With(x => x.Key);
                        isMismatch = selectedValue !=
                        (getWorkOrder().Device.PM1NetworkStatus.Value.GetFlag(DLMSPM1NetworkStatusMode.Orfano)
                        ? DLMSPM1OrphanNetworkStatusMode.Active : DLMSPM1OrphanNetworkStatusMode.Inactive);
                    }
                    return isMismatch;
                })
            .ExceptWhenNot(() => UIDeviceRules.IsPM1OrfanoSupported(getWorkOrder().Device.Model));
        }

        public static void AddValidationForPulseWeightVM(this ViewModelBase vm, IValueInfo<string> pulseWeightVM, Func<BLWorkOrder> getWorker)
        {
            vm.AddValidationForFatal(() => pulseWeightVM)
                .WhenNot(() => pulseWeightVM.Value.TryParseAsFloat() >= 0)
                .ExceptWhenNot(() => UIDeviceRules.IsPulseWeightVmSupported(getWorker().Device.Model));

            vm.AddValidationForMismatch(() => pulseWeightVM)
                .When(() =>
                {
                    bool isMismatch = false;
                    if (getWorker().Device.PulseWeightVM.IsValid)
                        isMismatch = pulseWeightVM.Value.TryParseAsFloat() != getWorker().Device.PulseWeightVM.Value;
                    return isMismatch;
                })
                .ExceptWhenNot(() => UIDeviceRules.IsPulseWeightVmSupported(getWorker().Device.Model));
        }

        public static void AddValidationForPulseWeightWithRangeFloatProperty(this ViewModelBase vm,
            IValueInfo<string> pulseWeightVM, Func<BLWorkOrder> getWorker, float minValue, float maxValue)
        {
            AddValidationForPulseWeightVM(vm, pulseWeightVM, getWorker);

            vm.AddValidationForFatal(() => pulseWeightVM)
              .WhenNot(() => IsValueBetweenFloatRange(pulseWeightVM.Value, minValue, maxValue))
              .UseBrokenDescription(ResourcesHelper.NotInRangeMessageMask((decimal)minValue, (decimal)maxValue))
              .ExceptWhenNot(() => UIDeviceRules.IsPulseWeightVmSupported(getWorker().Device.Model));
        }

        public static void AddValidationForAssociatedMeterSize(this ViewModelBase vm, IValueInfo<KVPair<Calibro, string>> associatedMeterSize, Func<BLWorkOrder> getWorker)
        {
            vm.AddValidationForFatal(() => associatedMeterSize)
                .When(() => associatedMeterSize.Value == null || associatedMeterSize.Value.With(x => x.Key) == Calibro.Undefined)
                .ExceptWhenNot(() => UIDeviceRules.IsSizeContSupported(getWorker().Device.Model));

            vm.AddValidationForMismatch(() => associatedMeterSize)
                .When(() =>
                {
                    bool isMismatch = false;
                    if (getWorker().Device.AssociatedMeterSize.IsValid)
                    {
                        isMismatch = associatedMeterSize.Value.With(x => x.Key) != getWorker().Device.AssociatedMeterSize.Value;
                    }

                    return isMismatch;
                })
                .ExceptWhenNot(() => UIDeviceRules.IsSizeContSupported(getWorker().Device.Model));
        }

        public static void AddValidationForCO2CTR(this ViewModelBase vm, IValueInfo<string> co2CTR, Func<BLWorkOrder> getWorker)
        {
            vm.AddValidationForFatal(() => co2CTR)
                .WhenNot(() => IsValueBetweenFloatRange(co2CTR.Value, 0, 100))
                .ExceptWhenNot(() => UIDeviceRules.IsCO2CTRSupported(getWorker().Device.Model));

            vm.AddValidationForMismatch(() => co2CTR)
                .When(() =>
                {
                    bool isMismatch = false;
                    if (getWorker().Device.CO2CTR.IsValid)
                        isMismatch = co2CTR.Value.TryParseAsFloat() != getWorker().Device.CO2CTR.Value;
                    return isMismatch;
                })
                .ExceptWhenNot(() => UIDeviceRules.IsCO2CTRSupported(getWorker().Device.Model));
        }

        public static void AddValidationForH2CTR(this ViewModelBase vm, IValueInfo<string> h2CTR, Func<BLWorkOrder> getWorker)
        {
            vm.AddValidationForFatal(() => h2CTR)
                .WhenNot(() => IsValueBetweenFloatRange(h2CTR.Value, 0, 100))
                .ExceptWhenNot(() => UIDeviceRules.IsH2CTRSupported(getWorker().Device.Model));

            vm.AddValidationForMismatch(() => h2CTR)
                .When(() =>
                {
                    bool isMismatch = false;
                    if (getWorker().Device.H2CTR.IsValid)
                        isMismatch = h2CTR.Value.TryParseAsFloat() != getWorker().Device.H2CTR.Value;
                    return isMismatch;
                })
                .ExceptWhenNot(() => UIDeviceRules.IsH2CTRSupported(getWorker().Device.Model));
        }

        public static void AddValidationForPCSCTR(this ViewModelBase vm, IValueInfo<string> pcsCTR, Func<BLWorkOrder> getWorker)
        {
            vm.AddValidationForFatal(() => pcsCTR)
                .When(() => pcsCTR.Value.TryParseAsFloat() == null)
                .ExceptWhenNot(() => UIDeviceRules.IsPCSCTRSupported(getWorker().Device.Model));

            vm.AddValidationForMismatch(() => pcsCTR)
                .When(() =>
                {
                    bool isMismatch = false;
                    if (getWorker().Device.PCSCTR.IsValid)
                        isMismatch = pcsCTR.Value.TryParseAsFloat() != getWorker().Device.PCSCTR.Value;
                    return isMismatch;
                })
                .ExceptWhenNot(() => UIDeviceRules.IsPCSCTRSupported(getWorker().Device.Model));
        }

        public static void AddValidationForDGasCTR(this ViewModelBase vm, IValueInfo<string> dGasCTR, Func<BLWorkOrder> getWorker)
        {
            vm.AddValidationForFatal(() => dGasCTR)
                .When(() => dGasCTR.Value.TryParseAsFloat() == null)
                .ExceptWhenNot(() => UIDeviceRules.IsDGasCTRSupported(getWorker().Device.Model));

            vm.AddValidationForMismatch(() => dGasCTR)
                .When(() =>
                {
                    bool isMismatch = false;
                    if (getWorker().Device.DGasCTR.IsValid)
                        isMismatch = dGasCTR.Value.TryParseAsFloat() != getWorker().Device.DGasCTR.Value;
                    return isMismatch;
                })
                .ExceptWhenNot(() => UIDeviceRules.IsDGasCTRSupported(getWorker().Device.Model));
        }

        public static void AddValidationForFromToDateTimes(this ViewModelBase vm, RETIAMMViewModelBase context,
            RETIAMMValueInfo<DateTime?> fromDateTime, RETIAMMValueInfo<DateTime?> toDateTime, RETIAMMValueInfo<bool> isFlagEventLogEnabled, bool isSupported)
        {
            fromDateTime.SetValidationContext(context);

            context.AddValidationForFatal(() => fromDateTime)
                   .When(() => isFlagEventLogEnabled.Value && fromDateTime.Value == null)
                   .ExceptWhenNot(() => isSupported);

            toDateTime.SetValidationContext(context);

            context.AddValidationForFatal(() => toDateTime)
                   .When(() => isFlagEventLogEnabled.Value && toDateTime.Value == null)
                   .ExceptWhenNot(() => isSupported);

            string messageToDateMustBeGreaterOrEqualToFromDate = ResourcesHelper.FindResourceString("MessageEndDateTimeMustBeGreaterOrEqualToBeginDateTime");
            context.AddValidationForFatal(() => toDateTime)
                   .UseBrokenDescription(messageToDateMustBeGreaterOrEqualToFromDate)
                   .When(() =>
                   {
                       var dtFrom = fromDateTime.Value;
                       var dtTo = toDateTime.Value;

                       return isFlagEventLogEnabled.Value && dtTo < dtFrom;
                   })
                   .ExceptWhenNot(() => isSupported);
        }

        public static void AddValidationForJanzSelectedTraceLoadProfilePeriod(this ViewModelBase vm, IValueInfo<KVPair<TraceLoadProfilePeriod, uint>> selectedTraceLoadProfilePeriod, Func<BLWorkOrder> getWorker)
        {
            vm.AddValidationForFatal(() => selectedTraceLoadProfilePeriod)
              .When(() => selectedTraceLoadProfilePeriod.Value == null)
              .ExceptWhenNot(() => UIDeviceRules.IsJanzTraceLoadProfilePeriodSupported(getWorker().Device.Model));

            vm.AddValidationForMismatch(() => selectedTraceLoadProfilePeriod)
              .When(() =>
              {
                  bool isMismatch = false;
                  if (getWorker().Device.TraceLoadProfilePeriod.IsValid)
                  {
                      isMismatch = (uint?)selectedTraceLoadProfilePeriod.Value.With(x => x.Key) != getWorker().Device.TraceLoadProfilePeriod.Value;
                  }

                  return isMismatch;
              })
              .ExceptWhenNot(() => UIDeviceRules.IsJanzTraceLoadProfilePeriodSupported(getWorker().Device.Model));
        }

        public static void AddValidationForDateWithTimePickerHoursMinutes(this DateWithHoursMinutesViewModel vm, RETIAMMViewModelBase context, Func<bool> isEnabled, bool isSupported)
        {
            vm.FullDateTimeChange.SetValidationContext(context);

            context.AddValidationForFatal(() => vm.FullDateTimeChange)
                   .When(() => isEnabled() && (vm.Date.Value == null || vm.HoursMinutes.Value == null))
                   .ExceptWhenNot(() => isSupported);
        }

        public static void AddValidationForRangeBetweenTwoDateTimeHoursMinutes(this DateWithHoursMinutesViewModel vmEndDateTimeHoursMinutes, RETIAMMViewModelBase context, Func<bool> isEnabled, bool isSupported, DateWithHoursMinutesViewModel vmBeginDateTimeHoursMinutes)
        {
            vmEndDateTimeHoursMinutes.FullDateTimeChange.SetValidationContext(context);

            string messageEndDatetimeMustBeGreaterOrEqualToBeginDateTime = ResourcesHelper.FindResourceString("MessageEndDateTimeMustBeGreaterOrEqualToBeginDateTime");
            context.AddValidationForFatal(() => vmEndDateTimeHoursMinutes.FullDateTimeChange)
                    .UseBrokenDescription(messageEndDatetimeMustBeGreaterOrEqualToBeginDateTime)
                   .When(() => isEnabled() && (vmEndDateTimeHoursMinutes.FullDateTime < vmBeginDateTimeHoursMinutes.FullDateTime))
                   .ExceptWhenNot(() => isSupported);
        }

        public static void AddValidationForFromToTimes(this ViewModelBase vm, RETIAMMViewModelBase context,
             RETIAMMValueInfo<TimeSpan?> from, RETIAMMValueInfo<TimeSpan?> to, RETIAMMValueInfo<bool> isFlagEventLogEnabled, bool isSupported)
        {
            from.SetValidationContext(context);

            context.AddValidationForFatal(() => from)
                   .When(() => isFlagEventLogEnabled.Value && from.Value == null)
                   .ExceptWhenNot(() => isSupported);

            to.SetValidationContext(context);

            context.AddValidationForFatal(() => to)
                   .When(() => isFlagEventLogEnabled.Value && to.Value == null)
                   .ExceptWhenNot(() => isSupported);
        }

        public static void AddValidationForManualCommunicationDelay(this ViewModelBase viewModel, IValueInfo<ushort?> manualCommunicationDelay, Func<BLWorkOrder> getWorkOrder)
        {
            viewModel.AddValidationForFatal(() => manualCommunicationDelay)
                     .When(() => manualCommunicationDelay.Value == null || manualCommunicationDelay.Value <= 0);
        }

        public static void AddValidationForSelectedManualCommunicationPushIndex(this ViewModelBase vm, IValueInfo<KVPair<byte?, string>> selectedManualCommunicationPushIndex, Func<BLWorkOrder> getWorkOrder)
        {
            vm.AddValidationForFatal(() => selectedManualCommunicationPushIndex)
              .When(() => selectedManualCommunicationPushIndex.Value.IsNullOrWhiteSpace());
        }

        private static bool IsValueBetweenFloatRange(string value, float minValue, float maxValue)
        {
            float? parseVal = value.TryParseAsFloat();
            return parseVal >= minValue && parseVal <= maxValue;
        }
    }
}
