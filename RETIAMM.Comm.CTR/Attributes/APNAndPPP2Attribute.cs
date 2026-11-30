using RETIAMM.Comm.Ctr.HAL.Protocols;
using RETIAMM.Contracts.Devices;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace RETIAMM.Comm.Ctr.Attributes
{
    public class APNAndPPP2Attribute : APNAndPPPBaseAttribute
    {
        protected static readonly MicroOperationParam SupportedMicroOpeParam = MicroOperationParam.Unassigned;
        protected static readonly ModelParam[] SupportedModelParams = new ModelParam[] { ModelParam.APN_2 };

        public APNAndPPP2Attribute(IDevice device)
            : base(CTRObj.GRPS_DCE2,device, SupportedMicroOpeParam, SupportedModelParams)
        {
        }

        public static DeviceFieldInfo CreateInfo()
        {
            return new DeviceFieldInfo(typeof(APNAndPPP2Attribute), SupportedMicroOpeParam, SupportedModelParams);
        }

        protected override IDeviceValue<string> ValueForReadingApn(IDeviceValues valuesForReading)
        {
            return valuesForReading.Apn2;
        }

        protected override IDeviceValue<string> ValueForWritingApn(IDeviceValues valuesForWriting)
        {
            var rightDeviceValueForWriting = valuesForWriting.Apn;
            return rightDeviceValueForWriting;
        }

        protected override IDeviceValue<string> ValueForReadingUsername(IDeviceValues valuesForReading)
        {
            return valuesForReading.Username2;
        }

        protected override IDeviceValue<string> ValueForWritingUsername(IDeviceValues valuesForWriting)
        {
            var rightDeviceValueForWriting = valuesForWriting.Username;
            return rightDeviceValueForWriting;
        }

        protected override IDeviceValue<string> ValueForReadingPassword(IDeviceValues valuesForReading)
        {
            return valuesForReading.Password2;
        }

        protected override IDeviceValue<string> ValueForWritingPassword(IDeviceValues valuesForWriting)
        {
            var rightDeviceValueForWriting = valuesForWriting.Password;
            return rightDeviceValueForWriting;
        }
    }
}