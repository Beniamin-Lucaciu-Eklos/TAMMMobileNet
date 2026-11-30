using RETIAMM.Contracts.Devices;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace RETIAMM.Comm.Modbus
{
    public static class ModbusOperationMapResolver
    {
        public static DeviceOperationMap DoIt(DeviceModelNames modelName)
        {
            switch (modelName)
            {
                case DeviceModelNames.FIORENTINI_EXPLORER_MINIDL:
                case DeviceModelNames.FIORENTINI_EXPLORER_MINIEVCD:
                    return MiniDLDeviceOperationMap.Instance;

                default:
                    throw new NotImplementedException("No Modbus map available for " + modelName.ToString());
            }
        }
    }
}
