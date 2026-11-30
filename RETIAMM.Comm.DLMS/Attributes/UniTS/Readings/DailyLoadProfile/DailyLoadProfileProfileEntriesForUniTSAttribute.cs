using RETIAMM.Contracts.Devices;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using TSM;

namespace RETIAMM.Comm.Dlms.Attributes.UniTS.Readings.DailyLoadProfile
{
    public class DailyLoadProfileProfileEntriesForUniTSAttribute : DLMSNumericAttribute<uint>
    {
        protected static readonly MicroOperationParam SupportedMicroOpeParam = MicroOperationParam.Unassigned;
        protected static readonly ModelParam[] SupportedModelParams = new ModelParam[] { ModelParam.DAILY_LOAD_PROFILE_PROFILE_ENTRIES };

        public DailyLoadProfileProfileEntriesForUniTSAttribute(IDevice device)
            : base(new byte[] { 7, 0, 99, 99, 3, 255 }, 7, 8, device, SupportedMicroOpeParam, SupportedModelParams)
        {
        }

        public static DeviceFieldInfo CreateInfo()
        {
            return new DeviceFieldInfo(typeof(DailyLoadProfileProfileEntriesForUniTSAttribute), SupportedMicroOpeParam, SupportedModelParams);
        }
    }
}
