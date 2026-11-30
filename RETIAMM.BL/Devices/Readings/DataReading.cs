using DBEnum;
using RETIAMM.Contracts.Devices;
using SimpleOrm;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace RETIAMM.BL.Devices.Readings
{
    public class DataReading
    { 
        [Load(true)]
        [IdentityColumn()]
        public long IDT { get; set; }

        [Load(true)]
        public string XmlContent { get; set; }

        [Load(true)]
        public DataReadingsTypes Type { get; set; }

        [Load(true)]
        [StringDate(14)]
        public DateTime SDATE { set; get; }

        [Load(true)]
        [StringDate(14)]
        public DateTime EDATE { set; get; }

        [Load(true)]
        [StringBool()]
        public bool FUploadOnServer { get; set; }
    }
}
