using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using SimpleOrm;
using TUFramework.DataAccessLayer;
using RETIAMM.Common;

namespace RETIAMM.BL.Devices
{
    public class LASTLDB
    {
        public static List<LASTL> LoadAll()
        {
            DataProvider dp = MultiDataProvider.GetActiveProvider();
            try
            {
                dp.AddCommand("SELECT ");
                dp.AppendCommandLine(SOrm.ToSQLSelectFields<LASTL>());
                dp.AppendCommandLine("FROM tblLASTL  ");
                dp.AppendCommandLine("order by IDN");
                return dp.ToList<LASTL>();
            }
            catch (Exception ex)
            {
                TULogger.WriteDBError(ex, dp);
                throw;
            }
        }

        public static LASTL LoadBy(string idn, DateTime rdate)
        {
            DataProvider dp = MultiDataProvider.GetActiveProvider();
            try
            {
                dp.AddCommand("SELECT ");
                dp.AppendCommandLine(SOrm.ToSQLSelectFields<LASTL>());
                dp.AppendCommandLine("FROM tblLASTL  ");
                dp.AppendCommandLine("WHERE 1 = 1 ");
                dp.AppendCommandLine("AND IDN = @idn ");
                dp.AddParameter("@idn", idn);
                dp.AppendCommandLine("AND RDATE = @rdate ");
                dp.AddParameter("@rdate", rdate.PackDateTime());
                return dp.ToSingle<LASTL>();
            }
            catch (Exception ex)
            {
                TULogger.WriteDBError(ex, dp);
                throw;
            }
        }

        public static IList<LASTL> SearchFor(string IDN)
        {
            DataProvider dp = MultiDataProvider.GetActiveProvider();
            try
            {
                dp.AddCommand("SELECT ");
                dp.AppendCommandLine(SOrm.ToSQLSelectFields<LASTL>());
                dp.AppendCommandLine("FROM tblLASTL  ");
                dp.AppendCommandLine("WHERE 1 = 1 ");
                if (!string.IsNullOrEmpty(IDN))
                {
                    dp.AppendCommandLine("AND IDN = @idn ");
                    dp.AddParameter("@idn", IDN);
                }
                dp.AppendCommandLine("order by IDN");
                return dp.ToList<LASTL>();
            }
            catch (Exception ex)
            {
                TULogger.WriteDBError(ex, dp);
                throw;
            }
        }

        public static void InsertOrUpdate(LASTL item)
        {
            DataProvider dp = MultiDataProvider.GetActiveProvider();
            try
            {
                bool itemExists;

                dp.AddCommand(@"SELECT COUNT(*) FROM tblLASTL");
                dp.AppendCommandLine("WHERE IDN = @IDN");
                dp.AddParameter("@IDN", item.IDN);
                dp.AppendCommandLine("AND RDATE = @RDATE");
                dp.AddParameter("@RDATE", item.RDATE);
                itemExists = dp.GetSingleValue<int>() == 1;

                dp.ClearCommand();

                if (!itemExists)
                {
                    dp.AddCommand(@"INSERT INTO tblLASTL (IDN, KOP, CODUTE, KDAT, SDATE, EDATE, RDATE, INSTANT, TYPL, TYPC, SRCQ, TREC) ");
                    dp.AppendCommandLine(@"VALUES (@IDN, @KOP, @CODUTE, @KDAT, @SDATE, @EDATE, @RDATE, @INSTANT, @TYPL, @TYPC, @SRCQ, @TREC)");
                }
                else
                {
                    dp.AddCommand(@"UPDATE tblLASTL SET KOP = @KOP, CODUTE = @CODUTE, KDAT = @KDAT, SDATE = @SDATE, EDATE = @EDATE, RDATE = @RDATE, INSTANT = @INSTANT, TYPL = @TYPL, TYPC = @TYPC, SRCQ = @SRCQ, TREC = @TREC");
                    dp.AppendCommandLine("WHERE IDN = @IDN AND RDATE = @RDATE ");
                }
                dp.ExecuteFromSingle(item, "IDN", "KOP", "CODUTE", "KDAT", "SDATE", "EDATE", "RDATE", "INSTANT", "TYPL", "TYPC", "SRCQ", "TREC");
            }
            catch (Exception ex)
            {
                TULogger.WriteDBError(ex, dp);
                throw;
            }
        }

        public static void Delete(string IDN, DateTime rdate)
        {
            DataProvider dp = MultiDataProvider.GetActiveProvider();
            try
            {
                dp.AddCommand("DELETE FROM tblLASTL WHERE IDN = @idn ");
                dp.AddParameter("idn", IDN);
                dp.AppendCommandLine("AND RDATE = @rdate ");
                dp.AddParameter("@rdate", rdate.PackDateTime());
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

