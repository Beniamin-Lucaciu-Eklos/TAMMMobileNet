using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using RETIAMM.Common.Extensions;
using System.Globalization;

namespace RETIAMM.Comm.IEC21.Helpers
{
    public static class IEC21Helper
    {
        public const char IECFieldsSeparator = '*';
        public const int MajorMetersitFirmwareVersion191 = 191;

        public static int GetMajorFromMetersitFirmwareVersion(string firmwareVersion)
        {
            int major = firmwareVersion.SubstringSafe(1, 3).With(x => x.TryParseAsUshort(CultureInfo.InvariantCulture) ?? 0);
            return major;
        }
    }
}
