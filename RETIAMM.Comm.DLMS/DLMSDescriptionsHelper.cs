using DBEnum;
using RETIAMM.Comm.Dlms.Attributes;
using RETIAMM.Comm.Dlms.Layers;
using RETIAMM.Contracts;
using RETIAMM.Contracts.Devices;
using RETIAMM.Common.Extensions;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using TSM;
using CommResources = RETIAMM.Resources.Comm.ResourcesHelper;
using ContractsResources = RETIAMM.Resources.Contracts.ResourcesHelper;
using ClientResources = RETIAMM.Resources.ResourcesHelper;
using System.Globalization;
using RETIAMM.Comm.Dlms.Types.General;
using RETIAMM.Comm.Dlms.Attributes.DlmsBase.General;

namespace RETIAMM.Comm.Dlms
{
    public static class DLMSDescriptionsHelper
    {
        public const string ValuesSeparator = ", ";

        public static string GetValueAsString(object value, bool bytesAsAscii)
        {
            string stringValue = value.ValueToString(bytesAsAscii);
            return stringValue;
        }

        public static string GetValueAsString(DeviceStatus value)
        {
            return ContractsResources.GetLocalizedDBDescription(value);
        }

        public static string GetDetailedOutcomeDescriptionForGet(DeviceStatus value, string errorMessage)
        {
            return GetDetailedOutcomeDescriptionForGetCore(GetValueAsString(value), errorMessage);
        }

        public static string GetValueAsString(DLMSLeakageTestParameters value)
        {
            return value != null ? string.Format("TestDuration:{0}, GasFlow:{1}", value.TestDuration, value.GasFlow) : string.Empty;
        }

        public static string GetDetailedOutcomeDescriptionForGet(DLMSLeakageTestParameters value, string errorMessage)
        {
            return GetDetailedOutcomeDescriptionForGet(GetValueAsString(value), errorMessage);
        }

        public static string GetDetailedOutcomeDescriptionForSet(DLMSLeakageTestParameters value, DLMSLeakageTestParameters previousValue, string errorMessage)
        {
            return GetDetailedOutcomeDescriptionForSetCore(GetValueAsString(value), GetValueAsString(previousValue), errorMessage);
        }

        public static string GetValueAsString(DLMSPAPLogin value)
        {
            return value != null ? string.Format("{0}:{1}, {2}:{3}", ClientResources.GetResourceString("Username"), value.Username, ClientResources.GetResourceString("Password"), value.Password) : string.Empty;
        }

        public static string GetDetailedOutcomeDescriptionForGet(DLMSPAPLogin value, string errorMessage)
        {
            return GetDetailedOutcomeDescriptionForGetCore(GetValueAsString(value), errorMessage);
        }

        public static string GetDetailedOutcomeDescriptionForSet(DLMSPAPLogin value, DLMSPAPLogin previousValue, string errorMessage)
        {
            return GetDetailedOutcomeDescriptionForSetCore(GetValueAsString(value), GetValueAsString(previousValue), errorMessage);
        }

        public static string GetValueAsString(DLMSAutoConnectMode value, DeviceModelNames modelName)
        {
            return value.IsCommunicationEnabled(modelName) ? ClientResources.GetResourceString("SACCommunicationEnabled") : ClientResources.GetResourceString("SACCommunicationDisabled");
        }

        public static string GetDetailedOutcomeDescriptionForGet(DLMSAutoConnectMode value, DeviceModelNames modelName, string errorMessage)
        {
            return GetDetailedOutcomeDescriptionForGetCore(GetValueAsString(value, modelName), errorMessage);
        }

        public static string GetDetailedOutcomeDescriptionForSet(DLMSAutoConnectMode value, DeviceModelNames modelName, DLMSAutoConnectMode previousValue, string errorMessage)
        {
            return GetDetailedOutcomeDescriptionForSetCore(GetValueAsString(value, modelName), GetValueAsString(previousValue, modelName), errorMessage);
        }

        //public static string GetValueAsString(AutoConnectObject value)
        //{
        //    return value != null ? string.Format("{0}, delay:{1}, repetitions:{2}", value.DestinationList.Value.FirstOrDefault(), value.RepetitionDelay.Value, value.Repetitions.Value) : string.Empty;
        //}

