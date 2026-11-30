using RETIAMM.Comm.Ctr.HAL.Common;
using RETIAMM.Comm.Ctr.HAL.PersistentStore;
using RETIAMM.Comm.Ctr.HAL.Protocols;
using RETIAMM.Comm.Ctr.HAL.Strategies;
using RETIAMM.Contracts.Comm.Layers;
using RETIAMM.Contracts.Devices;
using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Text;

namespace RETIAMM.Comm.Ctr.HAL.Helpers
{
    public static class CtrHelper
    {
        public static CTRBaseProtocol GetProtocol(IDeviceModel model)
        {
            CTRBaseProtocol protocol;

            if (model.ProtocolVersion.HasFlag(ProtocolVersions.CTR_V2))
            {
                protocol = new CTRV2SocketProtocol(null);
                if (model.KeyC != null)
                    protocol.KEY_MANAGEMENT = StringByteHelper.StringToByteArray(model.KeyC);
                if (model.KeyGarante != null)
                    protocol.KEY_GARANTE = StringByteHelper.StringToByteArray(model.KeyGarante);
            }
            else if (model.ProtocolVersion.HasFlag(ProtocolVersions.CTR_V2_PF))
            {
                protocol = new CTRV2SocketProtocolPF(null);
                if (model.KeyC != null)
                    protocol.KEY_MANAGEMENT = StringByteHelper.StringToByteArray(model.KeyC);
                if (model.KeyGarante != null)
                    protocol.KEY_GARANTE = StringByteHelper.StringToByteArray(model.KeyGarante);
            }
            else if (model.ProtocolVersion.HasFlag(ProtocolVersions.CTR_V8))
            {
                protocol = new CTRV8SocketProtocol(null);
                if (model.KeyC != null)
                    protocol.KEY_MANAGEMENT = StringByteHelper.StringToByteArray(model.KeyC);
            }
            else if (model.ProtocolVersion.HasFlag(ProtocolVersions.CTR_V8_PF))
            {
                protocol = new CTRV8SocketProtocol(null);
                if (model.KeyC != null)
                    protocol.KEY_MANAGEMENT = StringByteHelper.StringToByteArray(model.KeyC);
            }
            else if (model.ProtocolVersion.HasFlag(ProtocolVersions.CTR_V8_CPL))
            {
                protocol = new CTRV8SocketProtocol(null);
                if (model.KeyC != null)
                    protocol.KEY_MANAGEMENT = StringByteHelper.StringToByteArray(model.KeyC);
            }
            else if (model.ProtocolVersion.HasFlag(ProtocolVersions.CTR_V8_TS))
            {
                protocol = new CTRV8SocketProtocol(null);
                if (model.KeyC != null)
                    protocol.KEY_MANAGEMENT = StringByteHelper.StringToByteArray(model.KeyC);
            }
            else
                throw new NotImplementedException("Unsupported ProtocolVersion '" + model.ProtocolVersion.ToString() + "'");

            return protocol;
        }

        public static CTRBaseStrategy GetStrategy(IDeviceModel model)
        {
            CTRBaseProtocol protocol = GetProtocol(model);
            if (model.ProtocolVersion.HasFlag(ProtocolVersions.CTR_V2))
            {
                return new CTRV2_Socket_PF_Rx_Strategy((CTRV2SocketProtocol)protocol, new StrategyRegistry(), new CommandsContainer());
            }
            if (model.ProtocolVersion.HasFlag(ProtocolVersions.CTR_V2_PF))
            {
                return new CTRV2_Socket_PF_Rx_Strategy((CTRV2SocketProtocolPF)protocol, new StrategyRegistry(), new CommandsContainer());
            }
            if (model.ProtocolVersion.HasFlag(ProtocolVersions.CTR_V8))
            {
                return new CTRV8_Socket_Base_Rx_Strategy((CTRV8SocketProtocol)protocol, new StrategyRegistry(), new CommandsContainer());
            }
            else if (model.ProtocolVersion.HasFlag(ProtocolVersions.CTR_V8_PF))
            {
                protocol = new CTRV8SocketProtocol(null);
                protocol.KEY_MANAGEMENT = StringByteHelper.StringToByteArray(model.KeyC);
                return new CTRV8_Socket_PF_Rx_Strategy((CTRV8SocketProtocol)protocol, new StrategyRegistry(), new CommandsContainer());
            }
            else if (model.ProtocolVersion.HasFlag(ProtocolVersions.CTR_V8_CPL))
            {
                return new CTRV8_Socket_CPL_Rx_Strategy((CTRV8SocketProtocol)protocol, new StrategyRegistry(), new CommandsContainer());
            }
            else if (model.ProtocolVersion.HasFlag(ProtocolVersions.CTR_V8_TS))
            {
                return new CTRV8_Socket_Tecnosystem_Rx_Strategy((CTRV8SocketProtocol)protocol, new StrategyRegistry(), new CommandsContainer());
            }
            else
                throw new NotImplementedException("Unsupported ProtocolVersion '" + model.ProtocolVersion.ToString() + "'");
        }

