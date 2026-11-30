using RETIAMM.Contracts;
using RETIAMM.Contracts.Devices;
using RETIAMM.Comm.Modbus.Helpers;
using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Text;
using RETIAMM.Comm.Modbus.Types;

namespace RETIAMM.Comm.Modbus.Attributes.FIO.MiniDL.Batteries
{
    public abstract class MiniDLBatteryRemainBaseAttribute : ModbusNumericAttribute<uint>
    {
        protected static readonly MicroOperationParam SupportedMicroOpeParam = MicroOperationParam.Unassigned;
        protected static readonly ModelParam[] SupportedModelParams = new ModelParam[] { ModelParam.MINIDL };

        public MiniDLBatteryRemainBaseAttribute(ushort address, IDevice device)
            : base(address, 1, device, SupportedMicroOpeParam, SupportedModelParams)
        {
        }

        protected override void OnAcquireValue(object value)
        {
            Value = Convert.ToUInt16(value, CultureInfo.InvariantCulture);
        }

        protected long ValueInSecondsByFirmwareVersion(IDeviceValues values)
        {
            bool isAncientFirmwareH = values.FirmwareVersionHAsBytes.Value.IsFirmwareVersionSmallerThan(new byte[] { 10, 1 });
            bool isAncientFirmwareL = values.FirmwareVersionLAsBytes.Value.IsFirmwareVersionSmallerThan(new byte[] { 5, 1 });

            long valueInSeconds;
            if (isAncientFirmwareH || isAncientFirmwareL)
            {
                valueInSeconds = Value * 3600;
            }
            else
            {
                valueInSeconds = Value * 3600 * 24;
            }

            return valueInSeconds;
        }

        protected override abstract void OnAcknowledgeReading(IDeviceValues valuesForReading);

        protected override abstract void InvalidateReading(ValueExceptionBase exInvalidate, IDeviceValues valuesForReading);

        public override ModbusRegisterType RegisterType { get { return ModbusRegisterType.Uint; } }
    }
}