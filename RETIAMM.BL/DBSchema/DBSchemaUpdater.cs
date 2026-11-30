using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Resources;
using System.Collections;
using System.Text.RegularExpressions;
using System.Globalization;
using System.Data;
using TUFramework.DataAccessLayer;
using RETIAMM.Common;
using RETIAMM.BL.Settings;
using System.IO;
using RETIAMM.Common.Extensions;

namespace RETIAMM.BL.DBSchema
{
    public partial class DBSchemaUpdater
    {
        private static readonly Aspect[] Aspects =
        {
            new Aspect("XMAINPROP", "VDAT", "DPARAM"),          // Aspect0
            new Aspect("XMAINPROP", "VDAT", "DPARAM"),          // Aspect1
            new Aspect("tblProperties", "DBVER", "DESPARAM")    // Aspect2
        };
        private static readonly Regex rexSqlEOCmd = new Regex(@";\s*$", RegexOptions.Multiline);
        private static readonly Regex rexIgnoreErrors = new Regex(@"^\s*@@@IgnoreErrors\s+", RegexOptions.IgnoreCase);
        private ResourceManager _resourceManager;

        public DBSchemaUpdater()
        {
            _resourceManager = new ResourceManager(typeof(DBSchemaUpdater));
        }

        public void DoIt()
        {
            try
            {
                DoIt(0);
            }
            catch (Exception ex)
            {
                TULogger.WriteError(ex);
                throw;
            }
        }

        private void DoIt(int aspectID)
        {
            TULogger.WriteInfo("Aspect {0}: Check Begin", aspectID);

            DataProvider dp = MultiDataProvider.GetActiveProvider();

            try
            {
                AdjustFiorentiniWebServiceAddress();

                Aspect aspect = Aspects[aspectID];
                int currentAspectVersion = aspect.GetVersion(dp);
                TULogger.WriteInfo("Current Version is {0}", currentAspectVersion);

                IDictionary<int, string> applicableDeltaKeys = ExtractApplicableDeltaKeys(aspectID, currentAspectVersion);
                if (applicableDeltaKeys.Count != 0)
                {
                    int targetVersion = applicableDeltaKeys.Keys.Last();
                    TULogger.WriteInfo("Starting aspect update to target Version {0}", targetVersion);

                    int lastProcessedVersion = currentAspectVersion;
                    foreach (KeyValuePair<int, string> deltaKey in applicableDeltaKeys)
                    {
                        int processingVersion = deltaKey.Key;

                        PerformPreliminariesForAspectVersion(aspectID, processingVersion);

                        if (lastProcessedVersion < processingVersion - 1)
                            TULogger.WriteWarning("Missing aspect update script(s) from v{0} to v{1}", lastProcessedVersion, processingVersion - 1);

                        TULogger.WriteInfo("Updating aspect from v{0} to v{1}", lastProcessedVersion, processingVersion);

                        dp.BeginTransaction();
                        try
                        {
                            try
                            {
                                string cmd = _resourceManager.GetString(deltaKey.Value);
                                foreach (string stm in rexSqlEOCmd.Split(cmd))
                                {
                                    Match m = rexIgnoreErrors.Match(stm);
                                    if (m.Success)
                                    {
                                        try { dp.Execute(stm.Substring(m.Index + m.Length)); }
                                        catch (Exception ex)
                                        {
                                            TULogger.WriteInfo("Ignored exception: " + ex.Message);
                                        }
                                    }
                                    else if (!string.IsNullOrWhiteSpace(stm))
                                        dp.Execute(stm);
                                }

                                dp.Commit();
                            }
                            catch (Exception ex)
                            {
                                dp.Rollback();
                                throw ex;
                            }
                        }
                        catch (Exception ex)
                        {
                            TULogger.WriteError("Aspect update pass failed - Update quitted", ex);
                            break;
                        }

                        lastProcessedVersion = processingVersion;
                    }

                    aspect.SetVersion(dp, lastProcessedVersion);

                    if (lastProcessedVersion == targetVersion)
                        TULogger.WriteInfo("Aspect schema updated to Ver {0} (target)", lastProcessedVersion);
                    else
                    {
                        TULogger.WriteError("Aspect schema updated to Ver {0}, missing target!", lastProcessedVersion);
                        throw new ArgumentException("Missing target and user unwilling to continue");
                    }
                }
                else
                {
                    TULogger.WriteInfo("Aspect schema is already up to date (Ver {0})", currentAspectVersion);
                }
            }
            finally
            {
                TULogger.WriteInfo("Aspect {0}: Check End", aspectID);
            }
        }

