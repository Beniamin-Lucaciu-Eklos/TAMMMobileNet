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
    public static class SHUCARDB
    {
        public static List<SHUCAR> LoadAll()
        {
            DataProvider dp = MultiDataProvider.GetActiveProvider();
            try
            {
                dp.AddCommand("SELECT ");
                dp.AppendCommandLine(SOrm.ToSQLSelectFields<SHUCAR>());
                dp.AppendCommandLine("FROM tblSHUCAR");
                dp.AppendCommandLine("order by IDN");
                return dp.ToList<SHUCAR>();
            }
            catch (Exception ex)
            {
                TULogger.WriteDBError(ex, dp);
                throw;
            }
        }

        public static List<SHUCAR> SearchFor(string idn, DeviceModelNames modelName)
        {
            List<SHUCAR> resultsByModel = new List<SHUCAR>();
            List<SHUCAR> results = SearchFor(idn);

            switch (modelName)
            {
                case DeviceModelNames.TECNOSYSTEM_NEXT:
                case DeviceModelNames.TECNOSYSTEM_DRONE_KOMPACT:
                    foreach (var shucar in results)
                    {
                        if (shucar.IDCARSH.TryParseAsByte() != null)
                            resultsByModel.Add(shucar);
                        else
                            TULogger.WriteError(new ArgumentNullException("Invalid IDCARSH with DESS=" + shucar.DESS + " for " + modelName.ToString() ));
                    }

                    break;

                default:
                    break;

            }

            return resultsByModel;
        }

        public static List<SHUCAR> SearchFor(string idn)
        {
            DataProvider dp = MultiDataProvider.GetActiveProvider();
            try
            {
                dp.AddCommand("SELECT ");
                dp.AppendCommandLine(SOrm.ToSQLSelectFields<SHUCAR>());
                dp.AppendCommandLine("FROM tblSHUCAR");
                dp.AppendCommandLine("WHERE IDN = @idn");
                dp.AddParameter("@idn", idn);
                return dp.ToList<SHUCAR>();
            }
            catch (Exception ex)
            {
                TULogger.WriteDBError(ex, dp);
                throw;
            }
        }

        public static SHUCAR LoadBy(string idn, string cost, string idcarsh)
        {
            DataProvider dp = MultiDataProvider.GetActiveProvider();
            try
            {
                dp.AddCommand("SELECT ");
                dp.AppendCommandLine(SOrm.ToSQLSelectFields<SHUCAR>());
                dp.AppendCommandLine("FROM tblSHUCAR");
                dp.AppendCommandLine("WHERE IDN = @idn AND COST = @cost AND IDCARSH = @idcarsh");
                dp.AddParameter("@idn", idn);
                dp.AddParameter("@cost", cost);
                dp.AddParameter("@idcarsh", idcarsh);
                return dp.ToSingle<SHUCAR>();
            }
            catch (Exception ex)
            {
                TULogger.WriteDBError(ex, dp);
                throw;
            }
        }
        public static void Save(SHUCAR shucar)
        {
            var existingItem = LoadBy(shucar.IDN, shucar.COST, shucar.IDCARSH);
            if (existingItem != null)
                Update(shucar);
            else
                Insert(shucar);
        }

        private static void Update(SHUCAR shucar)
        {
            DataProvider dp = MultiDataProvider.GetActiveProvider();
            try
            {
                dp.AddCommand(SOrm.ToSQLUpdateStatement<SHUCAR>("tblSHUCAR"));
                dp.AppendCommandLine("WHERE IDN = @idn AND COST = @cost AND IDCARSH = @idcarsh");
                dp.ExecuteFromSingle(shucar, SOrm.GetParametersName<SHUCAR>());
            }
            catch (Exception ex)
            {
                TULogger.WriteDBError(ex, dp);
                throw;
            }
        }

        private static void Insert(SHUCAR shucar)
        {
            DataProvider dp = MultiDataProvider.GetActiveProvider();
            try
            {
                dp.AddInsertCommmand<SHUCAR>("tblSHUCAR", shucar);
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
                dp.AddCommand("DELETE FROM tblSHUCAR");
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
