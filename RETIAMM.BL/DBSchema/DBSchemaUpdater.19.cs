using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using TUFramework.DataAccessLayer;
using RETIAMM.BL.WorkOrder;
using RETIAMM.Common;
using DBEnum;
using SimpleOrm;
using System.Data;
using System.Globalization;
using RETIAMM.Contracts.Devices;

namespace RETIAMM.BL.DBSchema
{
    public partial class DBSchemaUpdater
    {
        private void MergeChangeSIMAndSwitchSACAndTestCommActivitiesAgainst19()
        {
            DataProvider dp = MultiDataProvider.GetActiveProvider();
            dp.BeginTransaction();

            try
            {
                dp.AddCommand("SELECT Min(tblOrganizerRows.IDT), Max(tblOrganizerRows.IDT) FROM tblOrganizer INNER JOIN tblOrganizerRows ON tblOrganizerRows.KID = tblOrganizer.IDT");
                dp.AppendCommandLine("WHERE (");
                dp.AppendCommandLine("(RequestDate >= @RequestDate)");
                dp.AppendCommandLine("OR (RequestDate < @RequestDate AND (RequestStatus = @RequestStatusNew OR RequestStatus = @RequestStatusProcessing))");
                dp.AppendCommandLine("OR (CompletionDate >= @CompletionStartDate AND CompletionDate <= @CompletionEndDate)");
                dp.AppendCommandLine(")");
                dp.AppendCommandLine("GROUP BY tblOrganizerRows.KID");
                dp.AppendCommandLine("HAVING COUNT(tblOrganizerRows.CAU) > 1");

                dp.AddParameter("RequestDate", DateTime.Today.PackDate());
                dp.AddParameter("CompletionStartDate", DateTime.Today.PackDateTime());
                dp.AddParameter("CompletionEndDate", DateTime.Today.AddDays(1).AddSeconds(-1).PackDateTime());
                dp.AddParameter("RequestStatusNew", DBEnum<RequestStatusValues>.GetDBValue(RequestStatusValues.OEStatusNew));
                dp.AddParameter("RequestStatusProcessing", DBEnum<RequestStatusValues>.GetDBValue(RequestStatusValues.OEStatusProcessing));

                dp.Execute();

                List<KeyValuePair<long, long>> foundActivitiesIDs = new List<KeyValuePair<long, long>>();

                using (IDataReader dr = dp.GetDataReader())
                {
                    while (dr.Read())
                    {
                        long firstIdt = Convert.ToInt64(dr[0]);
                        long secondIdt = Convert.ToInt64(dr[1]);
                        foundActivitiesIDs.Add(new KeyValuePair<long, long>(firstIdt, secondIdt));
                    }
                }

                foreach (var activityIDs in foundActivitiesIDs)
                {
                    dp.AddCommand("DELETE FROM tblOrganizerRows where tblOrganizerRows.IDT = @idt1");
                    dp.AddParameter("idt1", activityIDs.Key.ToString(CultureInfo.InvariantCulture));
                    dp.Execute();

                    dp.AddCommand("UPDATE tblOrganizerRows SET CAU ='CM' WHERE IDT = @idt");
                    dp.AddParameter("idt", activityIDs.Value.ToString(CultureInfo.InvariantCulture));
                    dp.Execute();

                    dp.AddCommand("UPDATE tblOperation SET KID = @secondIdt WHERE KID = @firstIdt");
                    dp.AddParameter("secondIdt", activityIDs.Value.ToString(CultureInfo.InvariantCulture));
                    dp.AddParameter("firstIdt", activityIDs.Key.ToString(CultureInfo.InvariantCulture));
                    dp.Execute();
                }

                dp.AddCommand("UPDATE tblOrganizerRows SET CAU ='CM' WHERE CAU = 'TC'");
                dp.Execute();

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
