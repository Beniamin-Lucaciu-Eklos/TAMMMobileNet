using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Xml;
using System.Xml.Serialization;
using RETIAMM.BL.Helpers;
using SimpleOrm;
using DBEnum;
using RETIAMM.BL.Devices;
using RETIAMM.BL.WorkOrder;
using RETIAMM.Common;
using RETIAMM.Common.Extensions;
using RETIAMM.BL.Settings;

namespace RETIAMM.BL.Export
{
    internal static class WorkOrderOutcomeExporter
    {
        public static void ExportToXmlFile(WorkOrderOutcomeV1 interventionOutcome, string pathFilename)
        {
            try
            {
                string directoryName = Path.GetDirectoryName(pathFilename);
                if (!directoryName.IsNullOrEmpty())
                    Directory.CreateDirectory(directoryName);

                XmlDocumentHelper.Serialize(interventionOutcome, pathFilename, null);
            }
            catch (Exception ex)
            {
                TULogger.WriteError(ex);
                throw;
            }
        }
    }
}
