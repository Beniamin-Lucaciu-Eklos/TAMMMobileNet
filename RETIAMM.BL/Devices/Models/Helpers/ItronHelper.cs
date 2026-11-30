using RETIAMM.Common.Extensions;
using RETIAMM.Contracts.Comm.Layers;
using RETIAMM.Contracts.Devices;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace RETIAMM.BL.Devices.Models.Helpers
{
    public class ItronHelper
    {
        private static string[] ItronGallusCellProductCodes = new string[] { "G" };
        private static string[] ItronGallusNetProductCodes = new string[] { "H", "K" };
        private static string[] ItronGallusRF1RF2ProductCodes = new string[] { "F" };


        public static bool IsItronModel(string ldn)
        {
            string manufacturerID = GetManufacturerIDBySerialNumber(ldn);

            return IsCompliantLDN(ldn) && manufacturerID == KnownDeviceModels.ManufacturerItron;
        }

        public static bool IsSameModel(IDeviceModel targetModel, string ldn)
        {
            if (targetModel == null || !IsCompliantLDN(ldn) || !IsItronModel(ldn))
                return false;

            if (targetModel.Name == DeviceModelNames.ITRON_GALLUS_CELL)
            {
                return IsItronGallusCell(ldn);
            } else if (targetModel.Name == DeviceModelNames.ITRON_RF1_SVG)
            {
                return IsItronGallusRF1RF2(ldn);
            }

            return true;
        }

        public static bool IsItronGallusCell(string ldn)
        {
            string prCode = GetProductCodeBySerialNumber(ldn);
            return IsItronModel(ldn) && ItronGallusCellProductCodes.Contains(prCode);
        }

        public static bool IsItronGallusNet(string ldn)
        {
            string prCode = GetProductCodeBySerialNumber(ldn);
            return IsItronModel(ldn) && ItronGallusNetProductCodes.Contains(prCode);
        }

        public static bool IsItronGallusRF1RF2(string ldn)
        {
            string prCode = GetProductCodeBySerialNumber(ldn);
            return IsItronModel(ldn) && ItronGallusRF1RF2ProductCodes.Contains(prCode);
        }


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

        public static string GetProductCodeBySerialNumber(string serialNumber)
        {
            if (!IsCompliantLDN(serialNumber))
                return null;

            return serialNumber.Substring(3, 1);
        }

        public static string GetTypeBySerialNumber(string serialNumber)
        {
            if (!IsCompliantLDN(serialNumber))
                return null;

            return serialNumber.Substring(4, 2);
        }


        public static bool IsGdM(string serialNumber)
        {
            string type = GetTypeBySerialNumber(serialNumber);
            return type == "03";
        }
    }
}
