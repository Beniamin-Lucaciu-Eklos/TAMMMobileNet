using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using TUFramework.DataAccessLayer;
using SimpleOrm;
using System.Globalization;
using RETIAMM.Common;
using RETIAMM.Contracts.WorkOrder;

namespace RETIAMM.BL.WorkOrder
{
    public class OrganizerRowsDB
    {
        public static OrganizerRows LoadBy(string idn, long idt)
        {
            DataProvider dp = MultiDataProvider.GetActiveProvider();
            try
            {
                dp.AddCommand("SELECT tblOrganizerRows.*");
                dp.AppendCommandLine("FROM tblOrganizerRows");
                dp.AppendCommandLine("WHERE tblOrganizerRows.IDN = @idn");
                dp.AppendCommandLine("AND tblOrganizerRows.IDT = @idt");
                dp.AddParameter("@idn", idn);
                dp.AddParameter("@idt", idt.ToString(CultureInfo.InvariantCulture));

                return dp.ToSingle<OrganizerRows>();
            }
            catch (Exception ex)
            {
                TULogger.WriteDBError(ex, dp);
                throw;
            }
        }

        public static List<OrganizerRows> SearchFor(string idn, long? kid)
        {
            DataProvider dp = MultiDataProvider.GetActiveProvider();
            try
            {
                dp.AddCommand("SELECT");
                dp.AppendCommandLine(SOrm.ToSQLSelectFields<OrganizerRows>());
                dp.AppendCommandLine("FROM tblOrganizerRows");
                dp.AppendCommandLine("WHERE tblOrganizerRows.IDN = @IDN");
                dp.AddParameter("IDN", idn);

                if (kid != null)
                {
                    dp.AppendCommandLine("AND tblOrganizerRows.KID = @kid");
                    dp.AddParameter("kid", kid.Value.ToString(CultureInfo.InvariantCulture));
                }

                dp.AppendCommandLine("ORDER BY tblOrganizerRows.IDT");

                return dp.ToList<OrganizerRows>();
            }
            catch (Exception ex)
            {
                TULogger.WriteDBError(ex, dp);
                throw;
            }
        }

        public static void Save(OrganizerRows row)
        {
            DataProvider dp = MultiDataProvider.GetActiveProvider();
            try
            {
                OrganizerRows existingItem = OrganizerRowsDB.LoadBy(row.IDN, row.IDT);

                if (existingItem == null)
                {
                    dp.AddInsertCommmand("tblOrganizerRows", row);
                    dp.ExecuteFromSingle(row, true, SimpleOrm.SOrm.GetParametersName<OrganizerRows>());
                }
                else
                {
                    List<string> parameters = SOrm.GetParametersName<OrganizerRows>().ToList();
                    parameters.Add("idt");

                    dp.AddCommand(SOrm.ToSQLUpdateStatement<OrganizerRows>("tblOrganizerRows"));
                    dp.AppendCommandLine("WHERE tblOrganizerRows.IDN = @idn AND tblOrganizerRows.IDT = @idt");
                    dp.ExecuteFromSingle(row, parameters.ToArray());
                }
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
                dp.AddCommand("DELETE FROM tblOrganizerRows WHERE tblOrganizerRows.IDN = @idn AND tblOrganizerRows.IDT = @idt");
                dp.AddParameter("idn", idn);
                dp.AddParameter("idt", idt.ToString(CultureInfo.InvariantCulture));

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
