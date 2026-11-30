using RETIAMM.Common;
using RETIAMM.Common.Extensions;
using SimpleOrm;
using System;
using System.Collections.Generic;
using System.Linq;
using TUFramework.DataAccessLayer;

namespace RETIAMM.BL.Settings
{
    public static class CFGNEGDB
    {
        public static string DefaultStartOfConventionalGasDayParam = "OFG";
        public const string InfiniteTrialDate = "99999999";

        public static List<CFGNEG> SearchFor(string idn)
        {
            DataProvider dp = MultiDataProvider.GetActiveProvider();
            try
            {
                dp.AddCommand("SELECT ");
                dp.AppendCommandLine(SOrm.ToSQLSelectFields<CFGNEG>());
                dp.AppendCommandLine("FROM tblCFGNEG");
                dp.AppendCommandLine("WHERE IDN =@IDN");
                dp.AddParameter("IDN", idn);

                return dp.ToList<CFGNEG>();

            }
            catch (Exception ex)
            {
                TULogger.WriteDBError(ex, dp);
                throw;
            }
        }

        public static CFGNEG LoadBy(string idn, string param)
        {
            DataProvider dp = MultiDataProvider.GetActiveProvider();
            try
            {
                dp.AddSelectByKeyCommmand<CFGNEG>("tblCFGNEG", idn, "PARAM", param);
                return dp.ToSingle<CFGNEG>();
            }
            catch (Exception ex)
            {
                TULogger.WriteDBError(ex, dp);
                throw;
            }
        }

        public static void Save(CFGNEG cfgneg)
        {
            Save(cfgneg, true);
        }

        public static void Save(CFGNEG cfgneg, bool inheritTransaction)
        {
            DataProvider dp = MultiDataProvider.GetActiveProvider();

            if (!inheritTransaction)
                dp.BeginTransaction();
            try
            {
                CFGNEG existingItem = LoadBy(cfgneg.IDN, cfgneg.PARAM);
                if (existingItem == null)
                {
                    dp.AddInsertCommmand("tblCFGNEG", cfgneg);
                }
                else
                {
                    dp.AddUpdateByMultipleKeyCommmand("tblCFGNEG", cfgneg, "IDN", "PARAM");
                }
                dp.Execute();

                if (!inheritTransaction)
                    dp.Commit();
            }
            catch (Exception ex)
            {
                if (!inheritTransaction)
                    dp.Rollback();

                TULogger.WriteDBError(ex, dp);
                throw;
            }
        }

        public static void DeleteAll()
        {
            DataProvider dp = MultiDataProvider.GetActiveProvider();
            try
            {
                dp.AddCommand("DELETE FROM tblCFGNEG");
                dp.Execute();
            }
            catch (Exception ex)
            {
                TULogger.WriteDBError(ex, dp);
                throw;
            }
        }

        private static Dictionary<string, List<string>> _authorizedSoftwareModules = new Dictionary<string, List<string>>();

        public static List<string> CachedAuthorizedSoftwareModules(string idn)
        {
            if (!_authorizedSoftwareModules.ContainsKey(idn))
            {
                if (!Contracts.RETIAMMDebug.DEBUG_ENABLE_ALL_SOFTWARE_MODULES)
                {
                    _authorizedSoftwareModules.Add(idn, CFGNEGDB.SearchFor(idn)
                                                        .Where(x => KnownSoftwareModules.Instance.Contains(x.PARAM) && x.VALPARAM == true.BoolToXString())
                                                        .Select(x => x.PARAM).ToList());
                }
                else
                {
                    _authorizedSoftwareModules.Add(idn, KnownSoftwareModules.Instance.ToList());
                }
            }

            return _authorizedSoftwareModules[idn];
        }

        public static bool WorkForceWFACodeValid(string wfaCode)
        {
            const string EnabledCoreCode = "fewew34rf34f3434c4crt3cf34cfc34cf34!2132133z21?==818w2110";
            const string EnabledFiorentiniCode = "0571DgTw34ro=pKlJxxRRtttf478gf38(=210dsw0d0hgte763341!!===g1";

            return wfaCode == EnabledFiorentiniCode
                    || wfaCode == EnabledCoreCode;
        }

        public static TimeSpan GetDefaultStartOfConventionalGasDay(string idn)
        {
            CFGNEG cfgneg = CFGNEGDB.LoadBy(idn, DefaultStartOfConventionalGasDayParam);
            int hours;
            return int.TryParse(cfgneg.With(x => x.VALPARAM), out hours) ? TimeSpan.FromHours(hours) : new TimeSpan(6, 0, 0);
        }

        public static bool IsSacModuleEnabled(string idn)
        {
            return IsSoftwareModuleEnabled(idn, KnownSoftwareModules.MS1);
        }

        public static bool IsDroneKompactModuleEnabled(string idn)
        {
            return IsSoftwareModuleEnabled(idn, KnownSoftwareModules.FDK);
        }

        public static bool IsWorkForceModuleEnabled(string idn)
        {
            return IsSoftwareModuleEnabled(idn, KnownSoftwareModules.WFM);
        }

        public static bool IsDataReadingsModuleEnabled(string idn)
        {
            return IsSoftwareModuleEnabled(idn, KnownSoftwareModules.DIS);
        }

        public static bool IsDiagnosticsOutputModuleEnabled(string idn)
        {
            return IsSoftwareModuleEnabled(idn, KnownSoftwareModules.MDO);
        }

        private static bool IsSoftwareModuleEnabled(string idn, string module)
        {
            CFGNEG cfgNeg = LoadBy(idn, module);
            bool moduleEnabled = cfgNeg.With(x => x.VALPARAM) == true.BoolToXString();
            return moduleEnabled;
        }
    }
}