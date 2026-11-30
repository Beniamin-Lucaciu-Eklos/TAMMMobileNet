using RETIAMM.Common.Extensions;
using RETIAMM.Contracts.Comm.Layers;
using RETIAMM.Contracts.Devices;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace RETIAMM.BL.Devices.Models.Helpers
{
    public class JanzHelper
    {
        public static bool IsSameModel(IDeviceModel targetModel, string deviceID)
        {
            if (targetModel == null || deviceID.IsNullOrEmpty())
                return false;

            return ((targetModel.Name == DeviceModelNames.JANZ_C3801R4LRF_NBIOT && IsJanzC3801R4LRFNBIoT(deviceID)) 
                || (targetModel.Name == DeviceModelNames.JANZ_B2801R2R4LRF_NBIOT && IsJanzB2801R2R4LRFNBIoT(deviceID)));
        }

        public static bool IsJanzB2801R2R4LRFNBIoT(string deviceID)
        {
            return !deviceID.IsNullOrEmpty() && deviceID.Contains("B2801");
        }

        public static bool IsJanzC3801R4LRFNBIoT(string deviceID)
        {
            return !deviceID.IsNullOrEmpty() && deviceID.Contains("C3801");
        }
    }
}
