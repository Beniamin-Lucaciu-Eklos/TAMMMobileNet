using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace RETIAMM.Resources.BL
{
    public static class ResourcesHelper
    {
        public static string GetLocalizedDBDescription<T>(T enumEntry)
        {
            return RETIAMM.Resources.ResourcesHelper.GetLocalizedDBDescription(RETIAMM.Resources.BL.Resources.ResourceManager, enumEntry);
        }
    }
}
