using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;

namespace RETIAMM.Comm.Dlms.Types.General
{
    public class DLMSImageTransferInitiateInfo
    {
        private static readonly byte[] ImageIdentifierBERHeader = { 0x04, 29 };

        public DLMSImageTransferInitiateInfo()
            : this(null, null, 0, System.DateTime.MinValue)
        {
        }

        public DLMSImageTransferInitiateInfo(byte[] kdl, byte[] hashTag, uint imageLength, System.DateTime activationDate)
        {
            this.KDL = kdl;
            this.HashTag = hashTag;
            this.ImageLength = imageLength;
            this.ActivationDate = activationDate;
        }

        public TSM.DLMS.TypedValue TypedValue
        {
            get
            {
                byte[] identifier = BuildIdentifier();
                return TSM.DLMS.TypedValue.CreateStruct(TSM.DLMS.TypedValue.CreateOctectString(identifier), TSM.DLMS.TypedValue.CreateSimple(ImageLength));
            }
        }

        public byte[] KDL { get; set; }

        public byte[] HashTag { get; set; }

        public uint ImageLength { get; set; }

        public System.DateTime ActivationDate { get; set; }

        protected virtual byte[] BuildIdentifier()
        {
            byte[] identifier = new byte[2 + KDL.Length + HashTag.Length + 5];
            TSM.DLMS.Date ad = new TSM.DLMS.Date(ActivationDate);
            ad.DayOfWeek = TSM.DLMS.DayOfWeek.NotSpecified;
            using (MemoryStream ms = new MemoryStream(identifier))
            {
                ms.Write(ImageIdentifierBERHeader, 0, ImageIdentifierBERHeader.Length);
                ms.Write(KDL, 0, KDL.Length);
                ms.Write(HashTag, 0, HashTag.Length);
                ms.Write(ad.ToByteArray(), 0, 5);
            }

            return identifier;
        }
    }
}