using RETIAMM.Comm.Ctr.HAL.Protocols;
using RETIAMM.Contracts.Devices;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace RETIAMM.Comm.Ctr.Attributes
{
    public class APNAndPPPAttribute : APNAndPPPBaseAttribute
    {
        protected static readonly MicroOperationParam SupportedMicroOpeParam = MicroOperationParam.Unassigned;
        protected static readonly ModelParam[] SupportedModelParams = new ModelParam[] { ModelParam.APN };

        public APNAndPPPAttribute(IDevice device)
            : base(CTRObj.GRPS_DCE1, device, SupportedMicroOpeParam, SupportedModelParams)
        {
        }

        public static DeviceFieldInfo CreateInfo()
        {
            return new DeviceFieldInfo(typeof(APNAndPPPAttribute), SupportedMicroOpeParam, SupportedModelParams);
        }

        protected override IDeviceValue<string> ValueForReadingApn(IDeviceValues valuesForReading)
        {
            return valuesForReading.Apn;
        }

        protected override IDeviceValue<string> ValueForWritingApn(IDeviceValues valuesForWriting)
        {
            return valuesForWriting.Apn;
        }

        protected override IDeviceValue<string> ValueForReadingUsername(IDeviceValues valuesForReading)
        {
            return valuesForReading.Username;
        }

        protected override IDeviceValue<string> ValueForWritingUsername(IDeviceValues valuesForWriting)
        {
            return valuesForWriting.Username;
        }

        protected override IDeviceValue<string> ValueForReadingPassword(IDeviceValues valuesForReading)
        {
            return valuesForReading.Password;
        }

        protected override IDeviceValue<string> ValueForWritingPassword(IDeviceValues valuesForWriting)
        {
            return valuesForWriting.Password;
        }
    }
}