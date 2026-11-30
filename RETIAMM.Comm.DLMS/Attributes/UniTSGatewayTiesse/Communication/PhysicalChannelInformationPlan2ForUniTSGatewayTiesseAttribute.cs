using RETIAMM.Contracts;
using RETIAMM.Contracts.Devices;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using TSM;
using RETIAMM.Comm.Dlms.Attributes.UniTS.General;

namespace RETIAMM.Comm.Dlms.Attributes.UniTSGatewayTiesse.Communication
{
    public class PhysicalChannelInformationPlan2ForUniTSGatewayTiesseAttribute : DLMSAttribute<PhysicalChannelInformationPlan>
    {
        protected static readonly MicroOperationParam SupportedMicroOpeParam = MicroOperationParam.PM1_CHANNEL_PLAN_1A;
        protected static readonly ModelParam[] SupportedModelParams = new ModelParam[] { ModelParam.PM1_CHANNEL_PLAN_2_TIESSE_GATEWAY };

        public PhysicalChannelInformationPlan2ForUniTSGatewayTiesseAttribute(IDevice device)
            : base(new byte[] { 0, 1, 94, 39, 15, 255 }, 1, 2, device, SupportedMicroOpeParam, SupportedModelParams)
        {
            Value = new PhysicalChannelInformationPlan();
        }

        public static DeviceFieldInfo CreateInfo()
        {
            return new DeviceFieldInfo(typeof(PhysicalChannelInformationPlan2ForUniTSGatewayTiesseAttribute), SupportedMicroOpeParam, SupportedModelParams);
        }

        public override TSM.DLMS.TypedValue TypedValue { get { return TSM.DLMS.TypedValue.CreateSimple((ushort)this.Value.Content); } }

        protected override void OnAcquireValue(object value)
        {
            Value.Content = (PhysicalChannelInformationPlanFlags)value;
        }

        public override PhysicalChannelInformationPlan Value { get; protected set; }

        public override void SetValue(IDeviceValues valuesForReading, IDeviceValues valuesForWriting)
        {
            SetValue(new PhysicalChannelInformationPlan(valuesForWriting.PhysicalChannelInformationPlan2.Value.Content));
        }

        protected override void OnAcknowledgeReading(IDeviceValues valuesForReading)
        {
            valuesForReading.PhysicalChannelInformationPlan2.SetValue(new PhysicalChannelInformationPlan(Value.Content), ValueException);
        }

        protected override void OnAcknowledgeWriting(IDeviceValues valuesForReading, IDeviceValues valuesForWriting)
        {
            valuesForReading.PhysicalChannelInformationPlan2.SetValue(valuesForWriting.PhysicalChannelInformationPlan2.Value, valuesForWriting.PhysicalChannelInformationPlan2.ValueException);
        }

        protected override void InvalidateReading(ValueExceptionBase exInvalidate, IDeviceValues valuesForReading)
        {
            valuesForReading.PhysicalChannelInformationPlan2.Invalidate(exInvalidate);
        }

        public string ComputeDescriptiveValue(IDeviceValues values)
        {
            PhysicalChannelInformationPlan plan = values.PhysicalChannelInformationPlan2.Value;
            return ComputeDescriptiveValue(plan);
        }

        protected string ComputeDescriptiveValue(PhysicalChannelInformationPlan plan)
        {
            return plan != null ? plan.ComputeDescriptiveValue() : null;
        }

        public override bool IsValid { get { return ValueException == null && Value != null; } }
    }
}