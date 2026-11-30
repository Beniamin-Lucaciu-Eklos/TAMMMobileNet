using RETIAMM.Contracts.Devices;
using RETIAMM.Common.Extensions;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using RETIAMM.Contracts;
using RETIAMM.Comm.Dlms.Types.General;
using TSM;
using System.Globalization;

namespace RETIAMM.Comm.Dlms.Attributes.LLSCP.ItronCommon.Communication
{
    public abstract class AutoConnectCallingWindowBaseForItronLLSCPAttribute : DLMSAttribute<DLMSWindowElement>
    {
        protected static readonly MicroOperationParam SupportedMicroOpeParam = MicroOperationParam.Unassigned;
        protected static readonly ModelParam[] SupportedModelParams = new ModelParam[] { ModelParam.WAKE_UP1 };

        public AutoConnectCallingWindowBaseForItronLLSCPAttribute(byte[] obis, int classID, int id, IDevice device)
            : base(obis, classID, id, device, SupportedMicroOpeParam, SupportedModelParams)
        {
        }

        protected abstract IDeviceValue<TimeSpan?> GetManagedAwakeningTime(IDeviceValues values);

        protected override void OnAcquireValue(object value)
        {
            byte[] byStart = (byte[])((object[])value)[0];
            DLMSDateTime dtStart = new DLMSDateTime(byStart);

            byte[] byEnd = (byte[])((object[])value)[1];
            DLMSDateTime dtEnd = new DLMSDateTime(byEnd);

            if (IsAwakeningTimeSpecified(dtStart) && IsAwakeningTimeSpecified(dtEnd))
                Value = new DLMSWindowElement(dtStart, dtEnd);
            else
                Value = null;
        }

        public override void SetValue(IDeviceValues valuesForReading, IDeviceValues valuesForWriting)
        {
            Duration = valuesForWriting.WakeUpDurationMinutes.Value ?? valuesForWriting.Model.WakeUpDurationMinutesOrDefault;
            SetValue(Duration, GetManagedAwakeningTime(valuesForWriting).Value);
        }

        protected void SetValue(int wakeUpDurationMinutes, TimeSpan? time)
        {
            DLMSWindowElement we;

            if (time != null)
                we = DLMSWindowElement.CreateForEveryDay(time.Value, wakeUpDurationMinutes);
            else
                we = CreateDisabledWindow();

            base.SetValue(we);
        }

        public override DLMS.TypedValue TypedValue
        {
            get
            {
                DLMS.TypedValue startTimeOctets = Value.StartTime.GetBytes().ToOctetString();
                DLMS.TypedValue endTimeOctets = Value.EndTime.GetBytes().ToOctetString();
                DLMS.TypedValue weStructure = DLMS.TypedValue.CreateStruct(startTimeOctets, endTimeOctets);
                return weStructure;
            }
        }

        protected override void OnAcknowledgeReading(IDeviceValues valuesForReading)
        {
            GetManagedAwakeningTime(valuesForReading).SetValue(IsValid ? Value.With(x => x.AsTimeSpan) : null);
        }

        protected override void OnAcknowledgeWriting(IDeviceValues valuesForReading, IDeviceValues valuesForWriting)
        {
            GetManagedAwakeningTime(valuesForReading).SetValue(GetManagedAwakeningTime(valuesForWriting).Value, GetManagedAwakeningTime(valuesForWriting).ValueException);
        }

        protected override void InvalidateReading(ValueExceptionBase exInvalidate, IDeviceValues valuesForReading)
        {
            GetManagedAwakeningTime(valuesForReading).Invalidate(exInvalidate);
        }

        private bool IsAwakeningTimeSpecified(DLMSDateTime dt)
        {
            bool isSpecified = !dt.Missing.HasFlag(DLMSDateTimeMissing.Hour)
                                && !dt.Missing.HasFlag(DLMSDateTimeMissing.Minute);
            return isSpecified;
        }

