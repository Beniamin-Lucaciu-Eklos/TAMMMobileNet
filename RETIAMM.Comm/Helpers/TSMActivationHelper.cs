using RETIAMM.Common;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Cryptography;
using System.Text;
using System.Text.RegularExpressions;

namespace RETIAMM.Comm.Helpers
{
    public static class TSMActivationHelper
    {
        public const int ActivationKeyMaxLength = 32;

        private static readonly byte[] Key = new byte[]
                                                        {
                                                         0x10, 0xd3, 0x73, 0xc2, 0xf6, 0xca, 0xe0, 0xdf, 0x37, 0x6d, 0x6b, 0xb9, 0x75, 0xab, 0x11, 0x98,
                                                         0xaf, 0x2e, 0x7b, 0xb1, 0xce, 0x5a, 0xe0, 0x65, 0x55, 0x19, 0xb0, 0x74, 0x19, 0x6a, 0xf7, 0xd3,
                                                         0x3e, 0x01, 0x6b, 0xaf, 0xb4, 0xa8, 0x72, 0x0b, 0xe8, 0xa3, 0xd0, 0x75, 0x22, 0x99, 0x1e, 0xfd,
                                                         0x1b, 0xf2, 0xc4, 0xa6, 0x29, 0x47, 0xb6, 0x82, 0xfb, 0x29, 0x79, 0xf5, 0xaa, 0x19, 0x0c, 0x62,
                                                         0x8a, 0x1e, 0x9b, 0xf5, 0x82, 0xe6, 0x91, 0x42, 0x25, 0x19, 0xcc, 0xdf, 0xbf, 0x16, 0x8f, 0xb2,
                                                         0x11, 0x48, 0x74, 0x8c, 0x1a, 0x3f, 0x5b, 0x43, 0x12, 0xe3, 0x12, 0x5f, 0xd6, 0x2b, 0x27, 0xdb,
                                                         0xad, 0xc0, 0x84, 0x56, 0xd4, 0x34, 0x99, 0xa6, 0x5a, 0x84, 0x48, 0xa2, 0x9c, 0x95, 0x85, 0x02,
                                                         0x83, 0x0c, 0x94, 0xc5, 0x1e, 0x56, 0xc7, 0xa3, 0x4c, 0x74, 0x50, 0xd8, 0xa5, 0xc0, 0x5b, 0x82
                                                        };
        private const byte HandHeldMode = 0x48;

        public static byte[] GetNodeID()
        {
            using (MD5 md5Hash = MD5.Create())
            {
                byte[] systemID = TSM.Version.SystemID;
                int lenSystemID = Buffer.ByteLength(systemID);
                int lenKey = Buffer.ByteLength(Key);

                byte[] dataForHash = new byte[lenSystemID + lenKey];
                Buffer.BlockCopy(systemID, 0, dataForHash, 0, lenSystemID);
                Buffer.BlockCopy(Key, 0, dataForHash, lenSystemID, lenKey);
                byte[] hash = md5Hash.ComputeHash(dataForHash);

                byte[] nodeID = new byte[lenSystemID + Buffer.ByteLength(hash)];
                Buffer.BlockCopy(systemID, 0, nodeID, 0, lenSystemID);
                Buffer.BlockCopy(hash, 0, nodeID, lenSystemID, Buffer.ByteLength(hash));

                return nodeID;
            }
        }

        public static bool IsTSMActivated()
        {
            try
            {
                using (new TSM.Buffer(1, 0, 0))
                {
                    return true;
                };
            }
            catch
            {
                return false;
            }
        }

        public static void Activate(string activationKey)
        {
            Regex rexHex = new Regex(@"[\s:-]*([0-9abcdef]{2})", RegexOptions.IgnoreCase);

            byte[] act = new byte[16];

            int i = 0;
            for (Match m = rexHex.Match(activationKey); m.Success; m = m.NextMatch())
            {
                act[i++] = byte.Parse(m.Captures[0].Value, System.Globalization.NumberStyles.HexNumber);
            }

            TSM.Version.SaveActivationKey(HandHeldMode, act);
        }

        public static void DeleteActivation()
        {
            TSM.Version.DeleteActivationKey();
        }

        public static byte[] GetActivationKey()
        {
            return TSM.Version.ActivationKey;
        }
    }
}
