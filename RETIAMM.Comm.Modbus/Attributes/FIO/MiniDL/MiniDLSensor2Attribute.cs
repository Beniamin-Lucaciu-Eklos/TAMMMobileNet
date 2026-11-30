using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using TSM;
using System.Globalization;
using RETIAMM.Contracts.Devices;
using RETIAMM.Contracts;

namespace RETIAMM.Comm.Modbus.Attributes.FIO.MiniDL
{
    public class MiniDLSensor2Attribute : ModbusStringAttribute
    {
        protected static readonly MicroOperationParam SupportedMicroOpeParam = MicroOperationParam.Unassigned;
        protected static readonly ModelParam[] SupportedModelParams = new ModelParam[] { ModelParam.MINIDL };

        public MiniDLSensor2Attribute(IDevice device)
            : this(214, 5, ModbusSlaves.Slave2, device)
        {
        }

        public MiniDLSensor2Attribute(ushort address, ushort count, ModbusSlaves slave, IDevice device)
            : base(address, count, slave, device, SupportedMicroOpeParam, SupportedModelParams)
        {
        }

        public static DeviceFieldInfo CreateInfo()
        {
            return new DeviceFieldInfo(typeof(MiniDLSensor2Attribute), SupportedMicroOpeParam, SupportedModelParams);
        }


        protected override void OnAcquireValue(object value)
        {
            string[] content = ((System.Collections.IEnumerable)value)
                               .Cast<object>()
                               .Select(x => x.ToString())
                               .ToArray();

            short tipo = short.Parse(content[0], CultureInfo.InvariantCulture);
            float fval = float.Parse(content[1], CultureInfo.InvariantCulture);

            if (tipo != 0)
                Value = fval.ToString(CultureInfo.InvariantCulture);
            else
                Value = RETIAMM.Resources.ResourcesHelper.GetResourceString("SensorOff");
        }

        public override void SetValue(IDeviceValues valuesForReading, IDeviceValues valuesForWriting)
        {

        }

        protected override void OnAcknowledgeReading(IDeviceValues valuesForReading)
        {

        }

        protected override void OnAcknowledgeWriting(IDeviceValues valuesForReading, IDeviceValues valuesForWriting)
        {

        }

        protected override void InvalidateReading(ValueExceptionBase exInvalidate, IDeviceValues valuesForReading)
        {

        }
    }
}
