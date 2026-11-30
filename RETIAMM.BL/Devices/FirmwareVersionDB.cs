using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using TUFramework.DataAccessLayer;
using SimpleOrm;
using RETIAMM.Common.Extensions;
using RETIAMM.Common;
using RETIAMM.Contracts.Devices;
using System.Globalization;

namespace RETIAMM.BL.Devices
{
    public static class FirmwareVersionDB
    {
        public static FirmwareVersion LoadBy(string fid, string dfr, string cia, string vf, string fln, string cost)
        {
            DataProvider dp = MultiDataProvider.GetActiveProvider();
            try
            {
                dp.AddCommand("SELECT ");
                dp.AppendCommandLine(SOrm.ToSQLSelectFields<FirmwareVersion>());
                dp.AppendCommandLine("FROM tblFirmwareVersions");
                dp.AppendCommandLine("WHERE FID=@FID");
                dp.AddParameter("FID", fid);
                dp.AppendCommandLine("AND DFR=@DFR");
                dp.AddParameter("DFR", dfr);
                dp.AppendCommandLine("AND CIA=@CIA");
                dp.AddParameter("CIA", cia);
                dp.AppendCommandLine("AND VF=@VF");
                dp.AddParameter("VF", vf);
                dp.AppendCommandLine("AND FLN=@FLN");
                dp.AddParameter("FLN", fln);
                dp.AppendCommandLine("AND COST=@COST");
                dp.AddParameter("COST", cost);

                return dp.ToSingle<FirmwareVersion>();
            }
            catch (Exception ex)
            {
                TULogger.WriteDBError(ex, dp);
                throw;
            }
        }

        public static List<T> SearchFor<T>(string idn, DeviceModelNames? modelName) where T : FirmwareVersion, new()
        {
            return SearchFor<T>(idn, modelName, null, null, null, null);
        }

        public static List<T> SearchFor<T>(string idn, DeviceModelNames? modelName, string dfr, string cia, string vf, string fln) where T : FirmwareVersion, new()
        {
            DataProvider dp = MultiDataProvider.GetActiveProvider();
            try
            {
                dp.AddCommand("SELECT ");
                dp.AppendCommandLine(SOrm.ToSQLSelectFields<FirmwareVersion>());
                dp.AppendCommandLine("FROM tblFirmwareVersions");
                dp.AppendCommandLine("WHERE 1=1");

                if (modelName != null)
                {
                    dp.AppendCommandLine("AND COST=@COST");
                    dp.AddParameter("COST", modelName.GetWSValue());
                }

                if (!dfr.IsNullOrEmpty())
                {
                    dp.AppendCommandLine("AND DFR=@DFR");
                    dp.AddParameter("DFR", dfr);
                }

                if (!cia.IsNullOrEmpty())
                {
                    dp.AppendCommandLine("AND CIA=@CIA");
                    dp.AddParameter("CIA", cia);
                }

                if (!vf.IsNullOrEmpty())
                {
                    dp.AppendCommandLine("AND VF=@VF");
                    dp.AddParameter("VF", vf);
                }

                if (!fln.IsNullOrEmpty())
                {
                    dp.AppendCommandLine("AND FLN=@FLN");
                    dp.AddParameter("FLN", fln);
                }

                List<T> items = dp.ToList<T>();

                items.ForEach(item =>
                {
                    item.AssignImageFileInfos(idn, modelName??DeviceModelNames.UNDEFINED);
                });

                return items;
            }
            catch (Exception ex)
            {
                TULogger.WriteDBError(ex, dp);
                throw;
            }
        }

        public static void Save(FirmwareVersion fv)
        {
            var existingItem = LoadBy(fv.FID, fv.DFR, fv.CIA, fv.VF, fv.ImageFileName, fv.COST);
            if (existingItem != null)
                Update(fv);
            else
                Insert(fv);
        }

        private static void Update(FirmwareVersion fv)
        {
            DataProvider dp = MultiDataProvider.GetActiveProvider();
            try
            {
                List<string> parameters = SOrm.GetParametersName<FirmwareVersion>().ToList();
                parameters.Add("IDT");

                dp.AddCommand(SOrm.ToSQLUpdateStatement<FirmwareVersion>("tblFirmwareVersions"));
                dp.AppendCommandLine("WHERE IDT=@IDT");
                dp.ExecuteFromSingle(fv, parameters.ToArray());
            }
            catch (Exception ex)
            {
                TULogger.WriteDBError(ex, dp);
                throw;
            }
        }

        private static void Insert(FirmwareVersion fv)
        {
            DataProvider dp = MultiDataProvider.GetActiveProvider();
            try
            {
                dp.AddInsertCommmand<FirmwareVersion>("tblFirmwareVersions", fv);
                dp.Execute();
            }
            catch (Exception ex)
            {
                TULogger.WriteDBError(ex, dp);
                throw;
            }
        }

        public static void Delete(long idt)
        {
            DataProvider dp = MultiDataProvider.GetActiveProvider();
            try
            {
                dp.AddCommand("DELETE FROM tblFirmwareVersions WHERE IDT=@IDT");
                dp.AddParameter("IDT", idt.ToString(CultureInfo.InvariantCulture));
                dp.Execute();
            }
            catch (Exception ex)
            {
                TULogger.WriteDBError(ex, dp);
                throw;
            }
        }

        public static void Delete(DeviceModelNames modelName)
        {
            DataProvider dp = MultiDataProvider.GetActiveProvider();
            try
            {
                dp.AddCommand("DELETE FROM tblFirmwareVersions WHERE COST=@COST");
                dp.AddParameter("COST", modelName.ToString());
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
                dp.AddCommand("DELETE FROM tblFirmwareVersions");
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