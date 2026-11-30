using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using RETIAMM.Contracts.Devices;
using RETIAMM.Comm.Dlms.Types.General;
using RETIAMM.Contracts;
using System.Collections;

namespace RETIAMM.Comm.Dlms.Attributes.LLSCP.ItronCommon.Valve
{
    public class ValveConfigurationAdditionalSettingsForItronAttribute : DLMSAttribute<BitArray>
    {
        protected static readonly MicroOperationParam SupportedMicroOpeParam = MicroOperationParam.Unassigned;
        protected static readonly ModelParam[] SupportedModelParams = new ModelParam[] { ModelParam.VALVE_CONFIGURATION_ADDITIONAL_SETTINGS_ITRON };

        public ValveConfigurationAdditionalSettingsForItronAttribute(IDevice device)
            : base(new byte[] { 0, 0, 96, 4, 1, 255 }, 1, 2, device, SupportedMicroOpeParam, SupportedModelParams)
        {
            Value = new BitArray(8);
        }

        public static DeviceFieldInfo CreateInfo()
        {
            return new DeviceFieldInfo(typeof(ValveConfigurationAdditionalSettingsForItronAttribute), SupportedMicroOpeParam, SupportedModelParams);
        }

        public override TSM.DLMS.TypedValue TypedValue { get { return TSM.DLMS.TypedValue.CreateBitString(Value); } }

        protected override void OnAcquireValue(object value)
        {
            Value = (BitArray)value;
        }

        public override void SetValue(IDeviceValues valuesForReading, IDeviceValues valuesForWriting)
        {
            BitArray ba = new BitArray(8);
            ba.Set(0, valuesForWriting.ValveMustBeClosedWhenTamperingEvent.Value);
            ba.Set(1, valuesForWriting.ValveMustBeClosedWhenOverflowEvent.Value);
            ba.Set(2, valuesForWriting.ValveMustBeClosedWhenBackflowEvent.Value);
            ba.Set(3, valuesForWriting.ValveMustBeClosedWhenBatteryLowEvent.Value);

            SetValue(ba);            
        }

        protected override void OnAcknowledgeReading(IDeviceValues valuesForReading)
        {
            valuesForReading.ValveMustBeClosedWhenTamperingEvent.SetValue(Value.Get(0), ValueException);
            valuesForReading.ValveMustBeClosedWhenOverflowEvent.SetValue(Value.Get(1), ValueException);
            valuesForReading.ValveMustBeClosedWhenBackflowEvent.SetValue(Value.Get(2), ValueException);
            valuesForReading.ValveMustBeClosedWhenBatteryLowEvent.SetValue(Value.Get(3), ValueException);
        }

        protected override void OnAcknowledgeWriting(IDeviceValues valuesForReading, IDeviceValues valuesForWriting)
        {
            valuesForReading.ValveMustBeClosedWhenTamperingEvent.SetValue(valuesForWriting.ValveMustBeClosedWhenTamperingEvent.Value, valuesForWriting.ValveMustBeClosedWhenTamperingEvent.ValueException);
            valuesForReading.ValveMustBeClosedWhenOverflowEvent.SetValue(valuesForWriting.ValveMustBeClosedWhenOverflowEvent.Value, valuesForWriting.ValveMustBeClosedWhenOverflowEvent.ValueException);
            valuesForReading.ValveMustBeClosedWhenBackflowEvent.SetValue(valuesForWriting.ValveMustBeClosedWhenBackflowEvent.Value, valuesForWriting.ValveMustBeClosedWhenBackflowEvent.ValueException);
            valuesForReading.ValveMustBeClosedWhenBatteryLowEvent.SetValue(valuesForWriting.ValveMustBeClosedWhenBatteryLowEvent.Value, valuesForWriting.ValveMustBeClosedWhenBatteryLowEvent.ValueException);
        }

        protected override void InvalidateReading(ValueExceptionBase exInvalidate, IDeviceValues valuesForReading)
        {
            valuesForReading.ValveMustBeClosedWhenTamperingEvent.Invalidate(exInvalidate);
            valuesForReading.ValveMustBeClosedWhenOverflowEvent.Invalidate(exInvalidate);
            valuesForReading.ValveMustBeClosedWhenBackflowEvent.Invalidate(exInvalidate);
            valuesForReading.ValveMustBeClosedWhenBatteryLowEvent.Invalidate(exInvalidate);
        }

        public override BitArray Value { get; protected set; }
    }
}