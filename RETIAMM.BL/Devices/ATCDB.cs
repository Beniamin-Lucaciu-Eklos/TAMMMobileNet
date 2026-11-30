using RETIAMM.Common;
using RETIAMM.Common.Extensions;
using RETIAMM.Contracts.Devices;
using SimpleOrm;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using TUFramework.DataAccessLayer;

namespace RETIAMM.BL.Devices
{
    public static class ATCDB
    {
        public static List<ATC> LoadAll()
        {
            DataProvider dp = MultiDataProvider.GetActiveProvider();
            try
            {
                dp.AddCommand("SELECT ");
                dp.AppendCommandLine(SOrm.ToSQLSelectFields<ATC>());
                dp.AppendCommandLine("FROM tblATC");
                dp.AppendCommandLine("order by IDN");
                return dp.ToList<ATC>();
            }
            catch (Exception ex)
            {
                TULogger.WriteDBError(ex, dp);
                throw;
            }
        }

        public static List<ATC> SearchFor(string idn, DeviceModelNames modelName)
        {
            List<ATC> resultsByModel = new List<ATC>();
            List<ATC> results = SearchFor(idn);

            switch (modelName)
            {
                case DeviceModelNames.TECNOSYSTEM_NEXT:
                case DeviceModelNames.TECNOSYSTEM_DRONE_KOMPACT:
                    foreach (var atc in results)
                    {
                        if (atc.TATC.TryParseAsByte() != null)
                            resultsByModel.Add(atc);
                    }

                    break;

                default:
                    break;

            }

            return resultsByModel;
        }

        public static List<ATC> SearchFor(string idn)
        {
            DataProvider dp = MultiDataProvider.GetActiveProvider();
            try
            {
                dp.AddCommand("SELECT ");
                dp.AppendCommandLine(SOrm.ToSQLSelectFields<ATC>());
                dp.AppendCommandLine("FROM tblATC");
                dp.AppendCommandLine("WHERE IDN = @idn");
                dp.AddParameter("@idn", idn);
                return dp.ToList<ATC>();
            }
            catch (Exception ex)
            {
                TULogger.WriteDBError(ex, dp);
                throw;
            }
        }

        public static ATC LoadBy(string idn, string katc)
        {
            DataProvider dp = MultiDataProvider.GetActiveProvider();
            try
            {
                dp.AddCommand("SELECT ");
                dp.AppendCommandLine(SOrm.ToSQLSelectFields<ATC>());
                dp.AppendCommandLine("FROM tblATC");
                dp.AppendCommandLine("WHERE IDN = @idn AND KATC = @katc");
                dp.AddParameter("@idn", idn);
                dp.AddParameter("@katc", katc);
                return dp.ToSingle<ATC>();
            }
            catch (Exception ex)
            {
                TULogger.WriteDBError(ex, dp);
                throw;
            }
        }
        public static void Save(ATC atc)
        {
            var existingItem = LoadBy(atc.IDN, atc.KATC);
            if (existingItem != null)
                Update(atc);
            else
                Insert(atc);
        }

        private static void Update(ATC atc)
        {
            DataProvider dp = MultiDataProvider.GetActiveProvider();
            try
            {
                dp.AddCommand(SOrm.ToSQLUpdateStatement<ATC>("tblATC"));
                dp.AppendCommandLine(@"WHERE IDN = @IDN AND katc = @katc");
                dp.ExecuteFromSingle(atc, SOrm.GetParametersName<ATC>());
            }
            catch (Exception ex)
            {
                TULogger.WriteDBError(ex, dp);
                throw;
            }
        }

        private static void Insert(ATC atc)
        {
            DataProvider dp = MultiDataProvider.GetActiveProvider();
            try
            {
                dp.AddInsertCommmand<ATC>("tblATC", atc);
                dp.Execute();
            }
            catch (Exception ex)
            {
                TULogger.WriteDBError(ex, dp);
                throw;
            }
        }

        public static void DeleteAll()
        {
            DataProvider dp = MultiDataProvider.GetActiveProvider();
            try
            {
                dp.AddCommand("DELETE FROM tblATC");
                dp.Execute();
            }
            catch (Exception ex)
            {
                TULogger.WriteDBError(ex, dp);
                throw;
            }
        }
    }
}
