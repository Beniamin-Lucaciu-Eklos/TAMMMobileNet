using RETIAMM.Contracts.Devices;
using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Text;

namespace RETIAMM.Resources.Contracts
{
    public static class ResourcesHelper
    {
        public static string GetLocalizedDBDescription<T>(T enumEntry)
        {
            return RETIAMM.Resources.ResourcesHelper.GetLocalizedDBDescription(RETIAMM.Resources.Contracts.Resources.ResourceManager, enumEntry);
        }

        public static string GetLocalizedDBDescription<T>(T enumEntry, string tag)
        {
            return RETIAMM.Resources.ResourcesHelper.GetLocalizedDBDescription(RETIAMM.Resources.Contracts.Resources.ResourceManager, enumEntry, tag);
        }

        public static string GetLocalizedDeviceModelName(DeviceModelNames deviceModelName)
        {
            return GetLocalizedDBDescription(deviceModelName);
        }
    }
}
