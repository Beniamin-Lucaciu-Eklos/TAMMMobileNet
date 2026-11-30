using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using SimpleOrm;

namespace RETIAMM.BL.Devices
{
    public class LASTL
    {
        [Load(true)]
        public string IDN { get; set; }

        [Load(true)]
        public string KOP { get; set; }

        [Load(true)]
        public string CODUTE { get; set; }

        [Load(true)]
        public string KDAT { get; set; }

        [Load(true)]
        [StringDate(8)]
        public DateTime? SDATE { get; set; }

        [Load(true)]
        [StringDate(8)]
        public DateTime? EDATE { get; set; }

        [Load(true)]
        public string RDATE { get; set; }

        [Load(true)]
        public int INSTANT { get; set; }

        [Load(true)]
        public string TYPL { get; set; }

        [Load(true)]
        public string TYPC { get; set; }

        [Load(true)]
        public int? SRCQ { get; set; }

        [Load(true)]
        public int TREC { get; set; }
    }
}
