using RETIAMM.Comm.Dlms.Types.General;
using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Text;

namespace RETIAMM.Comm.Dlms.Helpers
{
    public static class DLMSHelper
    {
        public static TSM.DLMS.DateTime GetTSMDateTimeForSafeDateTimeConversion(byte[] content)
        {
            TSM.DLMS.DateTime dtSafe = new TSM.DLMS.DateTime(content);

            if (dtSafe.Hundredths == DLMSDateTime.NotSpecifiedHundredths)
                dtSafe.Hundredths = 0;

            if (dtSafe.Deviation == DLMSDateTime.NotSpecifiedDeviation)
                dtSafe.Deviation = 0;

            return dtSafe;
        }

        public static byte[] ComposeDestination(string ipAddress, string port)
        {
            byte[] newArray = new byte[9];
            string[] dest = null;

            newArray[0] = newArray[1] = 1;
            newArray[2] = 0;

            if (!string.IsNullOrEmpty(ipAddress))
                dest = ipAddress.Split('.');

            int i = 3;

            foreach (string item in dest)
                newArray[i++] = (byte)((Convert.ToInt32(item)) & 0xFF);

            if (!string.IsNullOrWhiteSpace(port))
            {
                newArray[i++] = (byte)(Convert.ToInt32(port) % 256);
                newArray[i++] = (byte)(Convert.ToInt32(port) / 256);
            }
            return newArray;
        }

        public static byte[] ComposeNBioTDestinationForSamgasGen2(string ipAddress, string port)
        {
            byte[] newArray = new byte[9];
            string[] dest = null;

            newArray[0] = newArray[1] = 1;
            newArray[2] = 0;

            if (!string.IsNullOrEmpty(ipAddress))
                dest = ipAddress.Split('.');

            int i = 3;

            foreach (string item in dest)
                newArray[i++] = (byte)((Convert.ToInt32(item)) & 0xFF);

            if (!string.IsNullOrWhiteSpace(port))
            {
                newArray[i++] = (byte)(Convert.ToInt32(port) / 256);
                newArray[i++] = (byte)(Convert.ToInt32(port) % 256);
            }
            return newArray;
        }

        public static TSM.DLMS.DateTime ConvertRawClockDataToTSMDateTime(object value)
        {
            byte[] content = (byte[])value;
            return new TSM.DLMS.DateTime(content);
        }

        public static DateTime? ConvertRawClockDataToDateTime(object value)
        {
            try
            {
                return ConvertRawClockDataToTSMDateTime(value).ToDateTime();
            }
            catch
            {
                return null;
            };
        }
    }
}
