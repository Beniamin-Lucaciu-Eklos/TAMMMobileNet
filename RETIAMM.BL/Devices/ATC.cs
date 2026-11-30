using SimpleOrm;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace RETIAMM.BL.Devices
{
    public class ATC
    {
        [Load(true)]
        public string IDN { get; set; }

        [Load(true)]
        public string KATC { get; set; }

        [Load(true)]
        public short TATC { get; set; }

        [Load(true)]
        public string DESA { get; set; }
    }
}
