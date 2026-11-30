using RETIAMM.Contracts.Devices;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace RETIAMM.Comm.IEC21
{
    public static class IEC21OperationMapResolver
    {
        public static DeviceOperationMap DoIt(DeviceModelNames modelName)
        {
            switch (modelName)
            {
                case DeviceModelNames.CEWE_PROMETER:
                    return IEC21CewePometerDeviceOperationMap.Instance;

                default:
                    return IEC21MetersitDeviceOperationMap.Instance;
            }
        }
    }
}
