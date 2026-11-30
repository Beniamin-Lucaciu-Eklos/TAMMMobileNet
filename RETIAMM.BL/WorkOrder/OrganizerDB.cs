using System;
using System.Collections.Generic;
using SimpleOrm;
using TUFramework.DataAccessLayer;
using DBEnum;
using System.Globalization;
using System.Linq;
using RETIAMM.Common;
using RETIAMM.Contracts.Devices;

namespace RETIAMM.BL.WorkOrder
{
    public class OrganizerDB
    {
        public static Organizer LoadBy(string idn, long idt)
        {
            DataProvider dp = MultiDataProvider.GetActiveProvider();
            try
            {
                dp.AddCommand("SELECT ");
                dp.AppendCommandLine(SOrm.ToSQLSelectFields<Organizer>());
                dp.AppendCommandLine("FROM tblOrganizer");
                dp.AppendCommandLine("WHERE IDN = @idn AND IDT = @idt");
                dp.AddParameter("IDN", idn);
                dp.AddParameter("idt", idt.ToString(CultureInfo.InvariantCulture));

                return dp.ToSingle<Organizer>();
            }
            catch (Exception ex)
            {
                TULogger.WriteDBError(ex, dp);
                throw;
            }
        }

        public static List<T> SearchActiveWorkOrders<T>(string idn, string kop, string ldn, string pdr, bool onlyToBeCompleted) where T : Organizer, new()
        {
            DataProvider dp = MultiDataProvider.GetActiveProvider();
            try
            {
                dp.AddCommand("SELECT *");
                dp.AppendCommandLine("FROM tblOrganizer");
                dp.AppendCommandLine("WHERE IDN = @IDN");
                dp.AddParameter("IDN", idn);
                dp.AppendCommandLine("AND KOP = @kop ");
                dp.AddParameter("kop", kop);

                dp.AppendCommandLine("AND (");
                dp.AppendCommandLine("(RequestDate >= @RequestDate)");
                dp.AppendCommandLine("OR (RequestDate < @RequestDate AND (RequestStatus = @RequestStatusNew OR RequestStatus = @RequestStatusProcessing))");
                dp.AppendCommandLine("OR (CompletionDate >= @CompletionStartDate AND CompletionDate <= @CompletionEndDate)");
                dp.AppendCommandLine(")");

                if (onlyToBeCompleted)
                {
                    dp.AppendCommandLine("AND (RequestStatus = @RequestStatusNew OR RequestStatus = @RequestStatusProcessing)");
                }

                dp.AddParameter("RequestDate", DateTime.Today.PackDate());
                dp.AddParameter("CompletionStartDate", DateTime.Today.PackDateTime());
                dp.AddParameter("CompletionEndDate", DateTime.Today.AddDays(1).AddSeconds(-1).PackDateTime());
                dp.AddParameter("RequestStatusNew", DBEnum<RequestStatusValues>.GetDBValue(RequestStatusValues.OEStatusNew));
                dp.AddParameter("RequestStatusProcessing", DBEnum<RequestStatusValues>.GetDBValue(RequestStatusValues.OEStatusProcessing));

                if (!string.IsNullOrEmpty(ldn))
                {
                    dp.AppendCommandLine("AND IDTLL = @ldn");
                    dp.AddParameter("ldn", ldn);
                }

                if (!string.IsNullOrEmpty(pdr))
                {
                    dp.AppendCommandLine("AND PDR = @PDR");
                    dp.AddParameter("PDR", pdr);
                }

                dp.AppendCommandLine("ORDER BY RequestDate, IDT");

                List<T> organizerItems = dp.ToList<T>();
                return organizerItems;
            }
            catch (Exception ex)
            {
                TULogger.WriteDBError(ex, dp);
                throw;
            }
        }

        public static void Save(Organizer organizer)
        {
            var existingItem = LoadBy(organizer.IDN, organizer.IDT);
            if (existingItem != null)
                Update(organizer);
            else
                Insert(organizer);
        }

        public static void Update(Organizer organizer)
        {
            DataProvider dp = MultiDataProvider.GetActiveProvider();
            try
            {
                List<string> parameters = SOrm.GetParametersName<Organizer>().ToList();
                parameters.Add("idt");
                dp.AddCommand(SOrm.ToSQLUpdateStatement<Organizer>("tblOrganizer"));
                dp.AppendCommandLine("WHERE IDN=@IDN AND IDT=@idt");
                dp.ExecuteFromSingle(organizer, parameters.ToArray());
            }
            catch (Exception ex)
            {
                TULogger.WriteDBError(ex, dp);
                throw;
            }
        }

        public static void Insert(Organizer organizer)
        {
            DataProvider dp = MultiDataProvider.GetActiveProvider();
            try
            {
                dp.AddCommand(SOrm.ToSQLInsertStatement<Organizer>("tblOrganizer"));
                dp.ExecuteFromSingle(organizer, true, SOrm.GetParametersName<Organizer>());
            }
            catch (Exception ex)
            {
                TULogger.WriteDBError(ex, dp);
                throw;
            }
        }

        public static void Delete(string idn, long idt)
        {
            DataProvider dp = MultiDataProvider.GetActiveProvider();
            try
            {
                dp.AddDeleteByKeyCommmand("tblOrganizer", idn, "IDT", idt.ToString(CultureInfo.InvariantCulture));
                dp.Execute();
            }
            catch (Exception ex)
            {
                TULogger.WriteDBError(ex, dp);
                throw;
            }
        }

        public static void CompleteWorkOrder(Organizer organizer, bool saveAlso)
        {
            organizer.RequestStatus = RequestStatusValues.OEStatusCompleted;
            organizer.CompletionDate = DateTime.Now;
            if (saveAlso)
                OrganizerDB.Save(organizer);
        }
    }
}
