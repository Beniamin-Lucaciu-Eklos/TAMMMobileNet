using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using SimpleOrm;

namespace RETIAMM.BL.Settings
{
    public class CFGNEG
    {
        [Load(true)]
        public string IDN { get; set; }
        [Load(true)]
        public string PARAM { get; set; }
        [Load(true)]
        public string VALPARAM { get; set; }
        [Load(true)]
        [StringBool()]
        public bool FASYNC { get; set; }

        public override string ToString()
        {
            return string.Format("IDN:{0}, PARAM:{1}, VALPARAM:{2}", IDN, PARAM, VALPARAM);
        }
    }
}