        private void PerformPreliminariesForAspectVersion(int aspect, int version)
        {
            if (aspect == 0 && (version == 20 || version == 22))
            {
                MergeChangeSIMAndSwitchSACAndTestCommActivitiesAgainst19();
            }

            if (aspect == 0 && version == 29)
            {
                ManageAETParamAgainst29();
            }
        }

        private void AdjustFiorentiniWebServiceAddress()
        {
            string oldServerAddress = "37.207.113.14";
            Properties serviceAddress = PropertiesDB.LoadBy(RETIAMMSettings.RETIAMMServiceAddressParam);
            if (serviceAddress != null && serviceAddress.VALPARAM.Contains(oldServerAddress))
            {
                serviceAddress.VALPARAM = serviceAddress.VALPARAM.Replace(oldServerAddress, "retiamm.fiorentini.com");
                PropertiesDB.Save(serviceAddress);
            }
        }

        private IDictionary<int, string> ExtractApplicableDeltaKeys(int AspectID, int CurrentDBVer)
        {
            Regex rexDeltaResource = new Regex("^DB" + AspectID + @"_V(\d+)$");

            IDictionary<int, string> ApplicableDeltaKeys = new SortedDictionary<int, string>();

            ResourceSet rs = _resourceManager.GetResourceSet(CultureInfo.InvariantCulture, true, true);
            for (IDictionaryEnumerator di = rs.GetEnumerator(); di.MoveNext(); )
            {
                if (di.Key is string)
                {
                    Match m = rexDeltaResource.Match((string)di.Key);
                    if (m.Success && di.Value is string)
                    {
                        int v = int.Parse(m.Groups[1].Value);
                        if (v > CurrentDBVer)
                        {
                            ApplicableDeltaKeys.Add(v, (string)di.Key);
                        }
                    }
                }
            }

            return ApplicableDeltaKeys;
        }

        private class Aspect
        {
            private string TableName;
            private string ParamName;
            private string DescrName;

            public int GetVersion(DataProvider dp)
            {
                dp.AddCommand(
                    "SELECT 1 " +
                    "FROM INFORMATION_SCHEMA.TABLES " +
                    "WHERE " +
                        "TABLE_TYPE = 'TABLE' AND " +
                        "TABLE_NAME = @TAB"
                );
                dp.AddParameter("@TAB", TableName);
                using (IDataReader dr = dp.GetDataReader())
                {
                    if (!dr.Read())
                        // La tabella non esiste, quindi assume versione 0
                        return 0;
                }

                // La tabella esiste. Prova a recuperare la versione.
                dp.AddCommand("SELECT [VALPARAM] FROM [" + TableName + "] WHERE [PARAM]=@PARAM");
                dp.AddParameter("@PARAM", ParamName);
                using (IDataReader dr = dp.GetDataReader())
                {
                    if (!dr.Read() || dr.IsDBNull(0))
                        // Non ha righe relative alla versione. Assume ancora la versione 0
                        return 0;

                    // Tentiamo la conversione della versione.
                    // Da notare che eventuali FormatException, qui, potrebbero indicare una
                    // struttura del db corrotta. Vanno quindi riportati al caller.
                    string v = dr.GetString(0);
                    return int.Parse(v);
                }
            }

            public void SetVersion(DataProvider dp, int NewVersion)
            {
                string sNewVersion = NewVersion.ToString("D4");

                dp.AddCommand(
                    "UPDATE [" + TableName + "] " +
                    "SET [VALPARAM]=@VALUE " +
                    "WHERE [PARAM]=@PARAM"
                );
                dp.AddParameter("@PARAM", ParamName);
                dp.AddParameter("@VALUE", sNewVersion);
                if (dp.Execute() <= 0)
                {
                    // Nessuna riga aggiornata. Tenta l'inserimento.
                    dp.AddCommand(
                        "INSERT INTO [" + TableName + "]([PARAM], [VALPARAM], [" + DescrName + "]) " +
                        "VALUES(@PARAM, @VALUE, 'Versione')"
                    );
                    dp.AddParameter("@PARAM", ParamName);
                    dp.AddParameter("@VALUE", sNewVersion);
                    dp.Execute();
                }
            }

            public Aspect(string TableName, string ParamName, string DescrName)
            {
                this.TableName = TableName;
                this.ParamName = ParamName;
                this.DescrName = DescrName;
            }
        }

        public static void InstallDatabaseIfMissing(string dataPath, string dataTemplatePath, string defaultDatabaseFileName)
        {
            string databasePathFileName = Path.Combine(dataPath, defaultDatabaseFileName);

            if (!File.Exists(databasePathFileName))
            {
                File.Copy(Path.Combine(dataTemplatePath, defaultDatabaseFileName),
                            Path.Combine(dataPath, defaultDatabaseFileName));
            }
        }
    }
}
