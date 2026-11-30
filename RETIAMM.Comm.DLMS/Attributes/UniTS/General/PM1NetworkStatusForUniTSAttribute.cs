using RETIAMM.Contracts.Devices;
using RETIAMM.Common.Extensions;
using CommResources = RETIAMM.Resources.Comm.ResourcesHelper;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using TSM;

namespace RETIAMM.Comm.Dlms.Attributes.UniTS.General
{
    public class PM1NetworkStatusForUniTSAttribute : DLMSAttribute<UniTSPM1NetworkStatusModeFlags>
    {
        protected static readonly MicroOperationParam SupportedMicroOpeParam = MicroOperationParam.RADIO_MODULE;
        protected static readonly ModelParam[] SupportedModelParams = new ModelParam[] { ModelParam.RADIO_MODULE };

        public PM1NetworkStatusForUniTSAttribute(IDevice device)
            : base(new byte[] { 0, 0, 96, 5, 4, 255 }, 1, 2, device, SupportedMicroOpeParam, SupportedModelParams)
        {
            Value = new UniTSPM1NetworkStatusModeFlags();
        }

        public static DeviceFieldInfo CreateInfo()
        {
            return new DeviceFieldInfo(typeof(PM1NetworkStatusForUniTSAttribute), SupportedMicroOpeParam, SupportedModelParams);
        }

        public override TSM.DLMS.TypedValue TypedValue
        {
            get
            {
                byte content = 0;
                content |= (byte)(Value.GetFlag(DLMSPM1NetworkStatusMode.RFMode) ? 1 << 0 : 0);
                content |= (byte)(Value.GetFlag(DLMSPM1NetworkStatusMode.TransmissioneMassimaPotenza) ? 1 << 1 : 0);
                content |= (byte)(Value.GetFlag(DLMSPM1NetworkStatusMode.TransmissioneMinimaPotenza) ? 1 << 2 : 0);
                content |= (byte)(Value.GetFlag(DLMSPM1NetworkStatusMode.Orfano) ? 1 << 3 : 0);
                content |= (byte)(Value.GetFlag(DLMSPM1NetworkStatusMode.InAffilazione) ? 1 << 4 : 0);

                return TSM.DLMS.TypedValue.CreateEnum(content);
            }
        }

        protected override void OnAcquireValue(object value)
        {
            if (value.GetType() == typeof(uint))//EX99: it seems to be a firmware bug of version 1.18 (mismatch type: uint instead of byte)
                ParseRawValue(Convert.ToByte(value), this.Value);
            else
                ParseRawValue((byte)value, this.Value);
        }

        public static void ParseRawValue(byte rawValue, UniTSPM1NetworkStatusModeFlags outFlags)
        {
            outFlags.SetFlag(DLMSPM1NetworkStatusMode.RFMode, (rawValue & (1 << 0)) != 0);
            outFlags.SetFlag(DLMSPM1NetworkStatusMode.TransmissioneMassimaPotenza, (rawValue & (1 << 1)) != 0);
            outFlags.SetFlag(DLMSPM1NetworkStatusMode.TransmissioneMinimaPotenza, (rawValue & (1 << 2)) != 0);
            outFlags.SetFlag(DLMSPM1NetworkStatusMode.Orfano, (rawValue & (1 << 3)) != 0);
            outFlags.SetFlag(DLMSPM1NetworkStatusMode.InAffilazione, (rawValue & (1 << 4)) != 0);
            outFlags.SetFlag(DLMSPM1NetworkStatusMode.Riservato1, (rawValue & (1 << 5)) != 0);
            outFlags.SetFlag(DLMSPM1NetworkStatusMode.Riservato2, (rawValue & (1 << 6)) != 0);
            outFlags.SetFlag(DLMSPM1NetworkStatusMode.Riservato3, (rawValue & (1 << 7)) != 0);
        }

        protected override void OnAcknowledgeReading(IDeviceValues valuesForReading)
        {
            valuesForReading.PM1NetworkStatus.SetValue(Value, ValueException);
        }

        protected override string BuildDescriptiveValue(IDeviceValues values)
        {
            return CommResources.GetPM1RFModeDescription(values.PM1NetworkStatus.Value.With(x => x.GetFlag(DLMSPM1NetworkStatusMode.RFMode)));
        }

        public override UniTSPM1NetworkStatusModeFlags Value { get; protected set; }
    }
}