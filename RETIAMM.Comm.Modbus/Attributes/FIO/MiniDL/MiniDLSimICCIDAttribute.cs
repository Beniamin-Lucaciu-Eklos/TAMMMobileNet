using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using RETIAMM.Common.Extensions;
using RETIAMM.Contracts.Devices;
using RETIAMM.Contracts;

namespace RETIAMM.Comm.Modbus.Attributes.FIO.MiniDL
{
    public class MiniDLSimICCIDAttribute : ModbusStringAttribute
    {
        protected static readonly MicroOperationParam SupportedMicroOpeParam = MicroOperationParam.Unassigned;
        protected static readonly ModelParam[] SupportedModelParams = new ModelParam[] { ModelParam.MINIDL };

        public MiniDLSimICCIDAttribute(IDevice device)
            : base(208, 20, ModbusSlaves.Slave6, device, SupportedMicroOpeParam, SupportedModelParams)
        {
        }

        public static DeviceFieldInfo CreateInfo()
        {
            return new DeviceFieldInfo(typeof(MiniDLSimICCIDAttribute), SupportedMicroOpeParam, SupportedModelParams);
        }

        protected override void OnAcquireValue(object value)
        {
            if (value is byte[])
            {
                string content = ((byte[])value).ToASCIIDecodedStringEmptyIfNull();
                if (content.Length >= 20)
                    Value = content.Substring(0, 20);
                else
                    Value = content;
            }
            else
            {
                Value = null;
            }
        }

        public override void SetValue(IDeviceValues valuesForReading, IDeviceValues valuesForWriting)
        {
            SetValue(valuesForWriting.ICCID.Value);
        }

        protected override void OnAcknowledgeReading(IDeviceValues valuesForReading)
        {
            valuesForReading.ICCID.SetValue(Value, ValueException);
        }

        protected override void OnAcknowledgeWriting(IDeviceValues valuesForReading, IDeviceValues valuesForWriting)
        {
            valuesForReading.ICCID.SetValue(valuesForWriting.ICCID.Value, valuesForWriting.ICCID.ValueException);
        }

        protected override void InvalidateReading(ValueExceptionBase exInvalidate, IDeviceValues valuesForReading)
        {
            valuesForReading.ICCID.Invalidate(exInvalidate);
        }
    }
}