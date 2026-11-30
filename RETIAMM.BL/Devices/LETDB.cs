using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using SimpleOrm;
using TUFramework.DataAccessLayer;
using RETIAMM.Common;

namespace RETIAMM.BL.Devices
{
    public class LETDB
    {
        public static List<LET> LoadAll()
        {
            DataProvider dp = MultiDataProvider.GetActiveProvider();
            try
            {
                dp.AddCommand("SELECT ");
                dp.AppendCommandLine(SOrm.ToSQLSelectFields<LET>());
                dp.AppendCommandLine("FROM tblLET  ");
                dp.AppendCommandLine("order by IDN");
                return dp.ToList<LET>();
            }
            catch (Exception ex)
            {
                TULogger.WriteDBError(ex, dp);
                throw;
            }
        }

        public static LET LoadBy(string idn, string codute, DateTime dtcl, string typl, string tle, int idl)
        {
            DataProvider dp = MultiDataProvider.GetActiveProvider();
            try
            {
                dp.AddCommand("SELECT ");
                dp.AppendCommandLine(SOrm.ToSQLSelectFields<LET>());
                dp.AppendCommandLine("FROM tblLET  ");
                dp.AppendCommandLine("WHERE 1 = 1 ");
                dp.AppendCommandLine("AND IDN = @idn ");
                dp.AddParameter("@idn", idn);
                dp.AppendCommandLine("AND CODUTE = @codute ");
                dp.AddParameter("@codute", codute);
                dp.AppendCommandLine("AND DTCL = @dtcl ");
                dp.AddParameter("@dtcl", dtcl.PackDateTime());
                dp.AppendCommandLine("AND TYPL = @typl ");
                dp.AddParameter("@typl", typl);
                dp.AppendCommandLine("AND TLE = @tle ");
                dp.AddParameter("@tle", tle);
                dp.AppendCommandLine("AND IDL = @idl ");
                dp.AddParameter("@idl", idl);
                return dp.ToSingle<LET>();
            }
            catch (Exception ex)
            {
                TULogger.WriteDBError(ex, dp);
                throw;
            }
        }

        public static IList<LET> SearchFor(string IDN, DateTime? from, DateTime? to)
        {
            DataProvider dp = MultiDataProvider.GetActiveProvider();
            try
            {
                dp.AddCommand("SELECT ");
                dp.AppendCommandLine(SOrm.ToSQLSelectFields<LET>());
                dp.AppendCommandLine("FROM tblLET  ");
                dp.AppendCommandLine("WHERE 1 = 1 ");
                if (!string.IsNullOrEmpty(IDN))
                {
                    dp.AppendCommandLine("AND IDN = @idn ");
                    dp.AddParameter("@idn", IDN);
                }
                if (from.HasValue)
                {
                    dp.AppendCommandLine("AND DTCL >= @from ");
                    dp.AddParameter("@from", from.PackDateTime());
                }
                if (to.HasValue)
                {
                    dp.AppendCommandLine("AND DTCL <= @to ");
                    dp.AddParameter("@to", to.PackDateTime());
                }
                dp.AppendCommandLine("order by IDN");
                return dp.ToList<LET>();
            }
            catch (Exception ex)
            {
                TULogger.WriteDBError(ex, dp);
                throw;
            }
        }

        public static void InsertOrUpdate(LET item)
        {

            DataProvider dp = MultiDataProvider.GetActiveProvider();
            try
            {
                bool itemExists;

                dp.AddCommand(@"SELECT COUNT(*) FROM tblLET");
                dp.AppendCommandLine("WHERE IDN = @IDN");
                dp.AddParameter("@IDN", item.IDN);
                dp.AppendCommandLine("AND CODUTE = @codute ");
                dp.AddParameter("@codute", item.CODUTE);
                dp.AppendCommandLine("AND DTCL = @dtcl ");
                dp.AddParameter("@dtcl", item.DTCL.PackDateTime());
                dp.AppendCommandLine("AND TYPL = @typl ");
                dp.AddParameter("@typl", item.TYPL);
                dp.AppendCommandLine("AND TLE = @tle ");
                dp.AddParameter("@tle", item.TLE);
                dp.AppendCommandLine("AND IDL = @idl ");
                dp.AddParameter("@idl", item.IDL);
                itemExists = dp.GetSingleValue<int>() == 1;

                dp.ClearCommand();

                if (!itemExists)
                {
                    dp.AddCommand(SOrm.ToSQLInsertStatement<LET>("tblLET"));
                }
                else
                {
                    dp.AddCommand(SOrm.ToSQLUpdateStatement<LET>("tblLET"));
                    dp.AppendCommandLine("WHERE IDN=@IDN AND CODUTE = @CODUTE AND DTCL = @DTCL AND TYPL = @TYPL AND TLE = @TLE  AND IDL = @IDL");
                }
                dp.ExecuteFromSingle(item, SOrm.GetParametersName<LET>());
            }
            catch (Exception ex)
            {
                TULogger.WriteDBError(ex, dp);
                throw;
            }
        }

        public static void Delete(string IDN, string codute, DateTime dtcl, string typl, string tle, int idl)
        {
            DataProvider dp = MultiDataProvider.GetActiveProvider();
            try
            {
                dp.AddCommand("DELETE FROM tblLET WHERE IDN = @idn ");
                dp.AddParameter("idn", IDN);
                dp.AppendCommandLine("AND CODUTE = @codute ");
                dp.AddParameter("@codute", codute);
                dp.AppendCommandLine("AND DTCL = @dtcl ");
                dp.AddParameter("@dtcl", dtcl.PackDateTime());
                dp.AppendCommandLine("AND TYPL = @typl ");
                dp.AddParameter("@typl", typl);
                dp.AppendCommandLine("AND TLE = @tle ");
                dp.AddParameter("@tle", tle);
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

