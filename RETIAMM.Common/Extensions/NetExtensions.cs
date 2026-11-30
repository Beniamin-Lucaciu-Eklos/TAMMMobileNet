using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Text;

namespace RETIAMM.Common.Extensions
{
    public static class NetExtensions
    {
        public static string ToIPAddress(this uint ip)
        {
            StringBuilder sb = new StringBuilder(15);

            for (int i = 0; i < 4; i++)
            {
                sb.Insert(0, Convert.ToString(ip & 0xff));
                if (i < 3)
                    sb.Insert(0, '.');

                ip = ip >> 8;
            }

            return sb.ToString();
        }

        public static uint ToUintIPAddress(this string ipAddress)
        {
            uint result = 0;

            if (!string.IsNullOrWhiteSpace(ipAddress))
            {
                string[] elements = ipAddress.Split('.');
                for (int i = 3; i >= 0; i--)
                {
                    uint part = Convert.ToUInt32(elements[3 - i], CultureInfo.InvariantCulture);
                    result |= part << (i * 8);
                }
            }

            return result;
        }
    }
}