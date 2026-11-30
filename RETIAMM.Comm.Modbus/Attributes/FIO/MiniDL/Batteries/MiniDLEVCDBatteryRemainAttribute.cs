using RETIAMM.Contracts;
using RETIAMM.Contracts.Devices;
using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Text;

namespace RETIAMM.Comm.Modbus.Attributes.FIO.MiniDL.Batteries
{
    public class MiniDLEVCDBatteryRemainAttribute : MiniDLBatteryRemainBaseAttribute
    {
        public MiniDLEVCDBatteryRemainAttribute(IDevice device)
            : base(240, device)
        {
        }

        public static DeviceFieldInfo CreateInfo()
        {
            return new DeviceFieldInfo(typeof(MiniDLEVCDBatteryRemainAttribute), SupportedMicroOpeParam, SupportedModelParams);
        }

        protected override void OnAcknowledgeReading(IDeviceValues valuesForReading)
        {
            long valueInSeconds = ValueInSecondsByFirmwareVersion(valuesForReading);
            valuesForReading.Battery0.SetValue(new BatteryInfo(new EstimatedSeconds(valueInSeconds)), ValueException);
        }

        protected override void InvalidateReading(ValueExceptionBase exInvalidate, IDeviceValues valuesForReading)
        {
            valuesForReading.Battery0.Invalidate(exInvalidate);
        }
    }
}