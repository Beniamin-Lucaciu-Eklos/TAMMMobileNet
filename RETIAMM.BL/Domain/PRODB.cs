using System;
using System.Collections.Generic;
using SimpleOrm;
using TUFramework.DataAccessLayer;
using TUFramework.Logging;


namespace RetiAMMNet.BL
{
    public static class PRODB
    {
        public static List<PRO> LoadAll()
        {
            DataProvider dp = MultiDataProvider.GetActiveProvider();
            try
            {
                dp.AddCommand("SELECT ");
                dp.AppendCommandLine(SOrm.ToSQLSelectFields<PRO>());
                dp.AppendCommandLine("FROM tblPRO  ");
                dp.AppendCommandLine("order by IDN");
                return dp.ToList<PRO>();
            }
            catch (Exception ex)
            {
                LoggerManager.Error("{0} DB access error executing {1}", ex, ex.Message, dp.LastQuery);
                throw;
            }
        }

        public static PRO LoadBy(string idn, string kpr)
        {
            DataProvider dp = MultiDataProvider.GetActiveProvider();
            try
            {
                dp.AddCommand("SELECT ");
                dp.AppendCommandLine(SOrm.ToSQLSelectFields<PRO>());
                dp.AppendCommandLine("FROM tblPRO  ");
                dp.AppendCommandLine("WHERE 1 = 1 ");
                dp.AppendCommandLine("AND IDN = @idn ");
                dp.AddParameter("@idn", idn);
                dp.AppendCommandLine("AND KPR = @kpr ");
                dp.AddParameter("@kpr", kpr);
                return dp.ToSingle<PRO>();
            }
            catch (Exception ex)
            {
                LoggerManager.Error("{0} DB access error executing {1}", ex, ex.Message, dp.LastQuery);
                throw;
            }
        }

        public static IList<PRO> SearchFor(string IDN)
        {
            DataProvider dp = MultiDataProvider.GetActiveProvider();
            try
            {
                dp.AddCommand("SELECT ");
                dp.AppendCommandLine(SOrm.ToSQLSelectFields<PRO>());
                dp.AppendCommandLine("FROM tblPRO  ");
                dp.AppendCommandLine("WHERE 1 = 1 ");
                if (!string.IsNullOrEmpty(IDN))
                {
                    dp.AppendCommandLine("AND IDN = @idn ");
                    dp.AddParameter("@idn", IDN);
                }
                dp.AppendCommandLine("order by IDN");
                return dp.ToList<PRO>();
            }
            catch (Exception ex)
            {
                LoggerManager.Error("{0} DB access error executing {1}", ex, ex.Message, dp.LastQuery);
                throw;
            }
        }

        public static void InsertOrUpdate(PRO item)
        {

            DataProvider dp = MultiDataProvider.GetActiveProvider();
            try
            {
                bool itemExists;

                dp.AddCommand(@"SELECT COUNT(*) FROM tblPRO");
                dp.AppendCommandLine("WHERE IDN = @IDN");
                dp.AddParameter("@IDN", item.IDN);
                dp.AppendCommandLine("AND KPR = @KPR ");
                dp.AddParameter("@KPR", item.KPR);
                itemExists = dp.GetSingleValue<int>() == 1;

                dp.ClearCommand();

                if (!itemExists)
                {
                    dp.AddCommand(SOrm.ToSQLInsertStatement<PRO>("PRO"));
                }
                else
                {
                    dp.AddCommand(SOrm.ToSQLUpdateStatement<PRO>("PRO"));
                    dp.AppendCommandLine(@"WHERE IDN = @IDN AND KPR = @KPR AND CODPRO = @CODPRO AND DPR = @DPR AND TYP = @TYP AND FVW = @FVW 
                                            AND FCP = @FCP AND FUP = @FUP AND FRT = @FRT AND FRP = @FRP AND FSM = @FSM AND FSG = @FSG");
                }
                dp.ExecuteFromSingle(item, SOrm.GetParametersName<PRO>());
            }
            catch (Exception ex)
            {
                LoggerManager.Error("{0} DB access error executing {1}", ex, ex.Message, dp.LastQuery);
                throw;
            }
        }

        public static void Delete(string IDN, string kpr)
        {
            DataProvider dp = MultiDataProvider.GetActiveProvider();
            try
            {
                dp.AddCommand("DELETE FROM PRO WHERE IDN = @idn ");
                dp.AddParameter("idn", IDN);
                dp.AppendCommandLine("AND KPR = @kpr ");
                dp.AddParameter("@kpr", kpr);
                dp.Execute();
            }
            catch (Exception ex)
            {
                LoggerManager.Error("{0} DB access error executing {1}", ex, ex.Message, dp.LastQuery);
                throw;
            }
        }
    }
}


