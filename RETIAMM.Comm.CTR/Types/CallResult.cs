using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace RETIAMM.Comm.Ctr.Types
{
    public class CallResult
    {
        public DateTime InizioUltimaSessione { get; set; }
        public DateTime FineUltimaSessione { get; set; }
        public int InCorso { get; set; }
        public int Esito { get; set; }
    }
}
