using RETIAMM.Comm.Ctr.HAL.Protocols;
using RETIAMM.Contracts;
using RETIAMM.Contracts.Devices;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using RETIAMM.Comm.Ctr.Types;
using RETIAMM.Contracts.Comm.Layers;

namespace RETIAMM.Comm.Ctr.Attributes
{
    public class BatteriesRemainingUseTimeAttribute : CtrFieldBase<CtrBatteriesRemainingUseTimes>
    {
        protected static readonly MicroOperationParam SupportedMicroOpeParam = MicroOperationParam.Unassigned;
        protected static readonly ModelParam[] SupportedModelParams = new ModelParam[] { ModelParam.BATTERY };

        public BatteriesRemainingUseTimeAttribute(IDevice device)
            : base(CTRObj.BatterieAutonomiaResidua, device, SupportedMicroOpeParam, SupportedModelParams)
        {
        }

        public static DeviceFieldInfo CreateInfo()
        {
            return new DeviceFieldInfo(typeof(BatteriesRemainingUseTimeAttribute), SupportedMicroOpeParam, SupportedModelParams);
        }

        protected override void OnAcquireValue(object value)
        {
            StrategyResult sr = base.OnAcquireRegisterValue(value as List<CTRPacket>);

            if ((Device.Model.ProtocolVersion & ProtocolVersions.CTR_ANY_V8) != 0)
                this.Value = new CtrBatteriesRemainingUseTimes(sr.MeterInfo.BatteryCharge1, sr.MeterInfo.BatteryCharge2, sr.MeterInfo.BatteryCharge3, sr.MeterInfo.BatteryCharge4);
            else
                this.Value = new CtrBatteriesRemainingUseTimes(sr.MeterInfo.BatteryCharge3, sr.MeterInfo.BatteryCharge4);
        }

        protected override void OnAcknowledgeReading(IDeviceValues valuesForReading)
        {
            Action<IDeviceValue<BatteryInfo>, EstimatedSeconds> manageBattery = (deviceValue, seconds) =>
            {
                if (seconds != null)
                    deviceValue.SetValue(new BatteryInfo(seconds), ValueException);
                else
                    deviceValue.Invalidate();
            };

            if ((Device.Model.ProtocolVersion & ProtocolVersions.CTR_ANY_V8) != 0)
            {
                valuesForReading.Battery0.Invalidate();
                valuesForReading.Battery1.Invalidate();
                manageBattery(valuesForReading.BatteryM1, Value.M1);
                manageBattery(valuesForReading.BatteryM2, Value.M2);
                manageBattery(valuesForReading.BatteryM3, Value.M3);
                manageBattery(valuesForReading.BatteryM4, Value.M4);
            }
            else
            {
                manageBattery(valuesForReading.Battery0, Value.M1);
                manageBattery(valuesForReading.Battery1, Value.M2);
                valuesForReading.BatteryM1.Invalidate();
                valuesForReading.BatteryM2.Invalidate();
                valuesForReading.BatteryM3.Invalidate();
                valuesForReading.BatteryM4.Invalidate();
            }
        }

        protected override void InvalidateReading(ValueExceptionBase exInvalidate, IDeviceValues valuesForReading)
        {
            valuesForReading.Battery0.Invalidate(exInvalidate);
            valuesForReading.Battery1.Invalidate(exInvalidate);
            valuesForReading.BatteryM1.Invalidate(exInvalidate);
            valuesForReading.BatteryM2.Invalidate(exInvalidate);
            valuesForReading.BatteryM3.Invalidate(exInvalidate);
            valuesForReading.BatteryM4.Invalidate(exInvalidate);
        }

        protected override string BuildDescriptiveValue(IDeviceValues values)
        {
            return null;
        }

        public override CtrBatteriesRemainingUseTimes Value { get; protected set; }
    }
}