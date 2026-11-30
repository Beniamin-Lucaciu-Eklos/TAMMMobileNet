using SimpleOrm;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace RETIAMM.BL.Devices
{
    public class SHUCAR
    {
        [Load(true)]
        public string IDN { get; set; }

        [Load(true)]
        public string COST { get; set; }

        [Load(true)]
        public string IDCARSH { get; set; }

        [Load(true)]
        public string DESS { get; set; }
    }
}
