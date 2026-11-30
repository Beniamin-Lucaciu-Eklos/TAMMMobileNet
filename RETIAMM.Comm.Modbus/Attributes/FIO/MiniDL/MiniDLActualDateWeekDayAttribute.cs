using RETIAMM.Comm.Modbus.Types;
using RETIAMM.Contracts;
using RETIAMM.Contracts.Devices;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace RETIAMM.Comm.Modbus.Attributes.FIO.MiniDL
{
    public class MiniDLActualDateWeekDayAttribute : ModbusStringAttribute
    {
        protected static readonly MicroOperationParam SupportedMicroOpeParam = MicroOperationParam.Unassigned;
        protected static readonly ModelParam[] SupportedModelParams = new ModelParam[] { ModelParam.MINIDL };

        public MiniDLActualDateWeekDayAttribute(IDevice device)
            : base(225, 1, device, SupportedMicroOpeParam, SupportedModelParams)
        {
        }

        public MiniDLActualDateWeekDayAttribute(ushort address, ushort count, IDevice device)
            : base(address, count, device, SupportedMicroOpeParam, SupportedModelParams)
        {
        }
        public static DeviceFieldInfo CreateInfo()
        {
            return new DeviceFieldInfo(typeof(MiniDLActualDateWeekDayAttribute), SupportedMicroOpeParam, SupportedModelParams);
        }

        protected override void OnAcquireValue(object value)
        {
            uint content = (uint)value;

            DayOfWeek weekDay = (DayOfWeek)Enum.Parse(typeof(DayOfWeek), content.ToString());

            this.Value = weekDay.ToString();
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

        public override ModbusRegisterType RegisterType { get { return ModbusRegisterType.Uint; } }
    }
}
