using RETIAMM.Contracts.Devices;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace RETIAMM.Comm.Ctr
{
    public static class CtrOperationMapResolver
    {
        public static DeviceOperationMap DoIt(DeviceModelNames modelName)
        {
            switch (modelName)
            {
                default:
                    return CtrDeviceOperationMap.Instance;
            }
        }
    }
}
