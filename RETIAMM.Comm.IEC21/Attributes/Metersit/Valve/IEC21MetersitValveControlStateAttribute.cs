using RETIAMM.Contracts;
using RETIAMM.Contracts.Devices;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using CommResources = RETIAMM.Resources.Comm.ResourcesHelper;
using RETIAMM.Common.Extensions;
using RETIAMM.Comm.IEC21.Helpers;

namespace RETIAMM.Comm.IEC21.Attributes.Metersit.Valve
{
    public class IEC21MetersitValveControlStateAttribute : IEC21DeviceField<ValveControlStateValues>
    {
        protected static readonly ModelParam[] SupportedModelParams = new ModelParam[] { ModelParam.VALVE_REMOTE_CONTROL };

        public IEC21MetersitValveControlStateAttribute(IDevice device)
            : base(3000, device, SupportedModelParams)
        {
        }

        public static DeviceFieldInfo CreateInfo()
        {
            return new DeviceFieldInfo(typeof(IEC21MetersitValveControlStateAttribute), SupportedModelParams);
        }

        protected override void OnAcquireValue(string[] value)
        {
            int iValue = value[0].TryParseAsInt() ?? 0;
            switch (iValue)
            {
                case 1:
                    Value = ValveControlStateValues.Connected;
                    break;

                case 2:
                    Value = ValveControlStateValues.ReadyForReconnection;
                    break;

                default:
                    Value = ValveControlStateValues.Disconnected;
                    break;
            }
        }

        protected override void OnAcknowledgeReading(IDeviceValues valuesForReading)
        {
            valuesForReading.ValveControlState.SetValue(Value, ValueException);
        }

        protected override void InvalidateReading(ValueExceptionBase exInvalidate, IDeviceValues valuesForReading)
        {
            valuesForReading.ValveControlState.Invalidate(exInvalidate);
        }

        protected override string BuildDescriptiveValue(IDeviceValues values)
        {
            return CommResources.GetLocalizedDBDescription(values.ValveControlState.Value);
        }

        public override ValveControlStateValues Value { get; protected set; }
    }
}