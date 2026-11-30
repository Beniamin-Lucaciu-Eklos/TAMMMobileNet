using RETIAMM.Contracts.Devices;
using RETIAMM.Contracts.Devices.Enigma;
using RETIAMM.Comm.Enigma.Extensions;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using RETIAMM.Comm.Enigma.Types.DroneKompact;
using RETIAMM.Common.Extensions;

namespace RETIAMM.Comm.Enigma.Attributes.DroneKompact
{
    public class SettingsModeAndPowerModeAttribute : EnigmaFieldBase<SettingsModeAndPowerModeStructure>
    {
        protected static readonly MicroOperationParam SupportedMicroOpeParam = MicroOperationParam.Unassigned;
        protected static readonly ModelParam[] SupportedModelParams = new ModelParam[] { /*ModelParam.ENIGMA_DRONE_KOMPACT*/ };

        public SettingsModeAndPowerModeAttribute()
            : this(null)
        {
        }

        public SettingsModeAndPowerModeAttribute(IDevice device)
            : base(0x96, DeviceFieldWriteMode.Program, device, SupportedMicroOpeParam, SupportedModelParams)
        {
            Value = new SettingsModeAndPowerModeStructure();
        }

        public static DeviceFieldInfo CreateInfo()
        {
            return new DeviceFieldInfo(typeof(SettingsModeAndPowerModeAttribute), SupportedMicroOpeParam, SupportedModelParams);
        }

        protected override void OnAcknowledgeReading(IDeviceValues valuesForReading)
        {
            var enigmaValues = valuesForReading.Enigma;

            //EX999DK Actually not implemented for DK
            //DoSafe(() => enigmaValues.DeviceWorkingModeValue.SetValue((EnigmaDeviceWorkingModeValues)Value.QDeviceWorkingMode.Value),
            //    ex => enigmaValues.DeviceWorkingModeValue.Invalidate(ex));

            //EX999DK Actually not implemented for DK
            //DoSafe(() => enigmaValues.PowerSupplyModeValue.SetValue((EnigmaPowerSupplyModeValues)Value.QDevicePowerSupplyMode.Value),
            //    ex => enigmaValues.PowerSupplyModeValue.Invalidate(ex));
        }

        public override void SetValue(IDeviceValues valuesForReading, IDeviceValues valuesForWriting)
        {
            var enigmaForReading = valuesForReading.Enigma;
            var enigmaForWriting = valuesForWriting.Enigma;

            //EX999DK Actually not implemented for DK
            //if (enigmaForWriting.DeviceWorkingModeValue.Value != enigmaForReading.DeviceWorkingModeValue.Value)
            //    Value.QDeviceWorkingMode.Value = ConvertDeviceWorkingModeValueToByte(enigmaForWriting.DeviceWorkingModeValue.Value);

            //EX999DK Actually not implemented for DK
            //if (enigmaForWriting.PowerSupplyModeValue.Value != enigmaForReading.PowerSupplyModeValue.Value)
            //    Value.QDevicePowerSupplyMode.Value = ConvertPowerSupplyModeValueToByte(enigmaForWriting.PowerSupplyModeValue.Value);

            SetValue(Value);
        }

        private byte ConvertDeviceWorkingModeValueToByte(EnigmaDeviceWorkingModeValues value)
        {
            switch (value)
            {
                case EnigmaDeviceWorkingModeValues.Realtime:
                    return 1;
                case EnigmaDeviceWorkingModeValues.Normal:
                default:
                    return 0;
            }
        }

        private byte ConvertPowerSupplyModeValueToByte(EnigmaPowerSupplyModeValues value)
        {
            switch (value)
            {
                case EnigmaPowerSupplyModeValues.ExternalPowerSupply:
                    return 1;
                case EnigmaPowerSupplyModeValues.Battery:
                default:
                    return 0;
            }
        }

        protected override void OnAcknowledgeWriting(IDeviceValues valuesForReading, IDeviceValues valuesForWriting)
        {
            var enigmaForReading = valuesForReading.Enigma;
            var enigmaForWriting = valuesForWriting.Enigma;

            //EX999DK Actually not implemented for DK
            //if (Value.QDeviceWorkingMode.IsValueTouched())
            //    enigmaForReading.DeviceWorkingModeValue.SetValue(enigmaForWriting.DeviceWorkingModeValue.Value, enigmaForWriting.DeviceWorkingModeValue.ValueException);

            //EX999DK Actually not implemented for DK
            //if (Value.QDevicePowerSupplyMode.IsValueTouched())
            //    enigmaForReading.PowerSupplyModeValue.SetValue(enigmaForWriting.PowerSupplyModeValue.Value, enigmaForWriting.PowerSupplyModeValue.ValueException);
        }

        public override SettingsModeAndPowerModeStructure Value { get; protected set; }
    }
}
