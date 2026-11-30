using System;
using System.Collections.Generic;
using SimpleOrm;
using TUFramework.DataAccessLayer;
using RETIAMM.Common;

namespace RETIAMM.BL.Domain
{
    public static class OPEDB
    {
        public static List<OPE> SearchFor(string idn, string username, string password, DateTime? from, DateTime? to)
        {
            return SearchFor(idn, username, password, from, to, null);
        }

        public static List<OPE> SearchFor(string idn, string username, string password, DateTime? from, DateTime? to, string codop)
        {
            DataProvider dp = MultiDataProvider.GetActiveProvider();
            try
            {
                dp.AddCommand("SELECT ");
                dp.AppendCommandLine(SOrm.ToSQLSelectFields<OPE>());
                dp.AppendCommandLine("FROM tblOPE  ");
                dp.AppendCommandLine("WHERE 1 = 1 ");

                dp.AppendCommandLine("AND IDN = @idn");
                dp.AddParameter("@idn", idn);

                if (!string.IsNullOrEmpty(username))
                {
                    dp.AppendCommandLine("AND USN = @USN ");
                    dp.AddParameter("@USN", username);
                }
                if (!string.IsNullOrEmpty(password))
                {
                    dp.AppendCommandLine("AND PSW = @PSW ");
                    dp.AddParameter("@PSW", password);
                }

                if (from.HasValue)
                {
                    dp.AppendCommandLine("AND DTPSW >= @from ");
                    dp.AddParameter("@from", from.PackDateTime());
                }
                if (to.HasValue)
                {
                    dp.AppendCommandLine("AND DTPSW <= @to ");
                    dp.AddParameter("@to", to.PackDateTime());
                }

                if (!string.IsNullOrWhiteSpace(codop))
                {
                    dp.AppendCommandLine("AND CODOP = @CODOP");
                    dp.AddParameter("CODOP", codop);
                }

                return dp.ToList<OPE>();
            }
            catch (Exception ex)
            {
                TULogger.WriteDBError(ex, dp);
                throw;
            }
        }

        public static bool Exists(string idn, string kop)
        {
            DataProvider dp = MultiDataProvider.GetActiveProvider();
            try
            {
                dp.AddCommand(@"SELECT COUNT(*) FROM tblOPE");
                dp.AppendCommandLine("WHERE IDN = @IDN");
                dp.AddParameter("@IDN", idn);
                dp.AppendCommandLine("AND KOP = @KOP");
                dp.AddParameter("@KOP", kop);

                bool itemExists = dp.GetSingleValue<int>() > 0;
                return itemExists;
            }
            catch (Exception ex)
            {
                TULogger.WriteDBError(ex, dp);
                throw;
            }
        }

        public static OPE LoadBy(string uniqueUsername)
        {
            DataProvider dp = MultiDataProvider.GetActiveProvider();
            try
            {
                dp.AddCommand("SELECT");
                dp.AppendCommandLine(SOrm.ToSQLSelectFields<OPE>());
                dp.AppendCommandLine("FROM tblOPE");
                dp.AppendCommandLine("WHERE 1 = 1");
                dp.AppendCommandLine("AND USN = @usn");
                dp.AddParameter("@usn", uniqueUsername);
                return dp.ToSingle<OPE>();
            }
            catch (Exception ex)
            {
                TULogger.WriteDBError(ex, dp);
                throw;
            }
        }

        public static OPE LoadBy(string idn, string kop)
        {
            DataProvider dp = MultiDataProvider.GetActiveProvider();
            try
            {
                dp.AddCommand("SELECT");
                dp.AppendCommandLine(SOrm.ToSQLSelectFields<OPE>());
                dp.AppendCommandLine("FROM tblOPE");
                dp.AppendCommandLine("WHERE 1 = 1");
                dp.AppendCommandLine("AND IDN = @idn");
                dp.AddParameter("@idn", idn);
                dp.AppendCommandLine("AND KOP = @kop");
                dp.AddParameter("@kop", kop);
                return dp.ToSingle<OPE>();
            }
            catch (Exception ex)
            {
                TULogger.WriteDBError(ex, dp);
                throw;
            }
        }

        public static void InsertOrUpdate(OPE item)
        {
            DataProvider dp = MultiDataProvider.GetActiveProvider();
            try
            {
                dp.ClearCommand();

                if (!Exists(item.IDN, item.KOP))
                {
                    dp.AddCommand(SOrm.ToSQLInsertStatement<OPE>("tblOPE"));
                }
                else
                {
                    dp.AddCommand(SOrm.ToSQLUpdateStatement<OPE>("tblOPE"));
                    dp.AppendCommandLine(@"WHERE IDN = @IDN AND KOP = @KOP");
                }

                dp.ExecuteFromSingle(item, SOrm.GetParametersName<OPE>());
            }
            catch (Exception ex)
            {
                TULogger.WriteDBError(ex, dp);
                throw;
            }
        }

        public static void Delete(string IDN, string kop)
        {
            DataProvider dp = MultiDataProvider.GetActiveProvider();
            try
            {
                dp.AddCommand("DELETE FROM tblOPE WHERE IDN = @idn ");
                dp.AddParameter("idn", IDN);
                dp.AppendCommandLine("AND KOP = @kop ");
                dp.AddParameter("@kop", kop);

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
                dp.AddCommand("DELETE FROM tblOpe ");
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

