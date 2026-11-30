using RETIAMM.Common.Extensions;
using RETIAMM.Contracts.Comm.Layers;
using RETIAMM.Contracts.Devices;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace RETIAMM.BL.Devices.Models.Helpers
{
    public class TerranovaHelper
    {
        public static bool IsTerranovaModel(string ldn)
        {
            string manufacturerID = GetManufacturerIDBySerialNumber(ldn);
            string reservedChar = GetReservedCharBySerialNumber(ldn);

            return IsCompliantLDN(ldn) && manufacturerID == KnownDeviceModels.ManufacturerTerranova && reservedChar == "R";
        }

        public static bool IsSameModel(IDeviceModel targetModel, string ldn)
        {
            if (targetModel == null || !IsCompliantLDN(ldn) || !IsTerranovaModel(ldn))
                return false;

            return true;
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

        public static string GetReservedCharBySerialNumber(string serialNumber)
        {
            if (!IsCompliantLDN(serialNumber))
                return null;

            return serialNumber.Substring(3, 1);
        }
    }
}
