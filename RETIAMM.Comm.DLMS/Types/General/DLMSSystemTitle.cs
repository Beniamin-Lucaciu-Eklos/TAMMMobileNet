using RETIAMM.Contracts.Devices;
using RETIAMM.Contracts.IValue;
using RETIAMM.Common.Extensions;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using RETIAMM.Common.Devices;
using RETIAMM.Common.IValue;
using RETIAMM.Contracts.Comm.Layers;
using RETIAMM.Contracts.WorkOrder;

namespace RETIAMM.Comm.Dlms.Types.General
{
    public class DLMSSystemTitle : LdnSystemTitle
    {
        private byte[] _content;
        private byte[] _bytesSerialNumber;
        private byte _byteVersion;
        private byte _byteType;
        private byte[] _bytesManufacturerID;

        public override void SetValue(string ldn)
        {
            _content = new byte[8];

            if (ldn != null && ldn.Length == 16)
            {
                byte[] bytesLdn = ASCIIEncoding.ASCII.GetBytes(ldn);

                int iContent = 8;

                for (int i = 4; i < 16;)
                {
                    _content[--iContent] = (byte)((ldn[i++] - 0x30) << 4);
                    _content[iContent] |= (byte)((ldn[i++] - 0x30) & 0x0f);
                }

                ushort fi = (ushort)(((((ldn[0] & 0x3f) << 5) | (ldn[1] & 0x3f)) << 5) | (ldn[2] & 0x3f));
                _content[--iContent] = (byte)(fi >> 8);
                _content[--iContent] = (byte)(fi & 0xff);

                _bytesManufacturerID = new byte[] { _content[0], _content[1] };
                _bytesSerialNumber = new byte[] { _content[2], _content[3], _content[4], _content[5] };
                _byteVersion = _content[6];
                _byteType = _content[7];

            }

            base.SetValue(ldn);
        }

        public static string ToLDN(byte[] SystemTitle)
        {
            int mid = (SystemTitle[1] << 8) | (SystemTitle[0]);
            StringBuilder sb = new StringBuilder(16);
            sb.Append((char)(((mid >> 10) & 0x1F) + 64));
            sb.Append((char)(((mid >> 5) & 0x1F) + 64));
            sb.Append((char)((mid & 0x1F) + 64));
            sb.Append('*');

            string HexAlphabet = "0123456789ABCDEF";
            sb.Append(HexAlphabet[(int)(SystemTitle[7] >> 4)]);
            sb.Append(HexAlphabet[(int)(SystemTitle[7] & 0xF)]);
            sb.Append(HexAlphabet[(int)(SystemTitle[6] >> 4)]);
            sb.Append(HexAlphabet[(int)(SystemTitle[6] & 0xF)]);
            sb.Append(HexAlphabet[(int)(SystemTitle[5] >> 4)]);
            sb.Append(HexAlphabet[(int)(SystemTitle[5] & 0xF)]);
            sb.Append(HexAlphabet[(int)(SystemTitle[4] >> 4)]);
            sb.Append(HexAlphabet[(int)(SystemTitle[4] & 0xF)]);
            sb.Append(HexAlphabet[(int)(SystemTitle[3] >> 4)]);
            sb.Append(HexAlphabet[(int)(SystemTitle[3] & 0xF)]);
            sb.Append(HexAlphabet[(int)(SystemTitle[2] >> 4)]);
            sb.Append(HexAlphabet[(int)(SystemTitle[2] & 0xF)]);
            return sb.ToString();
        }

        public static implicit operator byte[] (DLMSSystemTitle systemTitle)
        {
            return systemTitle._content;
        }
    }
}