        //public static string GetDetailedOutcomeDescriptionForGet(AutoConnectObject value, string errorMessage)
        //{
        //    return GetDetailedOutcomeDescriptionForGetCore(GetValueAsString(value), errorMessage);
        //}

        //public static string GetDetailedOutcomeDescriptionForSet(AutoConnectObject value, AutoConnectObject previousValue, string errorMessage)
        //{
        //    return GetDetailedOutcomeDescriptionForSetCore(GetValueAsString(value), GetValueAsString(previousValue), errorMessage);
        //}

        public static string GetValueAsString(IEnumerable<DLMSPM1ExecutionTime> executionTimes, TimeSpan? randomisationStartInterval)
        {
            StringBuilder sbValue = new StringBuilder();

            executionTimes.Each(x =>
            {
                if (x != null)
                    sbValue.AppendWithSeparator(x.Value.ExtractTime().With(y => y.ToString()), ValuesSeparator);
            });

            sbValue.AppendWithSeparator(GetValueAsString(randomisationStartInterval), ValuesSeparator);

            return sbValue.ToString();
        }

        //public static string GetDetailedOutcomeDescriptionForGet(PM1PushObject value, string errorMessage)
        //{
        //    return GetDetailedOutcomeDescriptionForGetCore(GetValueAsString(value.PushScheduler.Value, value.RandomisationStartInterval.Value), errorMessage);
        //}

        //public static string GetDetailedOutcomeDescriptionForSet(PM1PushObject value,
        //                                                        IEnumerable<DLMSPM1ExecutionTime> previousExecutionTimes, TimeSpan? previousRandomisationStartInterval,
        //                                                        string errorMessage)
        //{
        //    return GetDetailedOutcomeDescriptionForSetCore(GetValueAsString(value.PushScheduler.Value, value.RandomisationStartInterval.Value),
        //                                                    GetValueAsString(previousExecutionTimes, previousRandomisationStartInterval), errorMessage);
        //}

        public static string GetValueAsString(DLMSRFDeviceAddress value)
        {
            return value != null ? value.UtilityCode.FormatAsDlmsDisco() : string.Empty;
        }

        public static string GetDetailedOutcomeDescriptionForGet(DLMSRFDeviceAddress value, string errorMessage)
        {
            return GetDetailedOutcomeDescriptionForGetCore(GetValueAsString(value), errorMessage);
        }

        public static string GetDetailedOutcomeDescriptionForSet(DLMSRFDeviceAddress value, DLMSRFDeviceAddress previousValue, string errorMessage)
        {
            return GetDetailedOutcomeDescriptionForSetCore(GetValueAsString(value), GetValueAsString(previousValue), errorMessage);
        }

        public static string GetValueAsString(DLMSValveConfigurationPGV value)
        {
            StringBuilder sbValue = new StringBuilder();

            if (value != null)
            {
                if (value.MustBeClosedWhenCommAbsenceForAConfigurableTime)
                    sbValue.AppendWithSeparator("MustBeClosedWhenCommAbsenceForAConfigurableTime", ValuesSeparator);

                if (value.MustBeClosedWhenTamperingAttemptsAboveThreshold)
                    sbValue.AppendWithSeparator("MustBeClosedWhenTamperingAttemptsAboveThreshold", ValuesSeparator);

                if (value.MustBeClosedWhenCriticalBatteryLevel)
                    sbValue.AppendWithSeparator("MustBeClosedWhenCriticalBatteryLevel", ValuesSeparator);

                if (value.MustBeClosedWhenUnauthorizedBatteryChange)
                    sbValue.AppendWithSeparator("MustBeClosedWhenUnauthorizedBatteryChange", ValuesSeparator);

                if (value.MustBeClosedWhenTooLongBatteryChange)
                    sbValue.AppendWithSeparator("MustBeClosedWhenTooLongBatteryChange", ValuesSeparator);

                if (value.MustBeClosedWhenMeasuringSystemFault)
                    sbValue.AppendWithSeparator("MustBeClosedWhenMeasuringSystemFault", ValuesSeparator);

                if (value.CannotBeClosedOnSpecialDays)
                    sbValue.AppendWithSeparator("CannotBeClosedOnSpecialDays", ValuesSeparator);

                if (value.PINNeededForOpening)
                    sbValue.AppendWithSeparator("PINNeededForOpening", ValuesSeparator);

                if (value.MandatoryTestOnLossInOpening)
                    sbValue.AppendWithSeparator("MandatoryTestOnLossInOpening", ValuesSeparator);
            }

            return sbValue.ToString();
        }

