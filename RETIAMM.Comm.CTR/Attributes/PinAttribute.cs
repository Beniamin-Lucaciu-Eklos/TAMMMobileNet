using RETIAMM.Comm.Ctr.HAL.Protocols;
using RETIAMM.Contracts.Devices;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace RETIAMM.Comm.Ctr.Attributes
{
    public class PinAttribute : PinBaseAttribute
    {
        protected static readonly MicroOperationParam SupportedMicroOpeParam = MicroOperationParam.Unassigned;
        protected static readonly ModelParam[] SupportedModelParams = new ModelParam[] { ModelParam.PIN };
        protected const CTRObj ObjId = CTRObj.Pin_DCE1;

        public PinAttribute(IDevice device)
            : base(ObjId, device,SupportedMicroOpeParam, SupportedModelParams)
        {
        }

        public static DeviceFieldInfo CreateInfo()
        {
            return new DeviceFieldInfo(typeof(PinAttribute), SupportedMicroOpeParam, SupportedModelParams);
        }

        protected override IDeviceValue<string> ValueForWritingPin(IDeviceValues valuesForWriting)
        {
            return valuesForWriting.SimPin;
        }

        protected override IDeviceValue<string> ValueForReadingPin(IDeviceValues valuesForReading)
        {
            return valuesForReading.SimPin;
        }
    }
}