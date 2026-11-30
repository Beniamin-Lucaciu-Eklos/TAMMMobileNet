using RETIAMM.Common;
using RETIAMM.Common.Extensions;
using RETIAMM.Contracts;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace RETIAMM.Comm.Enigma.Types
{
    public class EnigmaDateTime
    {
        public const int TwoThousand = 2000;

        public EnigmaDateTime(byte[] data)
        {
            Initialize(data);
        }

        private void Initialize(byte[] data)
        {
            byte[] byDateTime = data.Skip(10).Take(4).ToArray();
            if (BitConverter.IsLittleEndian)
                Array.Reverse(byDateTime);

            uint secondsFrom1970 = BitConverter.ToUInt32(byDateTime, 0);

            Value = secondsFrom1970.UnixSecondsToLocalTime();
        }

        public DateTime Value { get; private set; }

        public KnownTimeZoneValues TimeZone { get; private set; }

        public override string ToString()
        {
            try
            {
                return Value.ToString();
            }
            catch (Exception ex)
            {
                TULogger.WriteError(ex);
                return base.ToString();
            }
        }
    }
}
