using RETIAMM.Comm.Ctr.HAL.Protocols;
using RETIAMM.Contracts.Devices;
using RETIAMM.Comm.Ctr.HAL.Helpers;
using System.Collections.Generic;

namespace RETIAMM.Comm.Ctr.Methods
{
    public class FSostSensDeviceMethodAttribute : CtrFieldBase<string>
    {
        protected static readonly MicroOperationParam SupportedMicroOpeParam = MicroOperationParam.Unassigned;
        protected static readonly ModelParam[] SupportedModelParams = new ModelParam[] { ModelParam.BATTERY_CHANGE_FIORENTINI_HM };

        public FSostSensDeviceMethodAttribute(IDevice device)
            : base(CTRObj.FiotecFSostSens, device, SupportedMicroOpeParam, SupportedModelParams)
        {
        }

        public static DeviceFieldInfo CreateInfo()
        {
            return new DeviceFieldInfo(typeof(FSostSensDeviceMethodAttribute), SupportedMicroOpeParam, SupportedModelParams);
        }

        protected override void OnAcquireValue(object value)
        {
        }

        public override void SetValue(IDeviceValues valuesForReading, IDeviceValues valuesForWriting)
        {
            SetValue(string.Empty);
        }

        protected override void OnAcknowledgeWriting(IDeviceValues valuesForReading, IDeviceValues valuesForWriting)
        {

        }

        public override string Value { get; protected set; }

        public override CTRWriteModes WriteMode
        {
            get
            {
                return CTRWriteModes.ExecuteByPreparing;
            }
        }

        public override List<CTRPacket> RetrieveExecPacket()
        {
            return PacketBuilder.BuildExecPackets(Device.Model, null, ObjID);
        }
    }
}