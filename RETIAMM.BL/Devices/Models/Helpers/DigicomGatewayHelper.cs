using RETIAMM.Common.Extensions;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace RETIAMM.BL.Devices.Models.Helpers
{
    public class DigicomGatewayHelper
    {
        public static bool IsCompliantLDN(string ldn)
        {
            return !ldn.IsNullOrEmpty() && ldn.Length == 16;
        }

        public static string GetManufacturerIDBySerialNumber(string serialNumber)
        {
            if (!IsCompliantLDN(serialNumber))
                return null;

            return serialNumber.Substring(0, 3);
        }
    }
}