        public static string GetDetailedOutcomeDescriptionForGet(DLMSValveConfigurationPGV value, string errorMessage)
        {
            return GetDetailedOutcomeDescriptionForGetCore(GetValueAsString(value), errorMessage);
        }

        public static string GetDetailedOutcomeDescriptionForSet(DLMSValveConfigurationPGV value, DLMSValveConfigurationPGV previousValue, string errorMessage)
        {
            return GetDetailedOutcomeDescriptionForSetCore(GetValueAsString(value), GetValueAsString(previousValue), errorMessage);
        }

        public static string GetValueAsString(DLMSValveClosureCause value)
        {
            StringBuilder sbValue = new StringBuilder();

            if (value != null)
            {
                if (value.ValveClosedDueToCommunicationAbsenceForFewDays)
                    sbValue.AppendWithSeparator("ValveClosedDueToCommunicationAbsenceForFewDays", ValuesSeparator);
                if (value.ValveClosedDueToCommunicationAbsenceForFewDays)
                    sbValue.AppendWithSeparator("ValveClosedDueToCommunicationAbsenceForFewDays", ValuesSeparator);
                if (value.ValveClosedDueToFewTamperingAttempts)
                    sbValue.AppendWithSeparator("ValveClosedDueToFewTamperingAttempts", ValuesSeparator);
                if (value.ValveClosedDueToBatteryLevelBelowDefinedValue)
                    sbValue.AppendWithSeparator("ValveClosedDueToBatteryLevelBelowDefinedValue", ValuesSeparator);
                if (value.ValveClosedDueToUnauthorizedBatteryChange)
                    sbValue.AppendWithSeparator("ValveClosedDueToUnauthorizedBatteryChange", ValuesSeparator);
                if (value.ValveClosedDueToBatteryChangeTimeExceededMaximumLimit)
                    sbValue.AppendWithSeparator("ValveClosedDueToBatteryChangeTimeExceededMaximumLimit", ValuesSeparator);
                if (value.ValveClosedDueToMeasuringSystemFault)
                    sbValue.AppendWithSeparator("ValveClosedDueToMeasuringSystemFault", ValuesSeparator);
                if (value.ValveClosedDueToRemoteOrLocalCommand)
                    sbValue.AppendWithSeparator("ValveClosedDueToRemoteOrLocalCommand", ValuesSeparator);
            }

            return sbValue.ToString();
        }

        public static string GetDetailedOutcomeDescriptionForGet(DLMSValveClosureCause value, string errorMessage)
        {
            return GetDetailedOutcomeDescriptionForGetCore(GetValueAsString(value), errorMessage);
        }

        public static string GetValueAsString(TSM.DLMS.DateTime value)
        {
            return value.FormatAsUIDateTime();
        }

        public static string GetDetailedOutcomeDescriptionForGet(TSM.DLMS.DateTime value, string errorMessage)
        {
            return GetDetailedOutcomeDescriptionForGetCore(GetValueAsString(value), errorMessage);
        }

        public static string GetDetailedOutcomeDescriptionForSet(TSM.DLMS.DateTime value, TSM.DLMS.DateTime previousValue, string errorMessage)
        {
            return GetDetailedOutcomeDescriptionForSetCore(GetValueAsString(value), GetValueAsString(previousValue), errorMessage);
        }

        public static string GetValueAsString(DateTime? value)
        {
            return value.FormatAsUIDateTime();
        }

        public static string GetDetailedOutcomeDescriptionForGet(DateTime? value, string errorMessage)
        {
            return GetDetailedOutcomeDescriptionForGetCore(GetValueAsString(value), errorMessage);
        }

        public static string GetDetailedOutcomeDescriptionForSet(DateTime? value, DateTime? previousValue, string errorMessage)
        {
            return GetDetailedOutcomeDescriptionForSetCore(GetValueAsString(value), GetValueAsString(previousValue), errorMessage);
        }

        public static string GetValueAsString(TimeSpan? value)
        {
            return value.FormatAsUITime();
        }

        public static string GetDetailedOutcomeDescriptionForGet(TimeSpan? value, string errorMessage)
        {
            return GetDetailedOutcomeDescriptionForGetCore(GetValueAsString(value), errorMessage);
        }