        private DLMSWindowElement CreateDisabledWindow()
        {
            DLMSDateTime startTime = new DLMSDateTime(null, null, null, null, null, null, 0, false, DLMS.ClockStatus.NotSpecified);
            DLMSDateTime endTime = new DLMSDateTime(null, null, null, null, null, null, 0, false, DLMS.ClockStatus.NotSpecified);
            DLMSWindowElement windowElement = new DLMSWindowElement(startTime, endTime);
            return windowElement;
        }

        private TimeSpan? WindowStartValue
        {
            get
            {
                TimeSpan? firstValue = Value.With(x => new TimeSpan(x.StartTime.Value.Hour, x.StartTime.Value.Minute, x.StartTime.Value.Second));
                return firstValue;
            }
        }

        private TimeSpan? WindowEndValue
        {
            get
            {
                TimeSpan? endValue = Value.With(x => new TimeSpan(x.EndTime.Value.Hour, x.EndTime.Value.Minute, x.EndTime.Value.Second));
                return endValue;
            }
        }

        protected int WindowDurationOrDefault(IDeviceModel model)
        {
            int duration;

            TimeSpan? startValue = WindowStartValue;
            TimeSpan? endValue = WindowEndValue;

            if (startValue != null && endValue != null)
                duration = Convert.ToInt32((endValue.Value - startValue.Value).TotalMinutes, CultureInfo.InvariantCulture);
            else
                duration = model.WakeUpDurationMinutesOrDefault;

            return duration;
        }

        public override DLMSWindowElement Value { get; protected set; }

        protected int Duration { get; private set; }
    }

    public class AutoConnectCallingWindow1ForItronLLSCPAttribute : AutoConnectCallingWindowBaseForItronLLSCPAttribute
    {
        protected static readonly new MicroOperationParam SupportedMicroOpeParam = MicroOperationParam.Unassigned;
        protected static readonly new ModelParam[] SupportedModelParams = new ModelParam[] { ModelParam.WAKE_UP1 };

        public AutoConnectCallingWindow1ForItronLLSCPAttribute(IDevice device)
            : base(new byte[] { 0, 0, 25, 11, 128, 255 }, 1, 2, device)
        {
        }

        public static DeviceFieldInfo CreateInfo()
        {
            return new DeviceFieldInfo(typeof(AutoConnectCallingWindow1ForItronLLSCPAttribute), SupportedMicroOpeParam, SupportedModelParams);
        }

        protected override IDeviceValue<TimeSpan?> GetManagedAwakeningTime(IDeviceValues values)
        {
            return values.AwakeningTime1;
        }

        public override void SetValue(IDeviceValues valuesForReading, IDeviceValues valuesForWriting)
        {
            bool sacCommunicationEnabled = valuesForWriting.SACCommunicationEnabled.Value;

            if (sacCommunicationEnabled)
                base.SetValue(valuesForReading, valuesForWriting);
            else
                SetValue(Duration, null);
        }

        protected override void OnAcknowledgeReading(IDeviceValues valuesForReading)
        {
            base.OnAcknowledgeReading(valuesForReading);
            valuesForReading.WakeUpDurationMinutes.SetValue(IsValid ? WindowDurationOrDefault(valuesForReading.Model) : (int?)null, ValueException);

            bool isItronAutoConnectModeEnabled = Value != null;
            bool isAutoConnectModeEnabled = valuesForReading.SACCommunicationEnabled.IsValid ? valuesForReading.SACCommunicationEnabled.Value : true;
            valuesForReading.SACCommunicationEnabled.SetValue(isItronAutoConnectModeEnabled && isAutoConnectModeEnabled);
        }

        protected override void OnAcknowledgeWriting(IDeviceValues valuesForReading, IDeviceValues valuesForWriting)
        {
            base.OnAcknowledgeWriting(valuesForReading, valuesForWriting);
            valuesForReading.WakeUpDurationMinutes.SetValue(Duration, ValueException);
            valuesForReading.SACCommunicationEnabled.SetValue(valuesForWriting.SACCommunicationEnabled.Value, valuesForWriting.SACCommunicationEnabled.ValueException);
        }

        protected override void InvalidateReading(ValueExceptionBase exInvalidate, IDeviceValues valuesForReading)
        {
            base.InvalidateReading(exInvalidate, valuesForReading);
            valuesForReading.WakeUpDurationMinutes.Invalidate(exInvalidate);
            valuesForReading.SACCommunicationEnabled.Invalidate(exInvalidate);
        }
    }

