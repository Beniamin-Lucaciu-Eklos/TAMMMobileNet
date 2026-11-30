using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace RETIAMM.Contracts.Devices
{
    public class ManualCommunicationParameters
    {
        private byte? _pushSetupIndex;
        private ushort? _delay;

        public ManualCommunicationParameters()
        {
            _pushSetupIndex = null;
            _delay = null;
        }

        public byte? pushSetupIndex
        {
            get { return _pushSetupIndex; }
            set { _pushSetupIndex = value; }
        }

        public ushort? delay
        {
            get { return _delay; }
            set { _delay = value; }
        }
    }
}
