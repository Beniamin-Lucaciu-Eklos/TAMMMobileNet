using RETIAMM.Contracts;
using RETIAMM.Contracts.Devices;
using System;
using System.Globalization;

namespace RETIAMM.Comm.Modbus.Attributes.FIO.MiniDL.Batteries
{
    public class MiniDLModemBatteryRemainAttribute : MiniDLBatteryRemainBaseAttribute
    {
        public MiniDLModemBatteryRemainAttribute(IDevice device)
            : base(239, device)
        {
        }

        public static DeviceFieldInfo CreateInfo()
        {
            return new DeviceFieldInfo(typeof(MiniDLModemBatteryRemainAttribute), SupportedMicroOpeParam, SupportedModelParams);
        }

        protected override void OnAcknowledgeReading(IDeviceValues valuesForReading)
        {
            long valueInSeconds = ValueInSecondsByFirmwareVersion(valuesForReading);
            valuesForReading.Battery1.SetValue(new BatteryInfo(new EstimatedSeconds(valueInSeconds)), ValueException);
        }

        protected override void InvalidateReading(ValueExceptionBase exInvalidate, IDeviceValues valuesForReading)
        {
            valuesForReading.Battery1.Invalidate(exInvalidate);
        }
    }
}