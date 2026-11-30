using RETIAMM.Comm.Dlms.Types.NBioT;
using RETIAMM.Contracts;
using RETIAMM.Contracts.Devices;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace RETIAMM.Comm.Dlms.Attributes.UniTSSamgas.Communication
{
    public class PLMNForNBioTUniTSSamgasGen2Attribute : DLMSAttribute<DLMSPlmnInfoFiorentiniGen2>
    {
        protected static readonly MicroOperationParam SupportedMicroOpeParam = MicroOperationParam.PLMN;
        protected static readonly ModelParam[] SupportedModelParams = new ModelParam[] { ModelParam.PLMN_SAMGAS_GEN2 };

        public PLMNForNBioTUniTSSamgasGen2Attribute(IDevice device)
            : base(new byte[] { 0, 0, 94, 39, 58, 255 }, 1, 2, device, SupportedMicroOpeParam, SupportedModelParams)
        {
        }

        public static DeviceFieldInfo CreateInfo()
        {
            return new DeviceFieldInfo(typeof(PLMNForNBioTUniTSSamgasGen2Attribute), SupportedMicroOpeParam, SupportedModelParams);
        }

        public override TSM.DLMS.TypedValue TypedValue { get { return Value.ToDLMSStructure(); } }

        protected override void OnAcquireValue(object value)
        {
            Value = DLMSPlmnInfoFiorentiniGen2.FromRawValue(value);
        }

        public override void SetValue(IDeviceValues valuesForReading, IDeviceValues valuesForWriting)
        {
            var newValue = DLMSPlmnInfoFiorentiniGen2.ToNewRawValue(Convert.ToUInt32(valuesForWriting.PLMN.Value));
            SetValue(newValue);
        }

        protected override void OnAcknowledgeReading(IDeviceValues valuesForReading)
        {
            ValueExceptionBase PlmnQualityException = null;
            string dbmDescription = null;

            if (Value != null)
            {
                PlmnQualityException = ValueException ?? Value.PlmnQualityException;

                dbmDescription = PlmnQualityException == null ? Value.GetPlmnQualityDescription() : null;
                valuesForReading.PLMN.SetValue(Value.Plmn.ToString(), ValueException);
            }
            else
                valuesForReading.PLMN.SetValue(null, null);

        }

        protected override void OnAcknowledgeWriting(IDeviceValues valuesForReading, IDeviceValues valuesForWriting)
        {
            valuesForReading.PLMN.SetValue(valuesForWriting.PLMN.Value, valuesForWriting.PLMN.ValueException);
        }

        protected override void InvalidateReading(ValueExceptionBase exInvalidate, IDeviceValues valuesForReading)
        {
            valuesForReading.PLMN.Invalidate(exInvalidate);
        }

        protected override string BuildDescriptiveValue(IDeviceValues values)
        {
            return values.PLMN.Value;
        }

        public override DLMSPlmnInfoFiorentiniGen2 Value { get; protected set; }

        public override bool IsValid { get { return ValueException == null && Value != null; } }

    }
}

