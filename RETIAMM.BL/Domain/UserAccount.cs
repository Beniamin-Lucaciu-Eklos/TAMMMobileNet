using SimpleOrm;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace RETIAMM.BL.Domain
{
    public class UserAccount
    {
        [Load(true)]
        public string USNACCOUNT { get; set; }
        [Load(true)]
        public string IDN { get; set; }
        [Load(true)]
        public string USN { get; set; }
    }
}
