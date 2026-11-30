using RETIAMM.Comm.Dlms.Helpers;
using RETIAMM.Comm.Dlms.Types.General;
using RETIAMM.Contracts;
using RETIAMM.Contracts.Devices;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using TSM;

namespace RETIAMM.Comm.Dlms.Attributes.UniTS.Clock
{
    public class ClockTimeForUniTSAttribute : DLMSDateTimeAttribute
    {
        protected static readonly MicroOperationParam SupportedMicroOpeParam = MicroOperationParam.CLOCK;
        protected static readonly ModelParam[] SupportedModelParams = new ModelParam[] { ModelParam.CLOCK };

        public ClockTimeForUniTSAttribute(IDevice device)
            : base(new byte[] { 0, 0, 1, 0, 0, 255 }, 8, 2, device, SupportedMicroOpeParam, SupportedModelParams)
        {
        }

        public static DeviceFieldInfo CreateInfo()
        {
            return new DeviceFieldInfo(typeof(ClockTimeForUniTSAttribute), SupportedMicroOpeParam, SupportedModelParams);
        }

        protected override void OnAcquireValue(object value)
        {
            this.Value = DLMSHelper.GetTSMDateTimeForSafeDateTimeConversion((byte[])value);
        }

        public override DLMS.TypedValue TypedValue
        {
            get
            {
                return TSM.DLMS.TypedValue.CreateOctectString((byte)(Value.Year >> 8),
                                                                (byte)(Value.Year & 0xff),
                                                                (byte)Value.Month,
                                                                Value.DayOfMonth,
                                                                0xff,//DayOfWeek
                                                                Value.Hour,
                                                                Value.Minute,
                                                                Value.Second,
                                                                0xff,//Hundredths
                                                                0x0,//Deviation
                                                                0x3C,//Deviation
                                                                0x0);//Status
            }
        }

        public override void SetValue(IDeviceValues valuesForReading, IDeviceValues valuesForWriting)
        {
            SetValue(new DLMS.DateTime(valuesForWriting.LocalTime.Value));
        }

        protected override void OnAcknowledgeReading(IDeviceValues valuesForReading)
        {
            valuesForReading.LocalTime.SetValue(this.Value.ToDateTime(), this.ValueException);
        }

        protected override void OnAcknowledgeWriting(IDeviceValues valuesForReading, IDeviceValues valuesForWriting)
        {
            valuesForReading.LocalTime.SetValue(valuesForWriting.LocalTime.Value, valuesForWriting.LocalTime.ValueException);
        }

        protected override void InvalidateReading(ValueExceptionBase exInvalidate, IDeviceValues valuesForReading)
        {
            valuesForReading.LocalTime.Invalidate(exInvalidate);
        }

        protected override string BuildDescriptiveValue(IDeviceValues values)
        {
            return DLMSDescriptionsHelper.GetValueAsString(values.LocalTime.Value);
        }
    }
}