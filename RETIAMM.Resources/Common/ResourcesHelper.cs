using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Text;

namespace RETIAMM.Resources.Common
{
    public static class ResourcesHelper
    {
        public static string GetLocalizedDBDescription<T>(T enumEntry)
        {
            return RETIAMM.Resources.ResourcesHelper.GetLocalizedDBDescription(RETIAMM.Resources.Common.Resources.ResourceManager, enumEntry);
        }
    }
}
