using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using SimpleOrm;

namespace RETIAMM.BL.Domain
{
    public class AZI
    {
        [Load(true)]
        public string IDN { get; set; }

        [Load(true)]
        public string IDNEX { get; set; }

        [Load(true)]
        public string CODAZI { get; set; }

        [Load(true)]
        public string DAZ { get; set; }

        [Load(true)]
        public string DISCO { get; set; }

        [Load(true)]
        public string PATH { get; set; }

        [Load(true)]
        [StringBool()]
        public bool FCO { get; set; }
    }
}
