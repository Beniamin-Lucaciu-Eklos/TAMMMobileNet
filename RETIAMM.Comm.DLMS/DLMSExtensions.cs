using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Text;
using RETIAMM.Common.Extensions;
using RETIAMM.Contracts.Apm;
using RETIAMM.Contracts.IValue;
using RETIAMM.Common.Apm;
using TSM;
using RETIAMM.Contracts.Devices;
using RETIAMM.Comm.Dlms.Types.General;

namespace RETIAMM.Comm.Dlms
{
    public static class DLMSExtensions
    {
        public static DLMSFieldBase FindWith(this DLMSFieldBase[] properties, TSM.DLMS.Attribute tsmAttribute)
        {
            return properties.FindWith(tsmAttribute.Obis, tsmAttribute.ClassId, tsmAttribute.Id);
        }

        public static DLMSFieldBase FindWith(this DLMSFieldBase[] properties, OctectString obis, int classId, int id)
        {
            DLMSFieldBase attribute = properties.First(x => x.TSMAttribute.Obis == obis && x.TSMAttribute.ClassId == classId && x.TSMAttribute.Id == id);
            return attribute;
        }

        public static TSM.DLMS.Attribute[] ToTSMAttributes(this DLMSFieldBase[] properties)
        {
            return properties.Select(x => x.TSMAttribute).ToArray();
        }

        public static TSM.DLMS.AttributeAndValue ToTSMAttributeAndValue(this DLMSFieldBase property)
        {
            return new TSM.DLMS.AttributeAndValue(property.TSMAttribute, property.TypedValue);
        }

        public static TSM.DLMS.AttributeAndValue[] ToTSMAttributeAndValues(this DLMSFieldBase[] properties)
        {
            return properties.Select(x => new TSM.DLMS.AttributeAndValue(x.TSMAttribute, x.TypedValue)).ToArray();
        }

        public static TSM.DLMS.TypedValue ToVisibleString(this string data)
        {
            return TSM.DLMS.TypedValue.CreateVisibleString(!data.IsNullOrWhiteSpace() ? data : char.MinValue.ToString());
        }

        public static TSM.DLMS.TypedValue ToOctetString(this string data, int fixedLength)
        {
            byte[] val = !data.IsNullOrWhiteSpace() ? ASCIIEncoding.ASCII.GetBytes(data) : null;
            byte[] fixedLengthVal = new byte[fixedLength];
            if (val != null)
                Array.Copy(val, fixedLengthVal, val.Length <= fixedLength ? val.Length : fixedLength);

            return fixedLengthVal.ToOctetString();
        }

        public static TSM.DLMS.TypedValue ToOctetString(this string data)
        {
            byte[] value = !data.IsNullOrWhiteSpace() ? ASCIIEncoding.ASCII.GetBytes(data) : null;
            return value.ToOctetString();
        }

        
        public static TSM.DLMS.TypedValue ToOctetString(this byte[] data)
        {
            byte[] value = data != null && data.Length > 0 ? data : new byte[0];
            return TSM.DLMS.TypedValue.CreateOctectString(value);
        }

        public static TSM.DLMS.TypedValue ToSamgasOctetString(this string data)
        {
            byte[] value = !data.IsNullOrWhiteSpace() ? ASCIIEncoding.ASCII.GetBytes(data) : null;
            return value.ToSamgasOctetString();
        }


        public static TSM.DLMS.TypedValue ToSamgasOctetString(this string data, int fixedLength)
        {
            byte[] val = !data.IsNullOrWhiteSpace() ? ASCIIEncoding.ASCII.GetBytes(data) : null;
            byte[] fixedLengthVal = new byte[fixedLength];
            if (val != null)
                Array.Copy(val, fixedLengthVal, val.Length <= fixedLength ? val.Length : fixedLength);

            return fixedLengthVal.ToSamgasOctetString();
        }

        public static TSM.DLMS.TypedValue ToSamgasOctetString(this byte[] data)
        {
            byte[] value = data != null && data.Length > 0 ? data : ASCIIEncoding.ASCII.GetBytes(char.MinValue.ToString());
            return TSM.DLMS.TypedValue.CreateOctectString(value);
        }

