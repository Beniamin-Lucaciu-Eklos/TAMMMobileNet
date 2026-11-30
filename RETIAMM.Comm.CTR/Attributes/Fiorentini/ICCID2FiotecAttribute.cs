using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using RETIAMM.Comm.Ctr.HAL.Protocols;
using RETIAMM.Contracts.Devices;
using RETIAMM.Common.Extensions;
using RETIAMM.Contracts;

namespace RETIAMM.Comm.Ctr.Attributes.Fiorentini
{
    public class ICCID2FiotecAttribute : ICCIDFiotecBaseAttribute
    {
        protected static readonly MicroOperationParam SupportedMicroOpeParam = MicroOperationParam.Unassigned;
        protected static readonly ModelParam[] SupportedModelParams = new ModelParam[] { ModelParam.CCID2_FIOTEC };

        public ICCID2FiotecAttribute(IDevice device)
            : base(CTRObj.CustomA007Object, device, SupportedMicroOpeParam, SupportedModelParams)
        {
        }

        public static DeviceFieldInfo CreateInfo()
        {
            return new DeviceFieldInfo(typeof(ICCID2FiotecAttribute), SupportedMicroOpeParam, SupportedModelParams);
        }

        protected override IDeviceValue<string> ValueForWritingICCID(IDeviceValues valuesForWriting)
        {
            var rightDeviceValue = valuesForWriting.ICCID;
            return rightDeviceValue;
        }

        protected override IDeviceValue<string> ValueForReadingICCID(IDeviceValues valuesForReading)
        {
            return valuesForReading.ICCID2;
        }

        protected override void OnAcknowledgeReading(IDeviceValues valuesForReading)
        {
            base.OnAcknowledgeReading(valuesForReading);
            valuesForReading.IsSimOnChip.SetValue(Value.IsNullOrEmpty());
        }

        protected override void OnAcknowledgeWriting(IDeviceValues valuesForReading, IDeviceValues valuesForWriting)
        {
            base.OnAcknowledgeWriting(valuesForReading, valuesForWriting);

            valuesForReading.IsSimOnChip.SetValue(Value.IsNullOrEmpty());
        }

        protected override void InvalidateReading(ValueExceptionBase exInvalidate, IDeviceValues valuesForReading)
        {
            base.InvalidateReading(exInvalidate, valuesForReading);
            valuesForReading.IsSimOnChip.Invalidate(exInvalidate);
        }

        protected override string GetSetValue(IDeviceValues valuesForWriting)
        {
            return valuesForWriting.IsSimOnChip.Value ? null : valuesForWriting.ICCID.Value;
        }
    }
}
