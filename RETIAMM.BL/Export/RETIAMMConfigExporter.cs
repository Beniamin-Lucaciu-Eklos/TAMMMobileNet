using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using RETIAMM.BL.Helpers;
using RETIAMM.Common;
using RETIAMM.BL.Import;
using System.IO;

namespace RETIAMM.BL.Export
{
    public class RETIAMMConfigExporter 
    {
        public static void ExportToXmlFile(RETIAMMConfigOutcome retiAMMConfigOutcome, string pathFilename)
        {
            try
            {
                Directory.CreateDirectory(Path.GetDirectoryName(pathFilename));
                XmlDocumentHelper.Serialize(retiAMMConfigOutcome, pathFilename, null);
            }
            catch (Exception ex)
            {
                TULogger.WriteError(ex);
                throw;
            }
        }
    }
}
