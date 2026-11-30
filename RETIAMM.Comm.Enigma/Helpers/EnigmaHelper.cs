using RETIAMM.Contracts.Devices.Enigma;
using RETIAMM.Common.Extensions;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Globalization;
using RETIAMM.Comm.Enigma.Types;
using RETIAMM.Contracts;
using TSM.Enigma;

namespace RETIAMM.Comm.Enigma.Helpers
{
    public static class EnigmaHelper
    {
        public const ushort FixedFirmwarePageLength = 1024;
        public const int DefaultMiniFloatDecimals = 3;

        public static EnigmaPostCardReasonValues ToPostCardReasonValues(byte value)
        {
            switch (value)
            {
                case 0:
                    return EnigmaPostCardReasonValues.None;
                case 1:
                    return EnigmaPostCardReasonValues.MRIReset;
                case 2:
                    return EnigmaPostCardReasonValues.MRISostituzione;
                case 11:
                    return EnigmaPostCardReasonValues.PrimoAvvio;
                case 12:
                    return EnigmaPostCardReasonValues.RiavvioDopoInterruzione;
                case 98:
                    return EnigmaPostCardReasonValues.ChiusuraTemporanea;
                case 99:
                    return EnigmaPostCardReasonValues.ChiusuraDefinitiva;
                case 255:
                default:
                    return EnigmaPostCardReasonValues.Altro;
            }
        }

        public static string ExtractFirmwareVersion(byte[] firmwareVersion)
        {
            byte version = firmwareVersion[0];
            byte subVersion = firmwareVersion[1];

            byte[] byBuild = new byte[4];
            Array.Copy(firmwareVersion, 2, byBuild, 0, 4);
            if (BitConverter.IsLittleEndian)
                Array.Reverse(byBuild);
            uint build = BitConverter.ToUInt32(byBuild, 0);

            return string.Format("{0}.{1}.{2}", version, subVersion, build);
        }

        public static byte[] BuildFirmwareVersion(string sVersion)
        {
            byte[] byFirmwareVersion;
            try
            {
                string[] incomingVersion = sVersion.Split('.');

                byte version = Convert.ToByte(incomingVersion[0], CultureInfo.InvariantCulture);
                byte subVersion = Convert.ToByte(incomingVersion[1], CultureInfo.InvariantCulture);
                uint build = Convert.ToUInt32(incomingVersion[2], CultureInfo.InvariantCulture);

                using (DatagramStream ds = new DatagramStream())
                {
                    ds.WriteByte(version);
                    ds.WriteByte(subVersion);
                    ds.WriteBEUInt(build);
                    byFirmwareVersion = ds.ToArray();
                }
            }
            catch
            {
                throw new CriticalValueException("Firmware version " + sVersion + " is not in a valid format.");
            }

            return byFirmwareVersion;
        }

        public static byte[] NormalizeFirmwareImage(byte[] image)
        {
            int imagePages = image.Length / FixedFirmwarePageLength;
            if (image.Length % FixedFirmwarePageLength > 0)
                imagePages++;

            byte[] normalizedImage = new byte[imagePages * FixedFirmwarePageLength];
            Buffer.BlockCopy(image, 0, normalizedImage, 0, image.Length);
            return normalizedImage;
        }

        public static TimeSpan ExtractEndOfMetrologicalDay(byte ofg)
        {
            return new TimeSpan(ofg, 0, 0);
        }

        public static EnigmaDisco ExtractDisco(byte[] byDisco)
        {
            EnigmaDisco disco = new EnigmaDisco();

            disco.MeasurePointAttribute = byDisco[0].ToString(CultureInfo.InvariantCulture);
            disco.InternalShunt = byDisco[1].ToString(CultureInfo.InvariantCulture);
            disco.ExternalShunt = byDisco[2].ToString(CultureInfo.InvariantCulture);

            return disco;
        }

        public static byte[] BuildDisco(EnigmaDisco disco)
        {
            byte[] byDisco = new byte[]
            {
                Convert.ToByte(disco.MeasurePointAttribute, CultureInfo.InvariantCulture),
                Convert.ToByte(disco.InternalShunt, CultureInfo.InvariantCulture),
                Convert.ToByte(disco.ExternalShunt, CultureInfo.InvariantCulture),
                (byte)0
            };

            return byDisco;
        }

        public static string ExtractCustomerCode(byte[] byCustomerCode)
        {
            string customerCode;

            if (byCustomerCode.All(x => x == 0x0) || byCustomerCode.All(x => x == 0xFF))
                customerCode = null;
            else
                customerCode = Encoding.ASCII.GetString(byCustomerCode).RemoveNullTerminator();

            return customerCode;
        }

        public static byte[] BuildCustomerCode(string customerCode)
        {
            int rawFixedLength = 4;
            byte[] byCustomerCode = new byte[rawFixedLength];

            if (!customerCode.IsNullOrEmpty())
            {
                byte[] rawValue = Encoding.ASCII.GetBytes(customerCode);
                Buffer.BlockCopy(rawValue, 0, byCustomerCode, 0, rawValue.Length);
            }

            return byCustomerCode;
        }

        public static float? ExtractSpecialMiniFloat(byte[] byValue, int decimals)
        {
            using (DatagramStream dsValue = new DatagramStream(byValue))
            {
                bool isEnabled = !byValue.All(x => x == 0xFF);

                if (isEnabled)
                {
                    float mfValue = dsValue.ReadBEMiniFloat();
                    return (float)Math.Round(mfValue, decimals);
                }
                else
                    return null;
            }
        }

        public static byte[] BuildSpecialMiniFloat(float? value, int decimals)
        {
            byte[] byValue;

            if (value != null)
            {
                using (DatagramStream dsValue = new DatagramStream())
                {
                    float roundedValue = (float)Math.Round(value.Value, decimals);
                    dsValue.WriteBEMiniFloat(roundedValue);
                    byValue = dsValue.ToArray();
                }
            }
            else
            {
                byValue = new byte[] { 0xFF, 0xFF };
            }

            return byValue;
        }

        public static short ConvertGSMSignalTodBm(byte gsmSignal)
        {
            short dBm = (short)(gsmSignal * 2 - 113);
            return dBm;
        }
    }
}