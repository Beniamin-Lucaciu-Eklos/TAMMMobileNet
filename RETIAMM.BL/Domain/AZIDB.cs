using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using SimpleOrm;
using TUFramework.DataAccessLayer;
using RETIAMM.Common;

namespace RETIAMM.BL.Domain
{
    public static class AZIDB
    {
        public static bool IsArchiveEmpty()
        {
            DataProvider dp = MultiDataProvider.GetActiveProvider();
            try
            {
                dp.AddCommand("SELECT COUNT(*)");
                dp.AppendCommandLine("FROM tblAZI");
                return dp.GetSingleValue<int>() == 0;
            }
            catch (Exception ex)
            {
                TULogger.WriteDBError(ex, dp);
                throw;
            }
        }

        public static List<AZI> LoadAll()
        {
            DataProvider dp = MultiDataProvider.GetActiveProvider();
            try
            {
                dp.AddCommand("SELECT");
                dp.AppendCommandLine(SOrm.ToSQLSelectFields<AZI>());
                dp.AppendCommandLine("FROM tblAZI");
                dp.AppendCommandLine("order by IDN");
                return dp.ToList<AZI>();
            }
            catch (Exception ex)
            {
                TULogger.WriteDBError(ex, dp);
                throw;
            }
        }

        public static AZI LoadBy(string idn)
        {
            DataProvider dp = MultiDataProvider.GetActiveProvider();
            try
            {
                dp.AddCommand("SELECT");
                dp.AppendCommandLine(SOrm.ToSQLSelectFields<AZI>());
                dp.AppendCommandLine("FROM tblAZI");
                dp.AppendCommandLine("WHERE IDN = @idn");
                dp.AddParameter("@idn", idn);
                return dp.ToSingle<AZI>();
            }
            catch (Exception ex)
            {
                TULogger.WriteDBError(ex, dp);
                throw;
            }
        }

        public static List<AZI> SearchInPathFor(string idn)
        {
            DataProvider dp = MultiDataProvider.GetActiveProvider();
            try
            {
                dp.AddCommand("SELECT");
                dp.AppendCommandLine(SOrm.ToSQLSelectFields<AZI>());
                dp.AppendCommandLine("FROM tblAZI");
                dp.AppendCommandLine("WHERE IDN = @idn OR ([PATH] LIKE '%" + idn + "/%')");
                dp.AddParameter("@idn", idn);
                return dp.ToList<AZI>();
            }
            catch (Exception ex)
            {
                TULogger.WriteDBError(ex, dp);
                throw;
            }
        }

        public static void InsertOrUpdate(AZI item)
        {
            InsertOrUpdate(item, true);
        }

        public static void InsertOrUpdate(AZI item, bool inheritTransaction)
        {
            DataProvider dp = MultiDataProvider.GetActiveProvider();

            if (!inheritTransaction)
                dp.BeginTransaction();

            try
            {
                bool itemExists;

                dp.AddCommand(@"SELECT COUNT(*) FROM tblAZI");
                dp.AppendCommandLine("WHERE IDN = @IDN");
                dp.AddParameter("@IDN", item.IDN);
                itemExists = dp.GetSingleValue<int>() == 1;

                dp.ClearCommand();

                if (!itemExists)
                {
                    dp.AddCommand(SOrm.ToSQLInsertStatement<AZI>("tblAZI"));
                }
                else
                {
                    dp.AddCommand(SOrm.ToSQLUpdateStatement<AZI>("tblAZI"));
                    dp.AppendCommandLine("WHERE IDN = @IDN AND IDNEX = @IDNEX AND CODAZI = @CODAZI AND DAZ = @DAZ AND DISCO = @DISCO AND PATH = @PATH AND FCO= @FCO");
                }
                dp.ExecuteFromSingle(item, SOrm.GetParametersName<AZI>());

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

        public static void Delete(string IDN)
        {
            DataProvider dp = MultiDataProvider.GetActiveProvider();
            try
            {
                dp.AddCommand("DELETE FROM tblAZI WHERE IDN = @idn");
                dp.AddParameter("idn", IDN);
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
                dp.AddCommand("DELETE FROM tblAZI");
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


