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
    public class PhysicalChannelInformationPlan5ForUniTSGatewayTiesseAttribute : DLMSAttribute<PhysicalChannelInformationPlan>
    {
        protected static readonly MicroOperationParam SupportedMicroOpeParam = MicroOperationParam.PM1_CHANNEL_PLAN_1A;
        protected static readonly ModelParam[] SupportedModelParams = new ModelParam[] { ModelParam.PM1_CHANNEL_PLAN_5_TIESSE_GATEWAY };

        public PhysicalChannelInformationPlan5ForUniTSGatewayTiesseAttribute(IDevice device)
            : base(new byte[] { 0, 4, 94, 39, 15, 255 }, 1, 2, device, SupportedMicroOpeParam, SupportedModelParams)
        {
            Value = new PhysicalChannelInformationPlan();
        }

        public static DeviceFieldInfo CreateInfo()
        {
            return new DeviceFieldInfo(typeof(PhysicalChannelInformationPlan5ForUniTSGatewayTiesseAttribute), SupportedMicroOpeParam, SupportedModelParams);
        }

        public override TSM.DLMS.TypedValue TypedValue { get { return TSM.DLMS.TypedValue.CreateSimple((ushort)this.Value.Content); } }

        protected override void OnAcquireValue(object value)
        {
            Value.Content = (PhysicalChannelInformationPlanFlags)value;
        }

        public override PhysicalChannelInformationPlan Value { get; protected set; }

        public override void SetValue(IDeviceValues valuesForReading, IDeviceValues valuesForWriting)
        {
            SetValue(new PhysicalChannelInformationPlan(valuesForWriting.PhysicalChannelInformationPlan5.Value.Content));
        }

        protected override void OnAcknowledgeReading(IDeviceValues valuesForReading)
        {
            valuesForReading.PhysicalChannelInformationPlan5.SetValue(new PhysicalChannelInformationPlan(Value.Content), ValueException);
        }

        protected override void OnAcknowledgeWriting(IDeviceValues valuesForReading, IDeviceValues valuesForWriting)
        {
            valuesForReading.PhysicalChannelInformationPlan5.SetValue(valuesForWriting.PhysicalChannelInformationPlan5.Value, valuesForWriting.PhysicalChannelInformationPlan5.ValueException);
        }

        protected override void InvalidateReading(ValueExceptionBase exInvalidate, IDeviceValues valuesForReading)
        {
            valuesForReading.PhysicalChannelInformationPlan5.Invalidate(exInvalidate);
        }

        public string ComputeDescriptiveValue(IDeviceValues values)
        {
            PhysicalChannelInformationPlan plan = values.PhysicalChannelInformationPlan5.Value;
            return ComputeDescriptiveValue(plan);
        }

        protected string ComputeDescriptiveValue(PhysicalChannelInformationPlan plan)
        {
            return plan != null ? plan.ComputeDescriptiveValue() : null;
        }

        public override bool IsValid { get { return ValueException == null && Value != null; } }
    }
}