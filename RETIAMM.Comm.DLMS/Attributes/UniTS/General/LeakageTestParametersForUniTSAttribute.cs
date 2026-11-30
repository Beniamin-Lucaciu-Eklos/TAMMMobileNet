using RETIAMM.Comm.Dlms.Types.General;
using RETIAMM.Contracts;
using RETIAMM.Contracts.Devices;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using TSM;

namespace RETIAMM.Comm.Dlms.Attributes.UniTS.General
{
    public class LeakageTestParametersForUniTSAttribute : DLMSAttribute<DLMSLeakageTestParameters>
    {
        protected static readonly MicroOperationParam SupportedMicroOpeParam = MicroOperationParam.Unassigned;
        protected static readonly ModelParam[] SupportedModelParams = new ModelParam[] { ModelParam.LEAKAGE_TEST_DURATION_RW_FLOW_RW };

        public LeakageTestParametersForUniTSAttribute(IDevice device)
            : this(device, SupportedMicroOpeParam, SupportedModelParams)
        {           
        }

        public LeakageTestParametersForUniTSAttribute(IDevice device, MicroOperationParam SupportedMicroOpeParam, params ModelParam[] SupportedModelParams)
            : base(new byte[] { 0, 0, 94, 39, 26, 255 }, 1, 2, device, SupportedMicroOpeParam, SupportedModelParams)
        {
            Value = new DLMSLeakageTestParameters();
        }

        public static DeviceFieldInfo CreateInfo()
        {
            return new DeviceFieldInfo(typeof(LeakageTestParametersForUniTSAttribute), SupportedMicroOpeParam, SupportedModelParams);
        }

        public override TSM.DLMS.TypedValue TypedValue
        {
            get
            {
                return TSM.DLMS.TypedValue.CreateStruct(TSM.DLMS.TypedValue.CreateSimple(Value.TestDuration),
                                                    TSM.DLMS.TypedValue.CreateSimple(Value.GasFlow)
                                                    );
            }
        }

        protected override void OnAcquireValue(object value)
        {
            object[] apStructure = (object[])value;
            Value.TestDuration = (ushort)apStructure[0];
            Value.GasFlow = (ushort)apStructure[1];
        }

        public override void SetValue(IDeviceValues valuesForReading, IDeviceValues valuesForWriting)
        {
            DLMSLeakageTestParameters leakageTestParameters = new DLMSLeakageTestParameters();
            leakageTestParameters.TestDuration = valuesForWriting.LeakageTestDuration.Value != null && valuesForWriting.LeakageTestDuration.Value.HasValue ? (ushort)valuesForWriting.LeakageTestDuration.Value.Value : (ushort)0;
            leakageTestParameters.GasFlow = valuesForWriting.LeakageGasFlow.Value != null && valuesForWriting.LeakageGasFlow.Value.HasValue ? (ushort)valuesForWriting.LeakageGasFlow.Value.Value : (ushort)0;

            SetValue(leakageTestParameters);
        }

        protected override void OnAcknowledgeReading(IDeviceValues valuesForReading)
        {
            valuesForReading.LeakageTestDuration.SetValue(Value.TestDuration, ValueException);
            valuesForReading.LeakageGasFlow.SetValue(Value.GasFlow, ValueException);
        }

        protected override void OnAcknowledgeWriting(IDeviceValues valuesForReading, IDeviceValues valuesForWriting)
        {
            valuesForReading.LeakageTestDuration.SetValue(valuesForWriting.LeakageTestDuration.Value, valuesForWriting.LeakageTestDuration.ValueException);
            valuesForReading.LeakageGasFlow.SetValue(valuesForWriting.LeakageGasFlow.Value, valuesForWriting.LeakageGasFlow.ValueException);
        }

        protected override void InvalidateReading(ValueExceptionBase exInvalidate, IDeviceValues valuesForReading)
        {
            valuesForReading.LeakageTestDuration.Invalidate(exInvalidate);
            valuesForReading.LeakageGasFlow.Invalidate(exInvalidate);
        }

        public override DLMSLeakageTestParameters Value { get; protected set; }

        public override bool IsValid { get { return ValueException == null && Value != null; } }
    }
}
