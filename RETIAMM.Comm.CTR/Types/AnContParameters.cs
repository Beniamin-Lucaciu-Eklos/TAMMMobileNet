using DBEnum;
using RETIAMM.Common.Extensions;
using RETIAMM.Contracts.Devices;
using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Text;

namespace RETIAMM.Comm.Ctr.Types
{
    public class AnContParameters
    {
        public string AssociatedMeterSerialNumber { get; set; }
        public float? AssociatedMeterSize { get; set; }


        public Calibro ParseMeterSize()
        {
            Calibro parsedValue;

            if (AssociatedMeterSize != null)
            {
                float valueForComparison = (float)Math.Round(AssociatedMeterSize.Value, 1);
                parsedValue = Enum.GetValues(typeof(Calibro)).OfType<Calibro>().FirstOrDefault(x => x.MaxFlow() == valueForComparison);
            }
            else
                parsedValue = Calibro.Undefined;

            return parsedValue;
        }
    }
}
