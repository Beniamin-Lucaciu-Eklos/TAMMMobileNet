using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using RETIAMM.Common.Extensions;
using RETIAMM.Contracts.Devices;
using RETIAMM.Contracts;

namespace RETIAMM.Comm.Dlms.Attributes.DlmsBase.Firmware
{
    public abstract class NonMetrologicalFirmwareVersionAttribute : FirmwareVersionAttribute
    {
        protected static readonly MicroOperationParam SupportedMicroOpeParam = MicroOperationParam.FW_NM;
        protected static readonly ModelParam[] SupportedModelParams = new ModelParam[] { ModelParam.FW_NM };

        public NonMetrologicalFirmwareVersionAttribute(byte[] obis, int classID, int id, IDevice device)
            : this(obis, classID, id, device, SupportedMicroOpeParam, SupportedModelParams)
        {
        }

        public NonMetrologicalFirmwareVersionAttribute(byte[] obis, int classID, int id, IDevice device, MicroOperationParam SupportedMicroOpeParam, ModelParam[] SupportedModelParams)
            : base(obis, classID, id, device, SupportedMicroOpeParam, SupportedModelParams)
        {
        }

        protected override void OnAcknowledgeReading(IDeviceValues valuesForReading)
        {
            valuesForReading.NonMetrologicalFirmwareVersion.SetValue(Value, ValueException);
        }

        protected override void InvalidateReading(ValueExceptionBase exInvalidate, IDeviceValues valuesForReading)
        {
            valuesForReading.NonMetrologicalFirmwareVersion.Invalidate(exInvalidate);
        }

        protected override string BuildDescriptiveValue(IDeviceValues values)
        {
            return values.NonMetrologicalFirmwareVersion.Value;
        }
    }
}