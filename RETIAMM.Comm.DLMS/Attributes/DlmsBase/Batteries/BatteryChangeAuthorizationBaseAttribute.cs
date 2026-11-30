using RETIAMM.Comm.Dlms.Types.General;
using RETIAMM.Contracts.Devices;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using TSM;

namespace RETIAMM.Comm.Dlms.Attributes.DlmsBase.Batteries
{
    public abstract class BatteryChangeAuthorizationBaseAttribute : DLMSAttribute<DLMSBatteryChangeAuthorization>
    {
        protected static readonly MicroOperationParam SupportedMicroOpeParam = MicroOperationParam.Unassigned;
        protected static readonly ModelParam[] SupportedModelParams = new ModelParam[] { ModelParam.BATTERY_CHANGE };
        private const byte Battery0AuthFlag = 1;
        private const byte Battery1AuthFlag = 2;

        public BatteryChangeAuthorizationBaseAttribute(IDevice device)
            : base(new byte[] { 0, 0, 94, 39, 14, 255 }, 3, 2, device, SupportedMicroOpeParam, SupportedModelParams)
        {
        }

        protected override void OnAcquireValue(object value)
        {
            object[] values = (object[])value;

            Value = new DLMSBatteryChangeAuthorization();
            Value.AuthorizationFlags = (byte)values[0];
            Value.Duration = (ushort)values[1];
        }

        public override void SetValue(IDeviceValues valuesForReading, IDeviceValues valuesForWriting)
        {
            DLMSBatteryChangeAuthorization newValue = new DLMSBatteryChangeAuthorization();

            BatteryChangeSettings settingsToWrite = valuesForWriting.BatteryChangeSettings.Value;

            if (settingsToWrite.ContainsKey(Contracts.Devices.Batteries.First) && settingsToWrite[Contracts.Devices.Batteries.First].Authorization)
                newValue.AuthorizationFlags += Battery0AuthFlag;

            if (settingsToWrite.ContainsKey(Contracts.Devices.Batteries.Second) && settingsToWrite[Contracts.Devices.Batteries.Second].Authorization)
                newValue.AuthorizationFlags += Battery1AuthFlag;

            newValue.Duration = settingsToWrite.OperationDurationTotalMinutes;

            SetValue(newValue);
        }

        public override abstract DLMS.TypedValue TypedValue { get; }

        public override DLMSBatteryChangeAuthorization Value { get; protected set; }
    }
}