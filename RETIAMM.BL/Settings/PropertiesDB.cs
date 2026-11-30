using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using TUFramework.DataAccessLayer;
using SimpleOrm;
using RETIAMM.Common;

namespace RETIAMM.BL.Settings
{
    public static class PropertiesDB
    {
        public static Properties LoadBy(string param)
        {
            DataProvider dp = MultiDataProvider.GetActiveProvider();
            try
            {
                dp.AddCommand("SELECT *");
                dp.AppendCommandLine("FROM tblProperties");
                dp.AppendCommandLine("WHERE 1 = 1 ");

                if (!string.IsNullOrEmpty(param))
                {
                    dp.AppendCommandLine("AND PARAM = @PARAM");
                    dp.AddParameter("@PARAM", param);
                }

                dp.AppendCommandLine("order by PARAM");

                return dp.ToSingle<Properties>();
            }
            catch (Exception ex)
            {
                TULogger.WriteDBError(ex, dp);
                throw;
            }
        }

        public static void Save(Properties property)
        {
            DataProvider dp = MultiDataProvider.GetActiveProvider();
            try
            {
                Properties existingItem = LoadBy(property.PARAM);
                if (existingItem == null)
                {
                    dp.AddCommand(@"INSERT INTO tblProperties (PARAM, VALPARAM, DESPARAM) VALUES (@PARAM, @VALPARAM, @DESPARAM)");
                    dp.ExecuteFromSingle(property, "PARAM", "VALPARAM", "DESPARAM");
                }
                else
                {
                    dp.AddCommand(@"UPDATE tblProperties SET  VALPARAM = @VALPARAM, DESPARAM = @DESPARAM ");
                    dp.AppendCommandLine("WHERE PARAM = @PARAM ");
                    dp.ExecuteFromSingle(property, "PARAM", "VALPARAM", "DESPARAM");
                }               
            }
            catch (Exception ex)
            {
                TULogger.WriteDBError(ex, dp);
                throw;
            }
        }
    }
}
