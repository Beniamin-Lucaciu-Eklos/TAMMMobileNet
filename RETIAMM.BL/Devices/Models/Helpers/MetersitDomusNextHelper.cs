using RETIAMM.Common.Extensions;
using RETIAMM.Contracts.Comm.Layers;
using RETIAMM.Contracts.Devices;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace RETIAMM.BL.Devices.Models.Helpers
{
    public class MetersitDomusNextHelper
    {
        private const string Model_G4_G6_Gprs = "O";
        private const string Model_G4_G6_Mbus = "U";
        private const string Model_G10_G16_G25_Gprs = "A";

        public static DeviceModelNames GetModelByFirmwareVersion(string firmwareVersion)
        {
            if (firmwareVersion.IsNullOrEmpty())
                return DeviceModelNames.UNDEFINED;

            string model = firmwareVersion.SubstringSafe(0, 1);
            switch (model)
            {
                case Model_G4_G6_Mbus:
                    return DeviceModelNames.METERSIT_DOMUSNEXT_169_IEC;

                default:
                    return DeviceModelNames.METERSIT_DOMUSNEXT_GSM_IEC;
            }
        }

        public static bool IsSameModel(IDeviceModel targetModel, string firmwareVersion)
        {
            return targetModel.Name == GetModelByFirmwareVersion(firmwareVersion);
        }

        public static Calibro GetCalibroBySerialNumber(string serialNumber)
        {
            if (!serialNumber.IsNullOrEmpty() && (serialNumber.Length == 8 || serialNumber.Length == 16))
            {
                string matricola = serialNumber.Length == 14 ? serialNumber.Substring(6) : serialNumber;
                char calibro = matricola[0];

                switch (calibro)
                {
                    case '0':
                        return Calibro.G4;
                    case '1':
                        return Calibro.G6;
                    case '2':
                        return Calibro.G10;
                    case '3':
                        return Calibro.G16;
                    case '4':
                        return Calibro.G25;
                }
            }

            return Calibro.Undefined;
        }
    }
}
