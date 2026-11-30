using SimpleOrm;
using TUFramework.DataAccessLayer;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using RETIAMM.Common;

namespace RETIAMM.BL.Domain
{
    public static class UserAccountDB
    {
        public static UserAccount LoadBy(string userAccount)
        {
            DataProvider dp = MultiDataProvider.GetActiveProvider();
            try
            {
                dp.AddCommand("SELECT");
                dp.AppendCommandLine(SOrm.ToSQLSelectFields<UserAccount>());
                dp.AppendCommandLine("FROM tblUserAccounts");
                dp.AppendCommandLine("WHERE USNACCOUNT = @usnAccount");
                dp.AddParameter("usnAccount", userAccount);

                return dp.ToSingle<UserAccount>();
            }
            catch (Exception ex)
            {
                TULogger.WriteDBError(ex, dp);
                throw;
            }
        }

        public static void Save(UserAccount item)
        {
            DataProvider dp = MultiDataProvider.GetActiveProvider();
            try
            {
                UserAccount existingItem = LoadBy(item.USNACCOUNT);
                if (existingItem == null)
                {
                    dp.AddCommand(SOrm.ToSQLInsertStatement<UserAccount>("tblUserAccounts"));
                }
                else
                {
                    dp.AddCommand(SOrm.ToSQLUpdateStatement<UserAccount>("tblUserAccounts"));
                    dp.AppendCommandLine(@"WHERE USNACCOUNT = @usnAccount");
                }

                dp.ExecuteFromSingle(item, SOrm.GetParametersName<UserAccount>());
            }
            catch (Exception ex)
            {
                TULogger.WriteDBError(ex, dp);
                throw;
            }
        }

        public static void Delete(string userAccount)
        {
            DataProvider dp = MultiDataProvider.GetActiveProvider();
            try
            {
                dp.AddCommand("DELETE FROM tblUserAccounts WHERE USNACCOUNT = @usnAccount");
                dp.AddParameter("usnAccount", userAccount);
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
