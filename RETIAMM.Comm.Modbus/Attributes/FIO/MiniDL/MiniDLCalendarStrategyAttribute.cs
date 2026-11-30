using RETIAMM.Contracts;
using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Text;
using RETIAMM.Common.Extensions;
using RETIAMM.Contracts.Devices;
using RETIAMM.Comm.Modbus.Types;

namespace RETIAMM.Comm.Modbus.Attributes.FIO.MiniDL
{
    public class MiniDLCalendarStrategyAttribute : ModbusStringAttribute
    {
        protected static readonly MicroOperationParam SupportedMicroOpeParam = MicroOperationParam.Unassigned;
        protected static readonly ModelParam[] SupportedModelParams = new ModelParam[] { ModelParam.MINIDL };

        public MiniDLCalendarStrategyAttribute(IDevice device)
            : base(234, 4, ModbusSlaves.Slave6, device, SupportedMicroOpeParam, SupportedModelParams)
        {
        }

        public static DeviceFieldInfo CreateInfo()
        {
            return new DeviceFieldInfo(typeof(MiniDLCalendarStrategyAttribute), SupportedMicroOpeParam, SupportedModelParams);
        }

        protected override void OnAcquireValue(object value)
        {
            string content = System.Text.Encoding.Unicode.GetString((byte[])value);
            this.Value = content;
        }

        public override void SetValue(IDeviceValues valuesForReading, IDeviceValues valuesForWriting)
        {
            bool EnableSACCommunication = valuesForWriting.SACCommunicationEnabled.IsValid ? valuesForWriting.SACCommunicationEnabled.Value : (valuesForReading.SACCommunicationEnabled.IsValid ? valuesForReading.SACCommunicationEnabled.Value : true);
            byte[] strategy = new byte[4] { 0, 0, 0, 0 };
            if (EnableSACCommunication)
                strategy = new byte[4] { 127, 255, 255, 255 };
            string content = Encoding.Unicode.GetString(strategy);

            SetValue(content);
        }

        protected override void OnAcknowledgeReading(IDeviceValues valuesForReading)
        {
            valuesForReading.SACCommunicationEnabled.SetValue(Value.IsNullOrEmpty() ? false : true, ValueException);
        }

        protected override void OnAcknowledgeWriting(IDeviceValues valuesForReading, IDeviceValues valuesForWriting)
        {
            //valuesForReading.CalendarStrategy.SetValue(Value, ValueException);
        }

        protected override void InvalidateReading(ValueExceptionBase exInvalidate, IDeviceValues valuesForReading)
        {
            //valuesForReading.CalendarStrategy.Invalidate(exInvalidate);
        }

        public override ModbusRegisterType RegisterType { get { return ModbusRegisterType.Unicode; } }
    }
}