using RETIAMM.Comm.Dlms.Types.General;
using RETIAMM.Contracts;
using RETIAMM.Contracts.Devices;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace RETIAMM.Comm.Dlms.Attributes.UniTS.General
{
    public class PM1AffiliationParamsForUniTSAttribute : DLMSAttribute<DLMSPM1AffiliationParams>
    {
        protected static readonly MicroOperationParam SupportedMicroOpeParam = MicroOperationParam.PM1_AFFILIATION_PARAMS;
        protected static readonly ModelParam[] SupportedModelParams = new ModelParam[] { ModelParam.PM1_AFFILIATION_PARAMS };

        public PM1AffiliationParamsForUniTSAttribute(IDevice device)
            : base(new byte[] { 0, 0, 94, 39, 19, 255 }, 1, 2, device, SupportedMicroOpeParam, SupportedModelParams)
        {
        }

        public static DeviceFieldInfo CreateInfo()
        {
            return new DeviceFieldInfo(typeof(PM1AffiliationParamsForUniTSAttribute), SupportedMicroOpeParam, SupportedModelParams);
        }

        public override TSM.DLMS.TypedValue TypedValue
        {
            get
            {
                return TSM.DLMS.TypedValue.CreateStruct(
                                                    TSM.DLMS.TypedValue.CreateSimple(Value.MaxDurationMinutes),
                                                    TSM.DLMS.TypedValue.CreateSimple(Value.InterPacketDelay),
                                                    TSM.DLMS.TypedValue.CreateSimple(Value.RFChannel)
                                                    );
            }
        }

        protected override void OnAcquireValue(object value)
        {
            DLMSPM1AffiliationParams affiliationParams = new DLMSPM1AffiliationParams();

            object[] apStructure = (object[])value;
            affiliationParams.MaxDurationMinutes = (byte)apStructure[0];
            affiliationParams.InterPacketDelay = (byte)apStructure[1];
            affiliationParams.RFChannel = (ushort)apStructure[2];

            this.Value = affiliationParams;
        }

        protected override void OnAcknowledgeReading(IDeviceValues valuesForReading)
        {
            valuesForReading.MaxDurationMinutes.SetValue(Value.MaxDurationMinutes, ValueException);
            valuesForReading.InterPacketDelay.SetValue(Value.InterPacketDelay, ValueException);
        }

        public override void SetValue(IDeviceValues valuesForReading, IDeviceValues valuesForWriting)
        {
            //Riscrivo i valori letti tranne per il canale che prendo quello del Ph. ch. plan
            DLMSPM1AffiliationParams affiliationSettings = new DLMSPM1AffiliationParams();
            affiliationSettings.MaxDurationMinutes = valuesForReading.MaxDurationMinutes.IsValid && valuesForReading.MaxDurationMinutes.Value>0 ? valuesForReading.MaxDurationMinutes.Value : (byte)30;
            affiliationSettings.InterPacketDelay = valuesForReading.InterPacketDelay.IsValid && valuesForReading.InterPacketDelay.Value>0 ? valuesForReading.InterPacketDelay.Value : (byte)5;
            affiliationSettings.RFChannel = valuesForWriting.PhysicalChannelInformationPlan.IsValid?(ushort)valuesForWriting.PhysicalChannelInformationPlan.Value.Content : (ushort)valuesForReading.PhysicalChannelInformationPlan.Value.Content;
            SetValue(affiliationSettings);
        }

        protected override void OnAcknowledgeWriting(IDeviceValues valuesForReading, IDeviceValues valuesForWriting)
        {
            valuesForReading.MaxDurationMinutes.SetValue(Value.MaxDurationMinutes, valuesForWriting.PhysicalChannelInformationPlan.ValueException);
            valuesForReading.InterPacketDelay.SetValue(Value.InterPacketDelay, valuesForWriting.PhysicalChannelInformationPlan.ValueException);
        }

        protected override void InvalidateReading(ValueExceptionBase exInvalidate, IDeviceValues valuesForReading)
        {
            valuesForReading.MaxDurationMinutes.Invalidate(exInvalidate);
            valuesForReading.InterPacketDelay.Invalidate(exInvalidate);
        }

        protected override string BuildDescriptiveValue(IDeviceValues values)
        {
            return string.Format("MaxDurationMinutes:{0},InterPacketDelay:{1}", values.MaxDurationMinutes, values.InterPacketDelay);
        }

        public override DLMSPM1AffiliationParams Value { get; protected set; }

        public override bool IsValid { get { return ValueException == null && Value != null; } }
    }
}