using RETIAMM.Contracts.Devices;
using CommResources = RETIAMM.Resources.Comm.Resources;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace RETIAMM.Common.Devices
{
    public class PM1ERPower : PM1PowerLevel
    {
        private const int MinimumPowerLevel = 0;
        private const int MaximumPowerLevel = 63;

        public PM1ERPower(byte content) 
            : base(content)
        {
        }

        protected override int ComputePowerdBm()
        {
            int dBm = -30 + 2 * PowerLevel;
            return dBm;
        }

        public override string ToString()
        {
            switch (PowerLevel)
            {
                case MinimumPowerLevel:
                    return CommResources.PM1PowerLevelMinimum;

                case MaximumPowerLevel:
                    return CommResources.PM1PowerLevelMaximum;

                default:
                    return PowerdBm.ToString();
            }
        }
    }
}