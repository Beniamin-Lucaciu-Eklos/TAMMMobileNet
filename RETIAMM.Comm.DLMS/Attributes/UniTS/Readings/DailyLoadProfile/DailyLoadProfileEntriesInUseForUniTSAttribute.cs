using RETIAMM.Contracts;
using RETIAMM.Contracts.Devices;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using TSM;

namespace RETIAMM.Comm.Dlms.Attributes.UniTS.Readings.DailyLoadProfile
{
    public class DailyLoadProfileEntriesInUseForUniTSAttribute : DLMSNumericAttribute<uint>
    {
        protected static readonly MicroOperationParam SupportedMicroOpeParam = MicroOperationParam.DAILY_LOAD_PROFILE;
        protected static readonly ModelParam[] SupportedModelParams = new ModelParam[] { ModelParam.DAILY_LOAD_PROFILE_ENTRIES_COUNT };

        public DailyLoadProfileEntriesInUseForUniTSAttribute(IDevice device)
        : base(new byte[] { 7, 0, 99, 99, 3, 255 }, 7, 7, device, SupportedMicroOpeParam, SupportedModelParams)
        {
        }

        public static DeviceFieldInfo CreateInfo()
        {
            return new DeviceFieldInfo(typeof(DailyLoadProfileEntriesInUseForUniTSAttribute), SupportedMicroOpeParam, SupportedModelParams);
        }

        protected override void OnAcquireValue(object value)
        {
            Value = Convert.ToUInt32(value);
        }

        protected override void OnAcknowledgeReading(IDeviceValues valuesForReading)
        {
            valuesForReading.DailyLoadProfileCount.SetValue(Value, ValueException);
        }

        protected override void InvalidateReading(ValueExceptionBase exInvalidate, IDeviceValues valuesForReading)
        {
            valuesForReading.DailyLoadProfileCount.Invalidate(exInvalidate);
        }
    }
}
