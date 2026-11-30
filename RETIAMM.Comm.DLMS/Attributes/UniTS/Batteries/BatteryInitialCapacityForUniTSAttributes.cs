using RETIAMM.Contracts.Devices;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using RETIAMM.Contracts;

namespace RETIAMM.Comm.Dlms.Attributes.UniTS.Batteries
{
    public abstract class BatteryInitialCapacityBaseForUniTSAttribute : DLMSUIntAttribute
    {
        public BatteryInitialCapacityBaseForUniTSAttribute(byte[] obis, int classID, int id, IDevice device,
                                                            MicroOperationParam microOpeParam, params ModelParam[] modelParams)
            : base(obis, classID, id, device, microOpeParam, modelParams)
        {
        }

        protected abstract Contracts.Devices.Batteries WorkingBattery { get; }


        public override void SetValue(IDeviceValues valuesForReading, IDeviceValues valuesForWriting)
        {
            BatteryInfo batteryInfo = valuesForWriting.BatteryChangeSettings.Value[WorkingBattery];
            SetValue((uint)batteryInfo.InitialCapacity.Value);
        }

        protected override void OnAcknowledgeReading(IDeviceValues valuesForReading)
        {
            EnsureBatteryChangesSettings(valuesForReading);
            BatteryInfo firstBatteryInfo = valuesForReading.BatteryChangeSettings.Value[WorkingBattery];
            firstBatteryInfo.InitialCapacity = (int?)Value;
        }

        protected override void OnAcknowledgeWriting(IDeviceValues valuesForReading, IDeviceValues valuesForWriting)
        {
            EnsureBatteryChangesSettings(valuesForReading);

            valuesForReading.BatteryChangeSettings.Value[WorkingBattery].InitialCapacity = valuesForWriting.BatteryChangeSettings.Value[WorkingBattery].InitialCapacity;
        }

        protected override void InvalidateReading(ValueExceptionBase exInvalidate, IDeviceValues valuesForReading)
        {
            EnsureBatteryChangesSettings(valuesForReading);

            valuesForReading.BatteryChangeSettings.Invalidate(exInvalidate);
        }

        private void EnsureBatteryChangesSettings(IDeviceValues values)
        {
            if (values.BatteryChangeSettings.Value == null)
                values.BatteryChangeSettings.SetValue(new BatteryChangeSettings(), ValueException);

            if (!values.BatteryChangeSettings.Value.ContainsKey(WorkingBattery))
                values.BatteryChangeSettings.Value.Add(WorkingBattery, new BatteryInfo());
        }
    }

    public class Battery0InitialCapacityForUniTSAttribute : BatteryInitialCapacityBaseForUniTSAttribute
    {
        protected static readonly MicroOperationParam SupportedMicroOpeParam = MicroOperationParam.BATTERY_0;
        protected static readonly ModelParam[] SupportedModelParams = new ModelParam[] { ModelParam.BATTERY_0 };

        public Battery0InitialCapacityForUniTSAttribute(IDevice device)
            : base(new byte[] { 0, 0, 96, 6, 4, 255 }, 3, 2, device, SupportedMicroOpeParam, SupportedModelParams)
        {
        }

        public static DeviceFieldInfo CreateInfo()
        {
            return new DeviceFieldInfo(typeof(Battery0InitialCapacityForUniTSAttribute), SupportedMicroOpeParam, SupportedModelParams);
        }

        protected override Contracts.Devices.Batteries WorkingBattery { get { return Contracts.Devices.Batteries.First; } }


        protected override void OnAcknowledgeReading(IDeviceValues valuesForReading)
        {
            base.OnAcknowledgeReading(valuesForReading);

            if (valuesForReading.Battery0.Value == null)
                valuesForReading.Battery0.SetValue(new BatteryInfo());

            valuesForReading.Battery0.Value.InitialCapacity = (int?) Value;
        }

    }

    public class Battery1InitialCapacityForUniTSAttribute : BatteryInitialCapacityBaseForUniTSAttribute
    {
        protected static readonly MicroOperationParam SupportedMicroOpeParam = MicroOperationParam.BATTERY_1;
        protected static readonly ModelParam[] SupportedModelParams = new ModelParam[] { ModelParam.BATTERY_1 };

        public Battery1InitialCapacityForUniTSAttribute(IDevice device)
            : base(new byte[] { 0, 1, 96, 6, 4, 255 }, 3, 2, device, SupportedMicroOpeParam, SupportedModelParams)
        {
        }

        public static DeviceFieldInfo CreateInfo()
        {
            return new DeviceFieldInfo(typeof(Battery1InitialCapacityForUniTSAttribute), SupportedMicroOpeParam, SupportedModelParams);
        }

        protected override void OnAcknowledgeReading(IDeviceValues valuesForReading)
        {
            base.OnAcknowledgeReading(valuesForReading);

            if (valuesForReading.Battery1.Value == null)
                valuesForReading.Battery1.SetValue(new BatteryInfo());

            valuesForReading.Battery1.Value.InitialCapacity = (int?)Value;
        }

        protected override Contracts.Devices.Batteries WorkingBattery { get { return Contracts.Devices.Batteries.Second; } }
    }
}