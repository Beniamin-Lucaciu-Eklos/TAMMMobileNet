using DBEnum;
using RETIAMM.Contracts;
using RETIAMM.Contracts.Devices;
using RETIAMM.Common.Extensions;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using CommResources = RETIAMM.Resources.Comm.ResourcesHelper;
using ContractsResources = RETIAMM.Resources.Contracts.ResourcesHelper;
using ClientResources = RETIAMM.Resources.ResourcesHelper;

namespace RETIAMM.Comm.Modbus
{
    internal static class MiniDLDescriptionsHelper
    {
        private const string ValuesSeparator = ", ";

        private static string GetValueAsString(CurrentDiagnosticsFlags diag)
        {
            StringBuilder sbValue = new StringBuilder();

            if (diag != null)
            {
                if (diag.GetFlag(CurrentDiagnosticsValues.DigitalInput1Status))
                    sbValue.AppendWithSeparator("DigitalInput1Status", ValuesSeparator);

                if (diag.GetFlag(CurrentDiagnosticsValues.DigitalInput2Status))
                    sbValue.AppendWithSeparator("DigitalInput2Status", ValuesSeparator);

                if (diag.GetFlag(CurrentDiagnosticsValues.BatteryLevelCritical))
                    sbValue.AppendWithSeparator("BatteryLevelCritical", ValuesSeparator);

                if (diag.GetFlag(CurrentDiagnosticsValues.GeneralAlarm))
                    sbValue.AppendWithSeparator("GeneralAlarm", ValuesSeparator);

                if (diag.GetFlag(CurrentDiagnosticsValues.AlarmSensor1))
                    sbValue.AppendWithSeparator("AlarmSensor1", ValuesSeparator);

                if (diag.GetFlag(CurrentDiagnosticsValues.AlarmSensor2))
                    sbValue.AppendWithSeparator("AlarmSensor2", ValuesSeparator);

                if (diag.GetFlag(CurrentDiagnosticsValues.RTCError))
                    sbValue.AppendWithSeparator("RTCError", ValuesSeparator);

                if (diag.GetFlag(CurrentDiagnosticsValues.AlarmLogged))
                    sbValue.AppendWithSeparator("AlarmLogged", ValuesSeparator);

                if (diag.GetFlag(CurrentDiagnosticsValues.CommunicationError))
                    sbValue.AppendWithSeparator("CommunicationError", ValuesSeparator);

                if (diag.GetFlag(CurrentDiagnosticsValues.ConversionError))
                    sbValue.AppendWithSeparator("ConversionError", ValuesSeparator);
            }

            return sbValue.ToString();
        }

        public static string GetDetailedOutcomeDescriptionForGet(CurrentDiagnosticsFlags value, string errorMessage)
        {
            return GetDetailedOutcomeDescriptionForGetCore(GetValueAsString(value), errorMessage);
        }

        private static string GetValueAsString(KnownTimeZoneValues? value)
        {
            return value != null ? DBEnum<KnownTimeZoneValues>.GetDBValue(value.Value) : string.Empty;
        }

        public static string GetDetailedOutcomeDescriptionForGet(KnownTimeZoneValues? value, string errorMessage)
        {
            return GetDetailedOutcomeDescriptionForGetCore(GetValueAsString(value), errorMessage);
        }

        public static string GetDetailedOutcomeDescriptionForSet(KnownTimeZoneValues? value, KnownTimeZoneValues? previousValue, string errorMessage)
        {
            return GetDetailedOutcomeDescriptionForSetCore(GetValueAsString(value), GetValueAsString(previousValue), errorMessage);
        }

        private static string GetValueAsString(DateTime? value)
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

        private static string GetValueAsString(TimeSpan? value)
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

        private static string GetValueAsString(bool value)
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
    }
}
