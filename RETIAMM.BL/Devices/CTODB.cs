using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using SimpleOrm;
using TUFramework.DataAccessLayer;
using RETIAMM.Common;

namespace RETIAMM.BL.Devices
{
    public class CTODB
    {
        public static List<CTO> LoadAll()
        {
            DataProvider dp = MultiDataProvider.GetActiveProvider();
            try
            {
                dp.AddCommand("SELECT ");
                dp.AppendCommandLine(SOrm.ToSQLSelectFields<CTO>());
                dp.AppendCommandLine("FROM tblCTO  ");
                dp.AppendCommandLine("order by IDN");
                return dp.ToList<CTO>();
            }
            catch (Exception ex)
            {
                TULogger.WriteDBError(ex, dp);
                throw;
            }
        }

        public static CTO LoadBy(string idn, string codute, DateTime dtc, string typc, int idl)
        {
            DataProvider dp = MultiDataProvider.GetActiveProvider();
            try
            {
                dp.AddCommand("SELECT ");
                dp.AppendCommandLine(SOrm.ToSQLSelectFields<CTO>());
                dp.AppendCommandLine("FROM tblCTO  ");
                dp.AppendCommandLine("WHERE 1 = 1 ");
                dp.AppendCommandLine("AND IDN = @idn ");
                dp.AddParameter("@idn", idn);
                dp.AppendCommandLine("AND CODUTE = @codute ");
                dp.AddParameter("@codute", codute);
                dp.AppendCommandLine("AND DTC = @dtc ");
                dp.AddParameter("@dtc", dtc.PackDateTime());
                dp.AppendCommandLine("AND TYPC = @typc ");
                dp.AddParameter("@typc", typc);
                dp.AppendCommandLine("AND IDL = @idl ");
                dp.AddParameter("@idl", idl);
                return dp.ToSingle<CTO>();
            }
            catch (Exception ex)
            {
                TULogger.WriteDBError(ex, dp);
                throw;
            }
        }

        public static IList<CTO> SearchFor(string IDN, DateTime? from, DateTime? to)
        {
            DataProvider dp = MultiDataProvider.GetActiveProvider();
            try
            {
                dp.AddCommand("SELECT ");
                dp.AppendCommandLine(SOrm.ToSQLSelectFields<CTO>());
                dp.AppendCommandLine("FROM tblCTO  ");
                dp.AppendCommandLine("WHERE 1 = 1 ");
                if (!string.IsNullOrEmpty(IDN))
                {
                    dp.AppendCommandLine("AND IDN = @idn ");
                    dp.AddParameter("@idn", IDN);
                }
                if (from.HasValue)
                {
                    dp.AppendCommandLine("AND DTL >= @from ");
                    dp.AddParameter("@from", from.PackDateTime());
                }
                if (to.HasValue)
                {
                    dp.AppendCommandLine("AND DTL <= @to ");
                    dp.AddParameter("@to", to.PackDateTime());
                }
                dp.AppendCommandLine("order by IDN");
                return dp.ToList<CTO>();
            }
            catch (Exception ex)
            {
                TULogger.WriteDBError(ex, dp);
                throw;
            }
        }

        public static void InsertOrUpdate(CTO item)
        {

            DataProvider dp = MultiDataProvider.GetActiveProvider();
            try
            {
                bool itemExists;

                dp.AddCommand(@"SELECT COUNT(*) FROM tblCTO");
                dp.AppendCommandLine("WHERE IDN = @IDN");
                dp.AddParameter("@IDN", item.IDN);
                dp.AppendCommandLine("AND CODUTE = @CODUTE ");
                dp.AddParameter("@CODUTE", item.CODUTE);
                dp.AppendCommandLine("AND DTC = @DTC ");
                dp.AddParameter("@DTC", item.DTC.PackDateTime());
                dp.AppendCommandLine("AND TYPC = @TYPC ");
                dp.AddParameter("@TYPC", item.TYPC);
                dp.AppendCommandLine("AND IDL = @IDL ");
                dp.AddParameter("@IDL", item.IDL);
                itemExists = dp.GetSingleValue<int>() == 1;

                dp.ClearCommand();

                if (!itemExists)
                {
                    dp.AddCommand(SOrm.ToSQLInsertStatement<CTO>("tblCTO"));
                }
                else
                {
                    dp.AddCommand(SOrm.ToSQLUpdateStatement<CTO>("tblCTO"));
                    dp.AppendCommandLine("WHERE IDN=@IDN AND CODUTE = @CODUTE AND DTC = @DTC AND TYPC = @TYPC AND IDL = @IDL");
                }
                dp.ExecuteFromSingle(item, SOrm.GetParametersName<CTO>());
            }
            catch (Exception ex)
            {
                TULogger.WriteDBError(ex, dp);
                throw;
            }
        }

        public static void Delete(string IDN, string codute, DateTime dtc, string typc, int idl)
        {
            DataProvider dp = MultiDataProvider.GetActiveProvider();
            try
            {
                dp.AddCommand("DELETE FROM tblCTO WHERE IDN = @idn ");
                dp.AddParameter("idn", IDN);
                dp.AppendCommandLine("AND CODUTE = @codute ");
                dp.AddParameter("@codute", codute);
                dp.AppendCommandLine("AND DTC = @dtc ");
                dp.AddParameter("@dtc", dtc.PackDateTime());
                dp.AppendCommandLine("AND TYPC = @typc ");
                dp.AddParameter("@typc", typc);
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