    public class AutoConnectCallingWindow2ForItronLLSCPAttribute : AutoConnectCallingWindowBaseForItronLLSCPAttribute
    {
        protected static readonly new MicroOperationParam SupportedMicroOpeParam = MicroOperationParam.Unassigned;
        protected static readonly new ModelParam[] SupportedModelParams = new ModelParam[] { ModelParam.WAKE_UP2 };

        public AutoConnectCallingWindow2ForItronLLSCPAttribute(IDevice device)
            : base(new byte[] { 0, 0, 25, 12, 128, 255 }, 1, 2, device)
        {
        }

        public static DeviceFieldInfo CreateInfo()
        {
            return new DeviceFieldInfo(typeof(AutoConnectCallingWindow2ForItronLLSCPAttribute), SupportedMicroOpeParam, SupportedModelParams);
        }

        protected override IDeviceValue<TimeSpan?> GetManagedAwakeningTime(IDeviceValues values)
        {
            return values.AwakeningTime2;
        }
    }

    public class AutoConnectCallingWindow3ForItronLLSCPAttribute : AutoConnectCallingWindowBaseForItronLLSCPAttribute
    {
        protected static readonly new MicroOperationParam SupportedMicroOpeParam = MicroOperationParam.Unassigned;
        protected static readonly new ModelParam[] SupportedModelParams = new ModelParam[] { ModelParam.WAKE_UP3 };

        public AutoConnectCallingWindow3ForItronLLSCPAttribute(IDevice device)
            : base(new byte[] { 0, 0, 25, 13, 128, 255 }, 1, 2, device)
        {
        }

        public static DeviceFieldInfo CreateInfo()
        {
            return new DeviceFieldInfo(typeof(AutoConnectCallingWindow3ForItronLLSCPAttribute), SupportedMicroOpeParam, SupportedModelParams);
        }

        protected override IDeviceValue<TimeSpan?> GetManagedAwakeningTime(IDeviceValues values)
        {
            return values.AwakeningTime3;
        }
    }

    public class AutoConnectCallingWindow4ForItronLLSCPAttribute : AutoConnectCallingWindowBaseForItronLLSCPAttribute
    {
        protected static readonly new MicroOperationParam SupportedMicroOpeParam = MicroOperationParam.Unassigned;
        protected static readonly new ModelParam[] SupportedModelParams = new ModelParam[] { ModelParam.WAKE_UP4 };

        public AutoConnectCallingWindow4ForItronLLSCPAttribute(IDevice device)
            : base(new byte[] { 0, 0, 25, 14, 128, 255 }, 1, 2, device)
        {
        }

        public static DeviceFieldInfo CreateInfo()
        {
            return new DeviceFieldInfo(typeof(AutoConnectCallingWindow4ForItronLLSCPAttribute), SupportedMicroOpeParam, SupportedModelParams);
        }

        protected override IDeviceValue<TimeSpan?> GetManagedAwakeningTime(IDeviceValues values)
        {
            return values.AwakeningTime4;
        }
    }

    public class AutoConnectCallingWindow5ForItronLLSCPAttribute : AutoConnectCallingWindowBaseForItronLLSCPAttribute
    {
        protected static readonly new MicroOperationParam SupportedMicroOpeParam = MicroOperationParam.Unassigned;
        protected static readonly new ModelParam[] SupportedModelParams = new ModelParam[] { ModelParam.WAKE_UP5 };

        public AutoConnectCallingWindow5ForItronLLSCPAttribute(IDevice device)
            : base(new byte[] { 0, 0, 25, 15, 128, 255 }, 1, 2, device)
        {
        }

        public static DeviceFieldInfo CreateInfo()
        {
            return new DeviceFieldInfo(typeof(AutoConnectCallingWindow5ForItronLLSCPAttribute), SupportedMicroOpeParam, SupportedModelParams);
        }

        protected override IDeviceValue<TimeSpan?> GetManagedAwakeningTime(IDeviceValues values)
        {
            return values.AwakeningTime5;
        }
    }
}