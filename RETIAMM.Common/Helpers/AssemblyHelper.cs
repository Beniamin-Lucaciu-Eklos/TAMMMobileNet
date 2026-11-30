using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Reflection;
using System.Globalization;

namespace RETIAMM.Common.Helpers
{
    public static class AssemblyHelper
    {
        public static string GetCurrentVersion()
        {
            AssemblyName asmName = Assembly.GetExecutingAssembly().GetName();
            string version = string.Format(CultureInfo.InvariantCulture, "{0}.{1}", GetCurrentVersionWithoutRevision(), asmName.Version.Revision);
            return version;
        }

        public static string GetCurrentVersionWithoutRevision()
        {
            AssemblyName asmName = Assembly.GetExecutingAssembly().GetName();
            string version = string.Format(CultureInfo.InvariantCulture, "{0}.{1}.{2}", asmName.Version.Major, asmName.Version.Minor, asmName.Version.Build);
            return version;
        }
    }
}
