using RETIAMM.Contracts.Devices;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace RETIAMM.Comm.Dlms
{
    public static class DLMSOperationMapResolver
    {
        public static DeviceOperationMap DoIt(DeviceModelNames modelName)
        {
            switch (modelName)
            {
                case DeviceModelNames.DIGICOM_GATEWAY:
                case DeviceModelNames.TIESSE_GATEWAY:
                case DeviceModelNames.MENOWATT_GATEWAY:
                case DeviceModelNames.TERRANOVA_GATEWAY:
                    return DLMSUniTSGatewayDeviceOperationMap.Instance;

                case DeviceModelNames.ITRON_GALLUS_CELL:
                    return DLMSItronGallusDeviceOperationMap.Instance;

                case DeviceModelNames.ITRON_RF1_SVG:
                    return DLMSItronRF1sVGDeviceOperationMap.Instance;

                case DeviceModelNames.JANZ_C3801R4LRF_NBIOT:
                case DeviceModelNames.JANZ_B2801R2R4LRF_NBIOT:
                    return DLMSJanzDeviceOperationMap.Instance;

                default:
                    return DLMSUniTSDeviceOperationMap.Instance;
            }
        }
    }
}
