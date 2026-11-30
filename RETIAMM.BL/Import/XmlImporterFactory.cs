using RETIAMM.BL.Settings;
using RETIAMM.BL.WorkOrder;
using RETIAMM.Common;
using RETIAMM.Contracts.WorkOrder;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Xml;
using System.Xml.Linq;

namespace RETIAMM.BL.Import
{
    public static class XmlImporterFactory
    {
        public static ConfigurationXmlImporter CreateConfigurationXmlImporter(string xmlPathFileName, Organizer organizer, IOrganizerRows organizerRows)
        {
            try
            {
                string version = XmlImporter.GetRETIAMMVersion(xmlPathFileName);

                OrganizerRows rowsDB = organizerRows as OrganizerRows;
                if (rowsDB == null)
                {
                    rowsDB = new OrganizerRows();
                    rowsDB.GetValuesFrom(organizerRows);
                }

                switch (version)
                {
                    case "1":
                        return new ConfigurationXmlImporterV1(xmlPathFileName, "retiamm", null, organizer, rowsDB);

                    case "1.1":
                        return new ConfigurationXmlImporterV1Dot1(xmlPathFileName, "retiamm/params", null, organizer, rowsDB);

                    case "2":
                        return new ConfigurationXmlImporterV2(xmlPathFileName, "retiamm/params", null, organizer, rowsDB);

                    default:
                        throw new ImportVersionException(xmlPathFileName, version);
                }
            }
            catch (ImportException ex)
            {
                TULogger.WriteError(ex);
                throw;
            }
            catch (Exception ex)
            {
                TULogger.WriteError(ex);
                throw new ImportContentException(xmlPathFileName, ex);
            }
        }

        internal static WorkOrderXmlImporter CreateWorkOrderXmlImporter(string idn, string kop, string xmlPathFileName, string xsdsPath,
                                                                        DeviceActivityCauses cauForImportedParameters)
        {
            try
            {
                string version = XmlImporter.GetRETIAMMVersion(xmlPathFileName);

                switch (version)
                {
                    case "1.0":
                        return new WorkOrdersXmlImporterV1(idn, kop, xmlPathFileName, xsdsPath, cauForImportedParameters);

                    default:
                        throw new ImportVersionException(xmlPathFileName, version);
                }
            }
            catch (ImportException ex)
            {
                TULogger.WriteError(ex);
                throw;
            }
            catch (DirectoryNotFoundException ex)
            {
                TULogger.WriteError(ex);
                throw new ImportContentException(xmlPathFileName, ex);
            }
            catch (Exception ex)
            {
                TULogger.WriteError(ex);
                throw new ImportContentException(xmlPathFileName, ex);
            }
        }

        public static DeviceKeysXmlImporter CreateDeviceKeysXmlImporter(string xmlPathFileName)
        {
            try
            {
                string version = XmlImporter.GetRETIAMMVersion(xmlPathFileName);

                switch (version)
                {
                    case "1":
                        return new DeviceKeysXmlImporterV1(xmlPathFileName);

                    case "2":
                        return new DeviceKeysXmlImporterV2(xmlPathFileName);

                    default:
                        throw new ImportVersionException(xmlPathFileName, version);
                }
            }
            catch (ImportException ex)
            {
                TULogger.WriteError(ex);
                throw;
            }
            catch (Exception ex)
            {
                TULogger.WriteError(ex);
                throw new ImportContentException(xmlPathFileName, ex);
            }
        }

        public static PreProtectedXmlImporter CreatePreProtectedXmlImporter(string xmlPathFileName)
        {
            try
            {
                return new PreProtectedXmlImporter(xmlPathFileName);
            }
            catch (ImportException ex)
            {
                TULogger.WriteError(ex);
                throw;
            }
            catch (Exception ex)
            {
                TULogger.WriteError(ex);
                throw new ImportContentException(xmlPathFileName, ex);
            }
        }
    }
}
