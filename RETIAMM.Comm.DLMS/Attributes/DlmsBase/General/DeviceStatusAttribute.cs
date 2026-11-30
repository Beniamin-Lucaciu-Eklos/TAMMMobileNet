using RETIAMM.Contracts;
using RETIAMM.Contracts.Devices;
using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Text;
using TSM;

namespace RETIAMM.Comm.Dlms.Attributes.DlmsBase.General
{
    public abstract class DeviceStatusAttribute : DLMSAttribute<DeviceStatus>
    {
        protected static readonly MicroOperationParam SupportedMicroOpeParam = MicroOperationParam.Unassigned;
        protected static readonly ModelParam[] SupportedModelParams = new ModelParam[] { ModelParam.UNITS_STATUS };

        public DeviceStatusAttribute(byte[] obis, int classID, int id, IDevice device)
            : base(obis, classID, id, device, SupportedMicroOpeParam, SupportedModelParams)
        {
        }

        protected override void OnAcquireValue(object value)
        {
            Value = ExtractStatus(value as byte?);
        }

        private DeviceStatus ExtractStatus(byte? content)
        {
            if (content == 0x0)
                return DeviceStatus.Normal;
            else if (content == 0x1)
                return DeviceStatus.Maintenance;
            else if (content == 0x3)
                return DeviceStatus.NotConfigured;
            else
                return DeviceStatus.InError;
        }

        public override void SetValue(IDeviceValues valuesForReading, IDeviceValues valuesForWriting)
        {
            SetValue(valuesForWriting.Status.Value);
        }

        protected override void OnAcknowledgeReading(IDeviceValues valuesForReading)
        {
            valuesForReading.Status.SetValue(this.Value);
        }

        protected override void OnAcknowledgeWriting(IDeviceValues valuesForReading, IDeviceValues valuesForWriting)
        {
            valuesForReading.Status.SetValue(valuesForWriting.Status.Value, valuesForWriting.Status.ValueException);
        }

        protected override void InvalidateReading(ValueExceptionBase exInvalidate, IDeviceValues valuesForReading)
        {
            valuesForReading.Status.Invalidate(exInvalidate);
        }

        public override DeviceStatus Value { get; protected set; }

        public override bool IsValid { get { return this.ValueException == null && this.Value != DeviceStatus.InError; } }
    }
}
