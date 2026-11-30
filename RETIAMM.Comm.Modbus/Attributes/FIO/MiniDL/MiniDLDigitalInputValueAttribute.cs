using RETIAMM.Comm.Modbus.Types;
using RETIAMM.Comm.Modbus.Types.FIO.MiniDL;
using RETIAMM.Contracts;
using RETIAMM.Contracts.Devices;
using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Text;

namespace RETIAMM.Comm.Modbus.Attributes.FIO.MiniDL
{
    public class MiniDLDigitalInputValueAttribute : ModbusAttribute<MiniDLDigitalInputValue>
    {
        protected static readonly MicroOperationParam SupportedMicroOpeParam = MicroOperationParam.Unassigned;
        protected static readonly ModelParam[] SupportedModelParams = new ModelParam[] { ModelParam.MINIDL };

        public MiniDLDigitalInputValueAttribute(IDevice device)
            : this(229, 1, 2, device)
        {
            
        }

        public MiniDLDigitalInputValueAttribute(ushort address, ushort count, int slave, IDevice device)
            : base(address, count, device, SupportedMicroOpeParam, SupportedModelParams)
        {
            Value = new MiniDLDigitalInputValue();
        }

        public static DeviceFieldInfo CreateInfo()
        {
            return new DeviceFieldInfo(typeof(MiniDLDigitalInputValueAttribute), SupportedMicroOpeParam, SupportedModelParams);
        } 

        protected override void OnAcquireValue(object value)
        {
            Value = new MiniDLDigitalInputValue((MiniDLDigitalInputValueFlags)Convert.ToUInt16(value, CultureInfo.InvariantCulture));
        }

        public override void SetValue(IDeviceValues valuesForReading, IDeviceValues valuesForWriting)
        {

        }

        public override MiniDLDigitalInputValue Value { get; protected set; }

        public override ModbusRegisterType RegisterType { get { return ModbusRegisterType.Uint; } }

        protected override void OnAcknowledgeReading(IDeviceValues valuesForReading)
        {
            valuesForReading.MiniDL.DigitalInput1Value.SetValue(this.Value.DigitalInput1Status, this.ValueException);
            valuesForReading.MiniDL.DigitalInput2Value.SetValue(this.Value.DigitalInput2Status, this.ValueException);
        }

        protected override void OnAcknowledgeWriting(IDeviceValues valuesForReading, IDeviceValues valuesForWriting)
        {
            //nothing to do here
        }

        protected override void InvalidateReading(ValueExceptionBase exInvalidate, IDeviceValues valuesForReading)
        {
            valuesForReading.MiniDL.DigitalInput1Value.Invalidate(exInvalidate);
            valuesForReading.MiniDL.DigitalInput2Value.Invalidate(exInvalidate);
        }
    }
}