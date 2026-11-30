using System;
using RETIAMM.Comm.Ctr.HAL.Protocols;
using RETIAMM.Contracts.Devices;
using System.Collections.Generic;
using System.Text;
using RETIAMM.Contracts.Comm.Layers;

namespace RETIAMM.Comm.Ctr.Attributes
{
    public abstract class AutoConnectDestinationListAttribute : CtrFieldBase<RemoteClient>
    {
        public AutoConnectDestinationListAttribute(CTRObj objID, IDevice device, MicroOperationParam supportedMicroOpeParam, ModelParam[] supportedModelParams)
            : base(objID, device, supportedMicroOpeParam, supportedModelParams)
        {
        }

        protected override string BuildDescriptiveValue(IDeviceValues values)
        {
            // TODO verify format
            StringBuilder sb = new StringBuilder();
            sb.Append(string.Format("Type={0}", this.Value.Type));
            if (this.Value.IPAddress != null)
                sb.Append(string.Format(", IP={0}", this.Value.IPAddress));
            if (this.Value.Port != null)
                sb.Append(string.Format(", Port={0}", this.Value.Port));
            if (this.Value.Telephone != null)
                sb.Append(string.Format(", Tel={0}", this.Value.IPAddress));
            return sb.ToString();
        }

        public override RemoteClient Value { get; protected set; }

        public override CTRWriteModes WriteMode
        {
            get
            {
                return CTRWriteModes.Register;
            }
        }

        protected byte[] RemoteClientToByteArray(RemoteClient value, ProtocolVersions protocolVersion, bool isEcor3)
        {
            List<byte> result = new List<byte>();

            if ((Device.Model.ProtocolVersion & ProtocolVersions.CTR_ANY_V8) != 0)
            {
                switch (value.Type)
                {
                    case CommunicationTypes.None:
                        result.Add(0);
                        break;

                    case CommunicationTypes.GPRS:
                        result.Add(isEcor3 ? (byte)3 : (byte)4);
                        result.Add(isEcor3 ? (byte)0x81 : (byte)1);
                        if (string.IsNullOrEmpty(value.IPAddress))
                        {
                            result.Add(0);
                            result.Add(0);
                            result.Add(0);
                            result.Add(0);
                        }
                        else
                        {
                            string[] ipAddress = value.IPAddress.Split('.');
                            result.Add(Convert.ToByte(ipAddress[0]));
                            result.Add(Convert.ToByte(ipAddress[1]));
                            result.Add(Convert.ToByte(ipAddress[2]));
                            result.Add(Convert.ToByte(ipAddress[3]));
                        }
                        if (string.IsNullOrEmpty(value.Port))
                        {
                            result.Add(0);
                            result.Add(0);
                        }
                        else
                        {
                            ushort port = ushort.Parse(value.Port);
                            result.Add((byte)((port >> 8) & 0xff));
                            result.Add((byte)((port) & 0xff));
                        }
                        break;

                    case CommunicationTypes.GSM:
                        result.Add(2);
                        byte[] telnumber = Encoding.ASCII.GetBytes(value.Telephone);

                        for (int i = 0; i < Math.Min(14, telnumber.Length); i++)
                            result.Add(telnumber[i]);

                        break;

                    default:
                        break;
                }
            }
            else if ((protocolVersion & ProtocolVersions.CTR_ANY_V2) != 0)
            {
                switch (value.Type)
                {
                    case CommunicationTypes.None:
                        result.Add(0);
                        break;

                    case CommunicationTypes.GPRS:
                        result.Add(4);
                        // result.Add(1);
                        if (string.IsNullOrEmpty(value.IPAddress))
                        {
                            result.Add(0);
                            result.Add(0);
                            result.Add(0);
                            result.Add(0);
                        }
                        else
                        {
                            string[] ipAddress = value.IPAddress.Split('.');
                            for (int i = 0; i < 14; i++)
                                result.Add(0);

                            result.Add(Convert.ToByte(ipAddress[0]));
                            result.Add(Convert.ToByte(ipAddress[1]));
                            result.Add(Convert.ToByte(ipAddress[2]));
                            result.Add(Convert.ToByte(ipAddress[3]));
                        }
                        if (string.IsNullOrEmpty(value.Port))
                        {
                            result.Add(0);
                            result.Add(0);
                        }
                        else
                        {
                            ushort port = ushort.Parse(value.Port);
                            result.Add((byte)((port >> 8) & 0xff));
                            result.Add((byte)((port) & 0xff));
                        }
                        break;

                    case CommunicationTypes.GSM:
                        result.Add(2);
                        byte[] telnumber = Encoding.ASCII.GetBytes(value.Telephone);

                        for (int i = 0; i < Math.Min(20, telnumber.Length); i++)
                            result.Add(telnumber[i]);

                        break;

                    default:
                        break;
                }
            }
            else
                throw new NotImplementedException("Unsupported ProtocolVersion '" + protocolVersion + "' for Tel Attribute");

            return result.ToArray();
        }
    }
}