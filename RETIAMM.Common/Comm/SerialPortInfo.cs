using RETIAMM.Contracts.Comm;
using RETIAMM.Common.Extensions;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace RETIAMM.Common.Comm
{
    public class SerialPortInfo : ISerialPortInfo
    {
        public const string NullOwnerDeviceAddress = "000000000000";

        public SerialPortInfo(string deviceID)
            : this(deviceID, deviceID, deviceID, deviceID)
        {
        }

        public SerialPortInfo(string deviceID, string pnpDeviceID, string hardwareName, string description)
        {
            DeviceID = deviceID;
            Description = description;

            UpdateInfo(hardwareName, pnpDeviceID);
        }

        public string DeviceID { get; private set; }
        public string PnpDeviceID { get; private set; }
        public string HardwareName { get; private set; }
        public string Description { get; private set; }
        public string OwnerDeviceAddress { get; private set; }
        public string OwnerDeviceName { get; set; }
        public bool IsBluetooth { get; private set; }
        public bool IsBluetoothOutgoingPort { get; private set; }
        public bool IsUSB { get; private set; }

        public void UpdateInfo(string hardwareName, string pnpDeviceID)
        {
            HardwareName = hardwareName;
            PnpDeviceID = pnpDeviceID;
            OwnerDeviceAddress = GetOwnerDeviceAddress(PnpDeviceID);

            IsBluetooth = pnpDeviceID.StartsWith("BTHENUM");
            if (IsBluetooth)
                IsBluetoothOutgoingPort = !IsBluetoothIncomingPort(OwnerDeviceAddress);
            else
                IsUSB = HardwareName.StartsWith("USB");

            Description = BuildDescription();
        }

        public void UpdateInfo(string ownerDeviceName)
        {
            OwnerDeviceName = ownerDeviceName;
            Description = BuildDescription();
        }

        private string BuildDescription()
        {
            if (IsBluetooth)
            {
                if (!OwnerDeviceName.IsNullOrEmpty())
                    return string.Format("{0} {1} (Bluetooth)", DeviceID, OwnerDeviceName);
                else
                    return string.Format("{0} (Bluetooth)", DeviceID);
            }
            else if (IsUSB)
            {
                return string.Format("{0} (USB)", DeviceID);
            }
            else if (HardwareName.EndsWith("(" + DeviceID + ")"))
            {
                string hardDescription = HardwareName.Replace("(" + DeviceID + ")", string.Empty).Trim();
                return DeviceID + " (" + hardDescription + ")";
            }
            else
                return Description;
        }

        private bool IsBluetoothIncomingPort(string bluetoothDeviceID)
        {
            try
            {
                bool isIncoming = bluetoothDeviceID.Length > 1 && bluetoothDeviceID.All(c => c == '0');
                return isIncoming;
            }
            catch
            {
                return false;
            }
        }

        private string GetOwnerDeviceAddress(string pnpDeviceID)
        {
            try
            {
                string address = pnpDeviceID.Split('&').Last().Split('_')[0];
                return address;
            }
            catch
            {
                return null;
            }
        }

        public override string ToString()
        {
            return string.Format("{0}, {1}, {2}, {3}", DeviceID, Description, OwnerDeviceAddress, PnpDeviceID);
        }
    }
}