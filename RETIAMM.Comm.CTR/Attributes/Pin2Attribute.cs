using RETIAMM.Comm.Ctr.HAL.Protocols;
using RETIAMM.Contracts.Devices;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace RETIAMM.Comm.Ctr.Attributes
{
    public class Pin2Attribute : PinBaseAttribute
    {
        protected static readonly MicroOperationParam SupportedMicroOpeParam = MicroOperationParam.Unassigned;
        protected static readonly ModelParam[] SupportedModelParams = new ModelParam[] { ModelParam.PIN_2 };
        protected const CTRObj ObjId = CTRObj.Pin_DCE2;

        public Pin2Attribute(IDevice device)
            : base(ObjId, device, SupportedMicroOpeParam, SupportedModelParams)
        {
        }

        public static DeviceFieldInfo CreateInfo()
        {
            return new DeviceFieldInfo(typeof(Pin2Attribute), SupportedMicroOpeParam, SupportedModelParams);
        }

        protected override IDeviceValue<string> ValueForWritingPin(IDeviceValues valuesForWriting)
        {
            var rightFieldForWriting = valuesForWriting.SimPin;
            return rightFieldForWriting;
        }

        protected override IDeviceValue<string> ValueForReadingPin(IDeviceValues valuesForReading)
        {
            var rightFieldForReading = valuesForReading.SimPin2;
            return rightFieldForReading;
        }
    }
}