        public static string GetDetailedOutcomeDescriptionForSet(TimeSpan? value, TimeSpan? previousValue, string errorMessage)
        {
            return GetDetailedOutcomeDescriptionForSetCore(GetValueAsString(value), GetValueAsString(previousValue), errorMessage);
        }

        public static string GetDetailedOutcomeDescriptionForGet(uint value, string errorMessage)
        {
            return GetDetailedOutcomeDescriptionForGetCore(value.ToString(), errorMessage);
        }

        public static string GetDetailedOutcomeDescriptionForSet(uint value, uint previousValue, string errorMessage)
        {
            return GetDetailedOutcomeDescriptionForSetCore(value.ToString(), previousValue.ToString(), errorMessage);
        }
        public static string GetDetailedOutcomeDescriptionForSet(ushort value, ushort previousValue, string errorMessage)
        {
            return GetDetailedOutcomeDescriptionForSetCore(value.ToString(), previousValue.ToString(), errorMessage);
        }

        public static string GetDetailedOutcomeDescriptionForGet(ushort value, string errorMessage)
        {
            return GetDetailedOutcomeDescriptionForGetCore(value.ToString(), errorMessage);
        }

        public static string GetDetailedOutcomeDescriptionForGet(ushort? value, string errorMessage)
        {
            return GetDetailedOutcomeDescriptionForGetCore(value.With(x => x.ToString()), errorMessage);
        }

        public static string GetDetailedOutcomeDescriptionForSet(ushort? value, ushort? previousValue, string errorMessage)
        {
            return GetDetailedOutcomeDescriptionForSetCore(value.With(x => x.ToString()), previousValue.With(x => x.ToString()), errorMessage);
        }

        public static string GetValueAsString(bool value)
        {
            return ClientResources.GetResourceString(value ? "Enabled" : "Disabled");
        }

        public static string GetDetailedOutcomeDescriptionForGet(bool value, string errorMessage)
        {
            return GetDetailedOutcomeDescriptionForGetCore(GetValueAsString(value), errorMessage);
        }

        public static string GetDetailedOutcomeDescriptionForSet(bool value, bool previousValue, string errorMessage)
        {
            return GetDetailedOutcomeDescriptionForSetCore(GetValueAsString(value), GetValueAsString(previousValue), errorMessage);
        }

        public static string GetDetailedOutcomeDescriptionForGet(string value, string errorMessage)
        {
            return GetDetailedOutcomeDescriptionForGetCore(value, errorMessage);
        }

        public static string GetDetailedOutcomeDescriptionForSet(string value, string previousValue, string errorMessage)
        {
            return GetDetailedOutcomeDescriptionForSetCore(value, previousValue, errorMessage);
        }

        public static string GetDetailedOutcomeDescriptionForGetCore(object value, string errorMessage)
        {
            if (errorMessage.IsNullOrEmpty())
            {
                string valueText = value.With(x => x.ToString());
                valueText = !valueText.IsNullOrEmpty() ? valueText : ClientResources.GetResourceString("NoValueAcquired");
                return string.Format(ClientResources.GetResourceString("OperationGetSuccessfulDetailInfoMask"), valueText);
            }
            else
            {
                return string.Format(ClientResources.GetResourceString("OperationGetFailedDetailInfoMask"), errorMessage);
            }
        }

        public static string GetDetailedOutcomeDescriptionForSetCore(object value, object previousValue, string errorMessage)
        {
            if (errorMessage.IsNullOrEmpty())
            {
                return string.Format(ClientResources.GetResourceString("OperationSetSuccessfulDetailInfoMask"), value, previousValue);
            }
            else
            {
                return string.Format(ClientResources.GetResourceString("OperationSetFailedDetailInfoMask"), value, previousValue, errorMessage);
            }
        }

        public static string GetDetailedOutcomeDescriptionForAction(string errorMessage)
        {
            if (errorMessage.IsNullOrEmpty())
            {
                return ClientResources.GetResourceString("OperationActionSuccessfulDetailInfo");
            }
            else
            {
                return string.Format(ClientResources.GetResourceString("OperationActionFailedDetailInfoMask"), errorMessage);
            }
        }

        public static string FormatAsUIDateTime(this TSM.DLMS.DateTime value)
        {
            return value.With(x => ((DateTime?)x.ToDateTime()).FormatAsUIDateTime());
        }
    }
}
