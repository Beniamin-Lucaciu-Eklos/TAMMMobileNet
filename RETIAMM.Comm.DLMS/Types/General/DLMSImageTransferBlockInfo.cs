using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;

namespace RETIAMM.Comm.Dlms.Types.General
{
    public class DLMSImageTransferBlockInfo
    {
        public DLMSImageTransferBlockInfo()
            : this(0, null)
        {
        }

        public DLMSImageTransferBlockInfo(uint blockNumber, byte[] block)
        {
            this.BlockNumber = blockNumber;
            this.Block = block;
        }

        public TSM.DLMS.TypedValue TypedValue
        {
            get
            {
                return TSM.DLMS.TypedValue.CreateStruct(TSM.DLMS.TypedValue.CreateSimple(BlockNumber), TSM.DLMS.TypedValue.CreateOctectString(Block));
            }
        }

        public uint BlockNumber { get; set; }

        public byte[] Block { get; set; }
    }
}