        public static IValueInfo[] ConvertToValueInfo(this HDLCRawField[] values)
        {
            IValueInfo[] valueInfos = values.Select(x => (IValueInfo)x).ToArray();
            return valueInfos;
        }

        public static TaskResult<IValueInfo[]> ConvertToValueInfo(this ITaskResult<HDLCRawField[]> value)
        {
            return new TaskResult<IValueInfo[]>(value.Outcome.ConvertToValueInfo(), value.Canceled, value.Exception);
        }

        public static HDLCRawField[] ConvertToHDLCRawField(this IValueInfo[] values)
        {
            HDLCRawField[] hdlcProperties = values.Select(x => (HDLCRawField)x).ToArray();
            return hdlcProperties;
        }

        public static IValueInfo[] ConvertToValueInfo(this DLMSFieldBase[] values)
        {
            IValueInfo[] valueInfos = values.Select(x => (IValueInfo)x).ToArray();
            return valueInfos;
        }

        public static TaskResult<IValueInfo[]> ConvertToValueInfo(this ITaskResult<DLMSFieldBase[]> value)
        {
            return new TaskResult<IValueInfo[]>(value.Outcome.ConvertToValueInfo(), value.Canceled, value.Exception);
        }

        public static DLMSFieldBase[] ConvertToDLMSProperty(this IValueInfo[] values)
        {
            DLMSFieldBase[] dlmsProperties = values.Select(x => (DLMSFieldBase)x).ToArray();
            return dlmsProperties;
        }

        public static TaskResult<DLMSFieldBase[]> ConvertToDLMSProperty(this ITaskResult<IValueInfo[]> value)
        {
            return new TaskResult<DLMSFieldBase[]>(value.Outcome.ConvertToDLMSProperty(), value.Canceled, value.Exception);
        }

        public static DLMSRFDeviceAddress ToRFDeviceAddress(this IDeviceValues values)
        {
            ushort? disco = values.Disco.Value.TryParseAsUshort(CultureInfo.InvariantCulture);
            DLMSRFDeviceAddress rfda = new DLMSRFDeviceAddress(disco != null ? disco.Value : (ushort)0);
            return rfda;
        }

        public static DLMSLeakageTestParameters ToLeakageTestParameters(this IDeviceValues values)
        {
            DLMSLeakageTestParameters lkg = new DLMSLeakageTestParameters();
            lkg.TestDuration = values.LeakageTestDuration.With(x => x.Value.With(y => y.Value));
            lkg.GasFlow = values.LeakageGasFlow.With(x => x.Value.With(y => y.Value));
            return lkg;
        }

        public static DLMSValveConfigurationPGV ToValveConfigurationPGVFlags(this IDeviceValues values)
        {
            DLMSValveConfigurationPGV pgv = new DLMSValveConfigurationPGV();

            pgv.MustBeClosedWhenCommAbsenceForAConfigurableTime = values.ValveMustBeClosedWhenCommAbsenceForAConfigurableTime.Value;
            pgv.MustBeClosedWhenTamperingAttemptsAboveThreshold = values.ValveMustBeClosedWhenTamperingAttemptsAboveThreshold.Value;

            pgv.MustBeClosedWhenCriticalBatteryLevel = values.ValveMustBeClosedWhenCriticalBatteryLevel.Value;
            pgv.MustBeClosedWhenUnauthorizedBatteryChange = values.ValveMustBeClosedWhenUnauthorizedBatteryChange.Value;
            pgv.MustBeClosedWhenTooLongBatteryChange = values.ValveMustBeClosedWhenTooLongBatteryChange.Value;
            pgv.MustBeClosedWhenMeasuringSystemFault = values.ValveMustBeClosedWhenMeasuringSystemFault.Value;
            pgv.CannotBeClosedOnSpecialDays = values.ValveCannotBeClosedOnSpecialDays.Value;
            pgv.PINNeededForOpening = values.ValvePINNeededForOpening.Value;
            pgv.MandatoryTestOnLossInOpening = values.ValveMandatoryTestOnLossInOpening.Value;

            return pgv;
        }

        public static DLMSPAPLogin ToPAPLogin(this IDeviceValues values)
        {
            DLMSPAPLogin pap = new DLMSPAPLogin(values.Username.Value, values.Password.Value);
            return pap;
        }
    }
}
