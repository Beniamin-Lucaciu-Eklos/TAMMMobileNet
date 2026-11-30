using RETIAMM.BL.Security;
using RETIAMM.Common.Extensions;
using RETIAMM.Dictionaries;
using RETIAMM.MVVM.Helpers;
using RETIAMM.Properties;
using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Text;
using System.Threading;

namespace RETIAMM.Helpers
{
    public class CultureHelper
    {
        public static void ApplyCulture(bool forInternalTest)
        {
            string cultureName = CultureNameFromISOCulture(Thread.CurrentThread.CurrentCulture.TwoLetterISOLanguageName);
            ApplyCulture(cultureName, forInternalTest);
        }

        public static void ApplyCulture(string culture, bool forInternalTest)
        {
            Thread.CurrentThread.CurrentCulture = new CultureInfo(culture);
            Thread.CurrentThread.CurrentUICulture = new CultureInfo(culture);
            RETIAMMDictionary.Compose(culture);
            ResourcesHelper.BuildCache(forInternalTest);
        }

        public static IEnumerable<string> SupportedISOLanguages()
        {
            return new string[] { "it", "en", "es" };
        }

        private static string CultureNameFromISOCulture(string isoCulture)
        {
            switch (isoCulture)
            {
                case "it":
                    return "it-IT";
                case "es":
                    return "es-ES";
                default:
                    return "en-US";
            }
        }
    }
}