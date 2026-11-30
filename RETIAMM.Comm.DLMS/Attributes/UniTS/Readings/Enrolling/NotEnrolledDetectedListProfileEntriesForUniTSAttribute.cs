using RETIAMM.Contracts;
using RETIAMM.Contracts.Devices;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using TSM;

namespace RETIAMM.Comm.Dlms.Attributes.UniTS.Readings.Enrolling
{
    public class NotEnrolledDetectedListProfileEntriesForUniTSAttribute : DLMSNumericAttribute<uint>
    {
        protected static readonly MicroOperationParam SupportedMicroOpeParam = MicroOperationParam.Unassigned;
        protected static readonly ModelParam[] SupportedModelParams = new ModelParam[] { ModelParam.NOT_ENROLLED_DETECTED_LIST_PROFILE_ENTRIES };

        public NotEnrolledDetectedListProfileEntriesForUniTSAttribute(IDevice device)
            : base(new byte[] { 0, 0, 21, 0, 1, 255 }, 7, 8, device, SupportedMicroOpeParam, SupportedModelParams)
        {
        }

        public static DeviceFieldInfo CreateInfo()
        {
            return new DeviceFieldInfo(typeof(NotEnrolledDetectedListProfileEntriesForUniTSAttribute), SupportedMicroOpeParam, SupportedModelParams);
        }

        protected override void OnAcknowledgeReading(IDeviceValues valuesForReading)
        {
            valuesForReading.NotEnrolledDetectedListEntriesCount.SetValue(Value, ValueException);
        }

        protected override void InvalidateReading(ValueExceptionBase exInvalidate, IDeviceValues valuesForReading)
        {
            valuesForReading.NotEnrolledDetectedListEntriesCount.Invalidate(exInvalidate);
        }
    }
}
