using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace RETIAMM.Comm.Modbus.Types.FIO.MiniDL
{
    [Flags]
    public enum MiniDLDigitalInputValueFlags : ushort
    {
        DigitalInput1Status = 0x1,
        DigitalInput2Status = 0x2,
    }

    public class MiniDLDigitalInputValue
    {
        public MiniDLDigitalInputValue()
        {
        }

        public MiniDLDigitalInputValue(MiniDLDigitalInputValueFlags content)
        {
            this.Content = content;
        }

        public MiniDLDigitalInputValueFlags Content { get; set; }

        public bool DigitalInput1Status { get { return this.Content.HasFlag(MiniDLDigitalInputValueFlags.DigitalInput1Status); } }

        public bool DigitalInput2Status { get { return this.Content.HasFlag(MiniDLDigitalInputValueFlags.DigitalInput2Status); } }
    }
}