using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace RETIAMM.Comm.Dlms.Types.General
{
    public class DLMSScalerUnit
    {
        public DLMSScalerUnit()
        {
            this.Scaler = 1;
            this.Unit = DLMSUnit.None;
        }

        public DLMSScalerUnit(double scaler, DLMSUnit unit)
        {
            this.Scaler = scaler;
            this.Unit = unit;
        }

        public double Scaler { get; set; }

        public DLMSUnit Unit { get; set; }

        public override string ToString()
        {
            return string.Format("Scaler:{0}, Unit:{1}", this.Scaler, this.Unit);
        }
    }
}
