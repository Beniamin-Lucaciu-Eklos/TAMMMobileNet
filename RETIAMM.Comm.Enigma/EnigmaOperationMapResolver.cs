using RETIAMM.Contracts.Devices;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace RETIAMM.Comm.Enigma
{
    public static class EnigmaOperationMapResolver
    {
        public static DeviceOperationMap DoIt(DeviceModelNames modelName)
        {
            switch (modelName)
            {
                case DeviceModelNames.TECNOSYSTEM_DRONE_KOMPACT:
                case DeviceModelNames.TECNOSYSTEM_NEXT:
                default:
                    return EnigmaDeviceOperationMap.Instance;
            }
        }
    }
}
