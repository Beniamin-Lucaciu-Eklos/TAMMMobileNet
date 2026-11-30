using SimpleOrm;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace RETIAMM.BL.Settings
{
    public class Properties
    {
        [Column("PARAM")]
        public string PARAM { get; set; }

        [Column("VALPARAM")]
        public string VALPARAM { get; set; }

        [Column("DESPARAM")]
        public string DESPARAM { get; set; }
    }
}