        public static int GetShortFramePacketSize(IDevice device)
        {
            if (device.Model.ProtocolVersion.HasFlag(ProtocolVersions.CTR_V2))
            {
                CTRV2SocketProtocol.CTRDataPacket packet = new CTRV2SocketProtocol.CTRDataPacket();
                return packet.sizeOf();
            }
            if (device.Model.ProtocolVersion.HasFlag(ProtocolVersions.CTR_V2_PF))
            {
                CTRV2SocketProtocolPF.CTRDataPacket packet = new CTRV2SocketProtocolPF.CTRDataPacket();
                return packet.sizeOf();
            }
            else if ((device.Model.ProtocolVersion & ProtocolVersions.CTR_ANY_V8) != 0)
            {
                CTRV8SocketProtocol.CTRDataPacket packet = new CTRV8SocketProtocol.CTRDataPacket();
                return packet.sizeOf();
            }
            else
                return 142;
        }

        public static int GetLongFrameFramePacketSize(IDevice device)
        {
            if ((device.Model.ProtocolVersion & ProtocolVersions.CTR_ANY_V8) != 0)
            {
                CTRV8SocketProtocol.CTRDataPacket_TL packet = new CTRV8SocketProtocol.CTRDataPacket_TL();
                return packet.sizeOf();
            }
            else
                return 1026;
        }

        public static byte[] GetByteArray(float value)
        {
            uint uiValue = Convert.ToUInt32(value);
            return GetByteArray(uiValue);
        }

        public static byte[] GetByteArray(uint value)
        {
            byte[] bytes = new byte[3];
            for (int i = 0; i < 3; i++)
                bytes[i] = (byte)((value >> (2 - i) * 8) & 0xFF);
            return bytes;
        }

        public static int GetDecimalValueCount(float value)
        {
            return value.ToString(CultureInfo.InvariantCulture).TrimEnd('0').SkipWhile(c => c != '.').Skip(1).Count();
        }

        public static int GetDecimalValueCount(double value)
        {
            return value.ToString(CultureInfo.InvariantCulture).TrimEnd('0').SkipWhile(c => c != '.').Skip(1).Count();
        }

        public static string ToQualifiedDataDependent(this float value)
        {
            return value.ToString(CultureInfo.InvariantCulture).Replace(",", "").Replace(".", "");
        }

        public static byte[] GeneratePuk()
        {
            byte[] puk = new byte[16];

            Random autoRand = new Random();
            for (int ix = 0; ix < puk.Length; ++ix)
                puk[ix] = (byte)autoRand.Next(255);

            return puk;
        }

        public static DeviceStatus RemapStatus(byte? status)
        {
            if(!status.HasValue)
                return DeviceStatus.InError;

            if (status.Value == 0x0)
                return DeviceStatus.NotConfigured;
            else if (status.Value == 0x1)
                return DeviceStatus.Normal;
            else if (status.Value == 0x2)
                return DeviceStatus.Maintenance;
            else
                return DeviceStatus.InError;
        }

        public static byte? RemapStatus(DeviceStatus status)
        {
            if (status == DeviceStatus.NotConfigured)
                return 0x0;
            else if (status == DeviceStatus.Normal)
                return 0x1;
            else if (status == DeviceStatus.Maintenance)
                return 0x2;


            return null;
        }
    }
}
