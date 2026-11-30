using RETIAMM.Comm.Ctr.HAL.Protocols;
using RETIAMM.Contracts.Devices;
using RETIAMM.Comm.Ctr.HAL.Helpers;
using RETIAMM.Common.Extensions;
using System.Collections.Generic;

namespace RETIAMM.Comm.Ctr.Methods
{
    public class SbloccaSigilloTotVmEcor4Method : CtrFieldBase<string>
    {
        protected static readonly MicroOperationParam SupportedMicroOpeParam = MicroOperationParam.Unassigned;
        protected static readonly ModelParam[] SupportedModelParams = new ModelParam[] { ModelParam.VM };

        protected const Sigilli sigillo = Sigilli.Ecor4TotVm;

        public SbloccaSigilloTotVmEcor4Method(IDevice device)
            : base(CTRObj.Undefined, device, SupportedMicroOpeParam, SupportedModelParams)
        {
        }

        public static DeviceFieldInfo CreateInfo()
        {
            return new DeviceFieldInfo(typeof(SbloccaSigilloTotVmEcor4Method), SupportedMicroOpeParam, SupportedModelParams);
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
            return PacketBuilder.BuildSbloccaSigilloPacket(this.Device.Model, sigillo).ToListEx();
        }
    }
}