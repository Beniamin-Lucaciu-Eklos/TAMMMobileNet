using SimpleOrm;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using TUFramework.DataAccessLayer;

namespace RETIAMM.BL.DBSchema
{
    public partial class DBSchemaUpdater
    {
        public const string AETPARAM = "AET";
        public const string AETVALPARAM = "99999999";

        private void ManageAETParamAgainst29()
        {
            DataProvider dp = MultiDataProvider.GetActiveProvider();
            dp.BeginTransaction();

            try
            {
                dp.AddCommand("SELECT IDN FROM tblOPE GROUP BY IDN");

                List<string> idns = new List<string>();

                using (IDataReader dr = dp.GetDataReader())
                {
                    while (dr.Read())
                    {
                        string parameterIDN = dr[0] as string;
                        idns.Add(parameterIDN);
                    }
                }

                foreach (string idn in idns)
                {
                    dp.AddCommand("SELECT COUNT(PARAM) from tblCFGNEG WHERE IDN = @IDN AND PARAM = @PARAM");
                    dp.AddParameter("@IDN", idn);
                    dp.AddParameter("@PARAM", AETPARAM);

                    bool existsAETParam = dp.GetSingleValue<int>() > 0;

                    if (!existsAETParam)
                    {
                        dp.AddCommand(@"INSERT INTO tblCFGNEG (IDN, PARAM, VALPARAM, FASYNC)");
                        dp.AppendCommandLine(@"VALUES (@IDN, @PARAM, @VALPARAM, null)");
                        dp.AddParameter("@IDN", idn);
                        dp.AddParameter("@PARAM", AETPARAM);
                        dp.AddParameter("@VALPARAM", AETVALPARAM);
                        dp.Execute();
                    }
                }

                dp.Commit();
            }
            catch
            {
                dp.Rollback();
                throw;
            }
        }
    }
}