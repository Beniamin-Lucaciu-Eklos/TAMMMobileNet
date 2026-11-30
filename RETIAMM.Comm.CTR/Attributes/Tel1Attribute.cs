using RETIAMM.Comm.Ctr.HAL.Protocols;
using RETIAMM.Contracts.Devices;
using System.Collections.Generic;
using System.Text;
using System;

namespace RETIAMM.Comm.Ctr.Attributes
{
    public class Tel1Attribute : TelAttribute
    {
        protected static readonly MicroOperationParam SupportedMicroOpeParam = MicroOperationParam.Unassigned; 
        protected static readonly ModelParam[] SupportedModelParams = new ModelParam[] { ModelParam.SIM_TEL }; 
        protected const CTRObj ObjId = CTRObj.RifTelServer1;

        public Tel1Attribute(IDevice device)
            : base(ObjId, device, SupportedMicroOpeParam, SupportedModelParams)
        {
        }

        public static DeviceFieldInfo CreateInfo()
        {
            return new DeviceFieldInfo(typeof(Tel1Attribute), SupportedMicroOpeParam, SupportedModelParams);
        }

        protected override IDeviceValue<string> ValueForWritingTel(IDeviceValues valuesForWriting)
        {
            var rightDeviceValue = valuesForWriting.SimTelephoneNumber;
            return rightDeviceValue;
        }

        protected override IDeviceValue<string> ValueForReadingTel(IDeviceValues valuesForReading)
        {
            return valuesForReading.SimTelephoneNumber;
        }
    }
}