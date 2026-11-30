using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using SimpleOrm;
using TUFramework.DataAccessLayer;
using RETIAMM.Common;

namespace RETIAMM.BL.Devices
{
    public class EVEDB
    {
        public static List<EVE> LoadAll()
        {
            DataProvider dp = MultiDataProvider.GetActiveProvider();
            try
            {
                dp.AddCommand("SELECT ");
                dp.AppendCommandLine(SOrm.ToSQLSelectFields<EVE>());
                dp.AppendCommandLine("FROM tblEVE  ");
                dp.AppendCommandLine("order by IDN");
                return dp.ToList<EVE>();
            }
            catch (Exception ex)
            {
                TULogger.WriteDBError(ex, dp);
                throw;
            }
        }

        public static EVE LoadBy(string idn, string codeve, string codute, DateTime dte, string hxc, int idl)
        {
            DataProvider dp = MultiDataProvider.GetActiveProvider();
            try
            {
                dp.AddCommand("SELECT ");
                dp.AppendCommandLine(SOrm.ToSQLSelectFields<EVE>());
                dp.AppendCommandLine("FROM tblEVE  ");
                dp.AppendCommandLine("WHERE 1 = 1 ");
                dp.AppendCommandLine("AND IDN = @idn ");
                dp.AddParameter("@idn", idn);
                dp.AppendCommandLine("AND CODEVE = @codeve ");
                dp.AddParameter("@codeve", codeve);
                dp.AppendCommandLine("AND CODUTE = @codute ");
                dp.AddParameter("@codute", codute);
                dp.AppendCommandLine("AND DTE = @dte ");
                dp.AddParameter("@dte", dte.PackDateTime());
                dp.AppendCommandLine("AND HXC = @hxc ");
                dp.AddParameter("@hxc", hxc);
                dp.AppendCommandLine("AND IDL = @idl ");
                dp.AddParameter("@idl", idl);
                dp.AppendCommandLine("order by IDN");
                return dp.ToSingle<EVE>();
            }
            catch (Exception ex)
            {
                TULogger.WriteDBError(ex, dp);
                throw;
            }
        }

        public static IList<EVE> SearchFor(string IDN)
        {
            DataProvider dp = MultiDataProvider.GetActiveProvider();
            try
            {
                dp.AddCommand("SELECT ");
                dp.AppendCommandLine(SOrm.ToSQLSelectFields<EVE>());
                dp.AppendCommandLine("FROM tblEVE  ");
                dp.AppendCommandLine("WHERE 1 = 1 ");
                if (!string.IsNullOrEmpty(IDN))
                {
                    dp.AppendCommandLine("AND IDN = @idn ");
                    dp.AddParameter("@idn", IDN);
                }
                dp.AppendCommandLine("order by IDN");
                return dp.ToList<EVE>();
            }
            catch (Exception ex)
            {
                TULogger.WriteDBError(ex, dp);
                throw;
            }
        }

        public static void InsertOrUpdate(EVE item)
        {
            DataProvider dp = MultiDataProvider.GetActiveProvider();
            try
            {
                bool itemExists = LoadBy(item.IDN, item.CODEVE, item.CODUTE, item.DTE, item.HXC, item.IDL) != null;
           
                if (!itemExists)
                    dp.AddInsertCommmand<EVE>("tblEVE", item);
                else
                    dp.AddUpdateByMultipleKeyCommmand("tblEVE", item, "IDN", "CODEVE", "CODUTE", "DTE", "HXC", "IDL");

                dp.Execute();
            }
            catch (Exception ex)
            {
                TULogger.WriteDBError(ex, dp);
                throw;
            }
        }

        public static void Delete(string IDN, string codeve, string codute, DateTime dte, string hxc, int idl)
        {
            DataProvider dp = MultiDataProvider.GetActiveProvider();
            try
            {
                dp.AddCommand("DELETE FROM tblEVE WHERE IDN = @idn ");
                dp.AddParameter("idn", IDN);
                dp.AppendCommandLine("AND CODEVE = @codeve ");
                dp.AddParameter("@codeve", codeve);
                dp.AppendCommandLine("AND CODUTE = @codute ");
                dp.AddParameter("@codute", codute);
                dp.AppendCommandLine("AND DTE = @dte ");
                dp.AddParameter("@dte", dte.PackDateTime());
                dp.AppendCommandLine("AND HXC = @hxc ");
                dp.AddParameter("@hxc", hxc);
                dp.AppendCommandLine("AND IDL = @idl ");
                dp.AddParameter("@idl", idl);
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