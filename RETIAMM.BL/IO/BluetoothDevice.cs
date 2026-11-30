using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace RETIAMM.BL.IO
{
    public class BluetoothDevice
    {
        public string Name { get; set; }
        public string DeviceID { get; set; }

        public override string ToString()
        {
            return string.Format("{0} {1}", Name, DeviceID);
        }
    }
}
