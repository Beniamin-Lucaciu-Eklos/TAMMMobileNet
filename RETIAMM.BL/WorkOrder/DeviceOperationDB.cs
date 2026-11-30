using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using TUFramework.DataAccessLayer;
using SimpleOrm;
using System.Globalization;
using RETIAMM.BL.Devices;
using RETIAMM.Common;
using RETIAMM.Contracts.Devices;
using RETIAMM.Contracts.Comm;

namespace RETIAMM.BL.WorkOrder
{
    public static class DeviceOperationDB
    {
        public static BLDeviceOperation LoadBy(long idt)
        {
            DataProvider dp = MultiDataProvider.GetActiveProvider();
            try
            {
                dp.AddCommand("SELECT ");
                dp.AppendCommandLine(SOrm.ToSQLSelectFields<BLDeviceOperation>());
                dp.AppendCommandLine("FROM tblOperation");
                dp.AppendCommandLine("WHERE IDT = @idt");
                dp.AddParameter("IDT", idt.ToString(CultureInfo.InvariantCulture));

                return dp.ToSingle<BLDeviceOperation>();
            }
            catch (Exception ex)
            {
                TULogger.WriteDBError(ex, dp);
                throw;
            }
        }

        public static List<BLDeviceOperation> SearchFor(long kid)
        {
            DataProvider dp = MultiDataProvider.GetActiveProvider();
            try
            {
                dp.AddCommand("SELECT ");
                dp.AppendCommandLine(SOrm.ToSQLSelectFields<BLDeviceOperation>());
                dp.AppendCommandLine("FROM tblOperation");
                dp.AppendCommandLine("WHERE KID = @kid");
                dp.AddParameter("KID", kid.ToString(CultureInfo.InvariantCulture));

                return dp.ToList<BLDeviceOperation>();
            }
            catch (Exception ex)
            {
                TULogger.WriteDBError(ex, dp);
                throw;
            }
        }

        public static void Update(BLDeviceOperation operation)
        {
            DataProvider dp = MultiDataProvider.GetActiveProvider();
            try
            {
                List<string> parameters = SOrm.GetParametersName<BLDeviceOperation>().ToList();
                parameters.Add("idt");
                dp.AddCommand(SOrm.ToSQLUpdateStatement<BLDeviceOperation>("tblOperation"));
                dp.AppendCommandLine("WHERE tblOperation.IDT=@idt");

                dp.ExecuteFromSingle(operation, parameters.ToArray());
            }
            catch (Exception ex)
            {
                TULogger.WriteDBError(ex, dp);
                throw;
            }
        }

        public static void Insert(BLDeviceOperation operation)
        {
            DataProvider dp = MultiDataProvider.GetActiveProvider();
            try
            {
                dp.AddCommand(SOrm.ToSQLInsertStatement<BLDeviceOperation>("tblOperation"));
                dp.ExecuteFromSingle(operation, true, SOrm.GetParametersName<BLDeviceOperation>());
            }
            catch (Exception ex)
            {
                TULogger.WriteDBError(ex, dp);
                throw;
            }
        }

        public static void DeleteByKid(long kid)
        {
            DataProvider dp = MultiDataProvider.GetActiveProvider();
            try
            {
                dp.AddCommand("DELETE FROM tblOperation WHERE KID=@KID");
                dp.AddParameter("KID", kid.ToString(CultureInfo.InvariantCulture));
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
