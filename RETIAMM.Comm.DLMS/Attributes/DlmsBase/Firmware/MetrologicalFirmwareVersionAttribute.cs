using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using TSM;
using RETIAMM.Common.Extensions;
using RETIAMM.Contracts.Devices;
using RETIAMM.Contracts;

namespace RETIAMM.Comm.Dlms.Attributes.DlmsBase.Firmware
{
    public abstract class MetrologicalFirmwareVersionAttribute : FirmwareVersionAttribute
    {
        protected static readonly MicroOperationParam SupportedMicroOpeParam = MicroOperationParam.FW_M;
        protected static readonly ModelParam[] SupportedModelParams = new ModelParam[] { ModelParam.FW_M };

        public MetrologicalFirmwareVersionAttribute(byte[] obis, int classID, int id, IDevice device)
            : this(obis, classID, id, device, SupportedMicroOpeParam, SupportedModelParams)
        {
        }

        public MetrologicalFirmwareVersionAttribute(byte[] obis, int classID, int id, IDevice device, MicroOperationParam SupportedMicroOpeParam, ModelParam[] SupportedModelParams)
            : base(obis, classID, id, device, SupportedMicroOpeParam, SupportedModelParams)
        {
        }

        protected override void OnAcknowledgeReading(IDeviceValues valuesForReading)
        {
            valuesForReading.MetrologicalFirmwareVersion.SetValue(this.Value, this.ValueException);
        }

        protected override void InvalidateReading(ValueExceptionBase exInvalidate, IDeviceValues valuesForReading)
        {
            valuesForReading.MetrologicalFirmwareVersion.Invalidate(exInvalidate);
        }

        protected override string BuildDescriptiveValue(IDeviceValues values)
        {
            return values.MetrologicalFirmwareVersion.Value;
        }
    }
}