using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using RETIAMM.Common.Extensions;
using RETIAMM.Contracts.Devices;
using RETIAMM.Contracts;
using RETIAMM.Comm.Dlms.Types.General;
using System.Globalization;
using RETIAMM.Common;
using TSM;

namespace RETIAMM.Comm.Dlms.Attributes.LLSCP.Janz.Communication
{
    public class GPRSParametersForJanzAttribute : DLMSAttribute<DLMSJanzGPRSParameters>
    {
        protected static readonly MicroOperationParam SupportedMicroOpeParam = MicroOperationParam.SAC_IP;
        protected static readonly ModelParam[] SupportedModelParams = new ModelParam[] { ModelParam.SAC_IP,
                                                                                            ModelParam.GSM_SIGNAL_DBM };

        public GPRSParametersForJanzAttribute(IDevice device)
            : base(new byte[] { 0, 0, 128, 30, 21, 255 }, 1, 2, device, SupportedMicroOpeParam, SupportedModelParams)
        {
        }

        public static DeviceFieldInfo CreateInfo()
        {
            return new DeviceFieldInfo(typeof(GPRSParametersForJanzAttribute), SupportedMicroOpeParam, SupportedModelParams);
        }

        protected override void OnAcquireValue(object value)
        {
            Value = DLMSJanzGPRSParameters.FromRawValue(value);
        }

        public override void SetValue(IDeviceValues valuesForReading, IDeviceValues valuesForWriting)
        {
            if (!valuesForReading.Janz.RawGRPSParameters.IsValid)
                throw new UnableToWriteDeviceWhenNotCorrectlyReadException();

            var newValue = DLMSJanzGPRSParameters.FromRawValue(valuesForReading.Janz.RawGRPSParameters.Value);

            if (valuesForWriting.IPAddress.IsValid)
                newValue.IPAddress = valuesForWriting.IPAddress.Value;

            if (valuesForWriting.Port.IsValid)
                newValue.Port = Convert.ToUInt16(valuesForWriting.Port.Value, CultureInfo.InvariantCulture);

            SetValue(newValue);
        }

        public override DLMS.TypedValue TypedValue { get { return Value.ToDLMSStructure(); } }

        protected override void OnAcknowledgeReading(IDeviceValues valuesForReading)
        {
            var janzForReading = valuesForReading.Janz;

            janzForReading.RawGRPSParameters.SetValue(Value.ToRawValue(), ValueException);

            valuesForReading.IPAddress.SetValue(Value.IPAddress, ValueException);
            valuesForReading.Port.SetValue(Value.Port.ToString(CultureInfo.InvariantCulture), ValueException);
            valuesForReading.ModemNetworkStatus.SetValue(Value.ModemNetworkStatus, ValueException);

            ValueExceptionBase SignalQualityException = ValueException ?? Value.CellInfo.SignalQualityException;
            string dbmDescription = SignalQualityException == null ? Value.CellInfo.GetSignalQualityDbmDescription() : null;
            valuesForReading.PP3CellInfo.SetValue(dbmDescription, SignalQualityException);
        }

        protected override void OnAcknowledgeWriting(IDeviceValues valuesForReading, IDeviceValues valuesForWriting)
        {
            valuesForReading.Janz.RawGRPSParameters.SetValue(valuesForWriting.Janz.RawGRPSParameters.Value, valuesForWriting.Janz.RawGRPSParameters.ValueException);

            valuesForReading.IPAddress.SetValue(valuesForWriting.IPAddress.Value, valuesForWriting.IPAddress.ValueException);
            valuesForReading.Port.SetValue(valuesForWriting.Port.Value, valuesForWriting.Port.ValueException);
        }

        protected override void InvalidateReading(ValueExceptionBase exInvalidate, IDeviceValues valuesForReading)
        {
            valuesForReading.Janz.RawGRPSParameters.Invalidate(exInvalidate);

            valuesForReading.IPAddress.Invalidate(exInvalidate);
            valuesForReading.Port.Invalidate(exInvalidate);
            valuesForReading.ModemNetworkStatus.Invalidate(exInvalidate);
            valuesForReading.PP3CellInfo.Invalidate(exInvalidate);
        }

        public override DLMSJanzGPRSParameters Value { get; protected set; }
    }
}