using RETIAMM.Comm.Ctr.HAL.Protocols;
using RETIAMM.Contracts.Devices;
using System.Collections.Generic;
using System.Text;

namespace RETIAMM.Comm.Ctr.Attributes
{
    public class Tel2Attribute : TelAttribute
    {
        protected static readonly MicroOperationParam SupportedMicroOpeParam = MicroOperationParam.Unassigned; 
        protected static readonly ModelParam[] SupportedModelParams = new ModelParam[] { ModelParam.SIM_TEL2 }; 
        protected const CTRObj ObjId = CTRObj.RifTelServer2;

        public Tel2Attribute(IDevice device)
            : base(ObjId, device, SupportedMicroOpeParam, SupportedModelParams)
        {
        }

        public static DeviceFieldInfo CreateInfo()
        {
            return new DeviceFieldInfo(typeof(Tel2Attribute), SupportedMicroOpeParam, SupportedModelParams);
        }

        protected override IDeviceValue<string> ValueForWritingTel(IDeviceValues valuesForWriting)
        {
            var rightDeviceValue = valuesForWriting.SimTelephoneNumber;
            return rightDeviceValue;
        }

        protected override IDeviceValue<string> ValueForReadingTel(IDeviceValues valuesForReading)
        {
            return valuesForReading.SimTelephoneNumber2;
        }
    }
}