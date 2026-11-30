using RETIAMM.Comm.Ctr.HAL.Protocols;
using RETIAMM.Contracts.Devices;
using RETIAMM.Comm.Ctr.HAL.Helpers;
using System.Collections.Generic;
using RETIAMM.Contracts;

namespace RETIAMM.Comm.Ctr.Methods
{
    public class ForceCallToSacMethod : CtrFieldBase<string>
    {
        protected static readonly MicroOperationParam SupportedMicroOpeParam = MicroOperationParam.Unassigned;
        protected static readonly ModelParam[] SupportedModelParams = new ModelParam[] { ModelParam.SAC_COMM_TEST };

        public ForceCallToSacMethod(IDevice device)
            : base(CTRObj.ForceCall, device, SupportedMicroOpeParam, SupportedModelParams)
        {
        }

        public static DeviceFieldInfo CreateInfo()
        {
            return new DeviceFieldInfo(typeof(ForceCallToSacMethod), SupportedMicroOpeParam, SupportedModelParams);
        }

        protected override void OnAcquireValue(object value)
        {
        }

        public override void SetValue(IDeviceValues valuesForReading, IDeviceValues valuesForWriting)
        {
            SetValue(string.Empty);
        }

        protected override void OnAcknowledgeReading(IDeviceValues valuesForReading)
        {
        }

        protected override void OnAcknowledgeWriting(IDeviceValues valuesForReading, IDeviceValues valuesForWriting)
        {
        }

        protected override void InvalidateReading(ValueExceptionBase exInvalidate, IDeviceValues valuesForReading)
        {
        }

        protected override string BuildDescriptiveValue(IDeviceValues values)
        {
            string descriptiveValue = string.Empty; // TODO?;
            return descriptiveValue;
        }

        public override string Value { get; protected set; }

        public override List<CTRPacket> RetrieveExecPacket()
        {
            return PacketBuilder.BuildExecPackets(Device.Model, null, ObjID);
        }

        public override CTRWriteModes WriteMode
        {
            get
            {
                return CTRWriteModes.ExecuteByPreparing;
            }
        }
    }
}