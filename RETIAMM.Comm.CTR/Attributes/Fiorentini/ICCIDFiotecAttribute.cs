using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using RETIAMM.Comm.Ctr.HAL.Protocols;
using RETIAMM.Contracts.Devices;
using RETIAMM.Contracts;

namespace RETIAMM.Comm.Ctr.Attributes.Fiorentini
{
    public class ICCIDFiotecAttribute : ICCIDFiotecBaseAttribute
    {
        protected static readonly MicroOperationParam SupportedMicroOpeParam = MicroOperationParam.Unassigned;
        protected static readonly ModelParam[] SupportedModelParams = new ModelParam[] { ModelParam.CCID_FIOTEC };
        protected const CTRObj ObjId = CTRObj.CustomA006Object;

        public ICCIDFiotecAttribute(IDevice device)
            : base(ObjId, device, SupportedMicroOpeParam, SupportedModelParams)
        {
        }

        public static DeviceFieldInfo CreateInfo()
        {
            return new DeviceFieldInfo(typeof(ICCIDFiotecAttribute), SupportedMicroOpeParam, SupportedModelParams);
        }

        protected override IDeviceValue<string> ValueForWritingICCID(IDeviceValues valuesForWriting)
        {
            return valuesForWriting.ICCID;
        }

        protected override IDeviceValue<string> ValueForReadingICCID(IDeviceValues valuesForReading)
        {
            return valuesForReading.ICCID;
        }

        protected override void InvalidateReading(ValueExceptionBase exInvalidate, IDeviceValues valuesForReading)
        {
            base.InvalidateReading(exInvalidate, valuesForReading);
            valuesForReading.IsSimOnChip.Invalidate(exInvalidate);
        }

        protected override string GetSetValue(IDeviceValues valuesForWriting)
        {
            return valuesForWriting.ICCID.Value;
        }
    }
}
