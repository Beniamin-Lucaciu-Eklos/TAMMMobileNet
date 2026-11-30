using RETIAMM.Common.Extensions;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using CommResources = RETIAMM.Resources.Comm.ResourcesHelper;
using ContractsResources = RETIAMM.Resources.Contracts.ResourcesHelper;
using ClientResources = RETIAMM.Resources.ResourcesHelper;

namespace RETIAMM.Comm.IEC21
{
    public static class IEC21DescriptionsHelper
    {
        public static string GetValueAsString(object value, bool bytesAsAscii)
        {
            string stringValue = value.ValueToString(bytesAsAscii);
            return stringValue;
        }

        public static string GetValueAsString(bool value)
        {
            return ClientResources.GetResourceString(value ? "Enabled" : "Disabled");
        }

        public static string GetValueAsString(DateTime? value)
        {
            return value.FormatAsUIDateTime();
        }
    }
}
