using Microsoft.Win32;
using RETIAMM.Common.Comm;
using RETIAMM.Common.Extensions;
using RETIAMM.Contracts;
using RETIAMM.Contracts.Comm;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Management;
using System.Text;

namespace RETIAMM.BL.IO
{
    public static class SerialPortsDiscover
    {
        private const string BluetoothRegKey = @"SYSTEM\CurrentControlSet\Enum\BTHENUM";
        private const string BluetoothRegKey7 = @"SYSTEM\CurrentControlSet\services\BTHPORT\Parameters\LocalServices";

        public static List<ISerialPortInfo> DoIt(bool outgoingOnly)
        {
            List<ISerialPortInfo> allPorts = SerialPortsDiscover.EnumerateAllPorts(outgoingOnly);

            Dictionary<string, BluetoothDevice> devices = new Dictionary<string, BluetoothDevice>();
            FillDevicesForWindows7(devices);
            FillDevicesForWindows8(devices);

            foreach (var port in allPorts)
            {
                if (devices.Keys.Contains(port.OwnerDeviceAddress))
                {
                    port.UpdateInfo(devices[port.OwnerDeviceAddress].Name);
                }
            }

            return allPorts;
        }

        private static void FillDevicesForWindows7(Dictionary<string, BluetoothDevice> devices)
        {
            using (var key = Registry.LocalMachine.OpenSubKey(BluetoothRegKey7, false))
            {
                if (key == null)
                    return;

                foreach (var name in key.GetSubKeyNames())
                {
                    using (var k1 = key.OpenSubKey(name))
                    {
                        if (k1 == null)
                            continue;

                        foreach (var pnpName in k1.GetSubKeyNames())
                        {
                            using (var k2 = k1.OpenSubKey(pnpName))
                            {
                                if (k2 == null)
                                    continue;

                                var friendlyName = GetRegistryValueEx(k2, "ServiceName");
                                var deviceID = GetDeviceToken(GetRegistryValueEx(k2, "AssocBdAddr"));

                                if (string.IsNullOrEmpty(deviceID))
                                    continue;

                                BluetoothDevice deviceInfo;
                                if (!devices.TryGetValue(deviceID, out deviceInfo))
                                {
                                    deviceInfo = new BluetoothDevice
                                    {
                                        Name = friendlyName,
                                        DeviceID = deviceID,
                                    };
                                    devices.Add(deviceID, deviceInfo);
                                }
                            }
                        }
                    }
                }
            }
        }

        private static void FillDevicesForWindows8(Dictionary<string, BluetoothDevice> devices)
        {
            using (var key = Registry.LocalMachine.OpenSubKey(BluetoothRegKey, false))
            {
                if (key == null)
                    return;

                foreach (var name in key.GetSubKeyNames())
                {
                    using (var k1 = key.OpenSubKey(name))
                    {
                        if (k1 == null)
                            continue;

                        foreach (var pnpName in k1.GetSubKeyNames())
                        {
                            using (var pnpKey = k1.OpenSubKey(pnpName))
                            {
                                if (pnpKey == null)
                                    continue;

                                BluetoothDevice deviceInfo;
                                var deviceID = GetBluetoothDeviceId(pnpName);
                                if (string.IsNullOrEmpty(deviceID))
                                    continue;

                                var friendlyName = GetRegistryValueEx(pnpKey, "FriendlyName", pnpName);
                                if (!devices.TryGetValue(deviceID, out deviceInfo))
                                {
                                    deviceInfo = new BluetoothDevice();
                                    devices.Add(deviceID, deviceInfo);
                                }

                                if (string.IsNullOrEmpty(deviceInfo.Name))
                                    deviceInfo.Name = friendlyName;

                                deviceInfo.DeviceID = deviceID;
                            }
                        }
                    }
                }
            }
        }

        public static List<ISerialPortInfo> EnumerateAllPorts(bool outgoingOnly)
        {
            List<ISerialPortInfo> allPorts = EnumerateRegistryPorts();

            if (allPorts.Count > 0)
            {
                using (ManagementObjectSearcher pnpSearcher = new ManagementObjectSearcher("select Name, PNPDeviceID from Win32_PnPEntity WHERE Name LIKE '%(COM[0-9]%' AND ConfigManagerErrorCode = 0"))
                {
                    foreach (var hardInfo in pnpSearcher.Get())
                    {
                        try
                        {
                            string hardName = hardInfo.Properties["Name"].Value.ToString();
                            ISerialPortInfo registryPort = allPorts.FirstOrDefault(x => hardName.Contains("(" + x.DeviceID + ")"));

                            if (registryPort != null)
                            {
                                registryPort.UpdateInfo(hardName, hardInfo.Properties["PNPDeviceID"].Value.ToString());

                                if (registryPort.IsBluetooth
                                    && !registryPort.IsBluetoothOutgoingPort
                                    && outgoingOnly)
                                {
                                    allPorts.Remove(registryPort);
                                    continue;
                                }
                            }
                        }
                        catch
                        {
                            //ignore current item
                            continue;
                        }
                    }
                }

            }

            return allPorts;
        }

        private static List<ISerialPortInfo> EnumerateRegistryPorts()
        {
            List<ISerialPortInfo> registryPorts = new List<ISerialPortInfo>();

            using (RegistryKey keyRoot = Registry.LocalMachine)
            using (RegistryKey keySerial = keyRoot.OpenSubKey(@"HARDWARE\DEVICEMAP\SERIALCOMM", false))
                if (keySerial != null)
                {
                    string[] registryDeviceNames = keySerial.GetValueNames();

                    for (int i = 0; i < registryDeviceNames.Length; i++)
                    {
                        string registryDeviceID = (string)keySerial.GetValue(registryDeviceNames[i]);
                        registryPorts.Add(new SerialPortInfo(registryDeviceID));
                    }
                }

            return registryPorts;
        }

        private static string GetRegistryValueEx(RegistryKey key, string name, string defaultValue = null)
        {
            if (!key.GetValueNames().Contains(name))
                return defaultValue;

            var value = key.GetValue(name);

            var result = value as string;
            if (result != null)
                return result;

            var bytes = value as byte[];
            if (bytes != null)
            {
                result = BitConverter.ToString(bytes);
                return result;
            }

            return null;
        }

        /// <summary>
        /// "AssocBdAddr"=hex:8f,68,c1,6c,6e,64,00,00 to 646E6CC1688F
        /// </summary>
        /// <param name="value"></param>
        /// <returns></returns>
        private static string GetDeviceToken(string value)
        {
            if (string.IsNullOrEmpty(value))
                return null;

            var parts = value.ToUpper().Split('-');
            if (parts.Length < 6)
                return null;

            var result = string.Join("", parts.Take(6).Reverse());
            return result;
        }

        private static string GetBluetoothDeviceId(string value)
        {
            if (-1 == value.ToLower().IndexOf("bluetoothdevice_"))
                return GetDeviceId(value);

            var parts = value.Split('_');
            if (parts.Length <= 1)
                return null;

            var deviceId = parts[1];
            if (string.IsNullOrEmpty(deviceId))
                return null;

            return deviceId;
        }

        private static string GetDeviceId(string value)
        {
            var parts1 = value.Split('_');
            if (parts1.Length <= 1)
                return null;

            var parts2 = parts1[0].Split('&');
            if (parts2.Length == 0)
                return null;

            var id = parts2[parts2.Length - 1];
            return id;
        }
    }
}