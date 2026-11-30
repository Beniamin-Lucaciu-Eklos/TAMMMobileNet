using RETIAMM.Common;
using SimpleOrm;
using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Text;
using TUFramework.DataAccessLayer;

namespace RETIAMM.BL.Devices.Readings
{
    public class DataReadingDB
    {
        public static DataReading LoadBy(long idt)
        {
            DataProvider dp = MultiDataProvider.GetActiveProvider();
            try
            {
                dp.AddCommand("SELECT ");
                dp.AppendCommandLine(SOrm.ToSQLSelectFields<DataReading>());
                dp.AppendCommandLine("FROM tblDataReadings");
                dp.AppendCommandLine("WHERE IDT = @IDT");
                dp.AddParameter("IDT", idt.ToString(CultureInfo.InvariantCulture));
                return dp.ToSingle<DataReading>();
            }
            catch (Exception ex)
            {
                TULogger.WriteDBError(ex, dp);
                throw;
            }
        }

        public static void Save(DataReading dr)
        {
            var existingItem = LoadBy(dr.IDT);
            if (existingItem == null)
                Insert(dr);
        }

        private static void Insert(DataReading dr)
        {
            DataProvider dp = MultiDataProvider.GetActiveProvider();
            try
            {
                dp.AddCommand(SOrm.ToSQLInsertStatement<DataReading>("tblDataReadings"));
                dp.ExecuteFromSingle(dr, true, SOrm.GetParametersName<DataReading>());
            }
            catch (Exception ex)
            {
                TULogger.WriteDBError(ex, dp);
                throw;
            }
        }

        public static List<DataReading> SearchFor(bool? fUploadOnServer)
        {
            DataProvider dp = MultiDataProvider.GetActiveProvider();
            try
            {
                dp.AddCommand("SELECT ");
                dp.AppendCommandLine(SOrm.ToSQLSelectFields<DataReading>());
                dp.AppendCommandLine("FROM tblDataReadings  ");
                dp.AppendCommandLine("WHERE 1 = 1 ");
                if (fUploadOnServer != null)
                {
                    if (fUploadOnServer.Value)
                    {
                        dp.AppendCommandLine("AND FUploadOnServer = @fUploadOnServer ");
                        dp.AddParameter("fUploadOnServer", fUploadOnServer.Value.BoolToXString());
                    }
                    else
                        dp.AppendCommandLine("AND FUploadOnServer IS NULL ");
                }

                dp.AppendCommandLine("order by IDT");
                return dp.ToList<DataReading>();
            }
            catch (Exception ex)
            {
                TULogger.WriteDBError(ex, dp);
                throw;
            }
        }
    }
}
