using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Xml;
using DBEnum;
using RETIAMM.BL.WorkOrder;
using System.Globalization;
using RETIAMM.Common.Extensions;
using BLResources = RETIAMM.Resources.BL.Resources;
using RETIAMM.Common;
using RETIAMM.Contracts.Devices;
using RETIAMM.Contracts.WorkOrder;
using RETIAMM.BL.Devices.Models;
using RETIAMM.Contracts;
using RETIAMM.Contracts.IValue;

namespace RETIAMM.BL.Import
{
    internal abstract class WorkOrderXmlImporter : XmlImporter
    {
        protected const string DefaultNamespaceUri = NamespaceOdl;

        protected string _idn;
        protected string _kop;
        protected DeviceActivityCauses _cauForImportedParameters;

        public WorkOrderXmlImporter(string idn, string kop, string xmlPathFileName, string xsdsPath, DeviceActivityCauses cauForImportedParameters)
            : base(xmlPathFileName, xsdsPath, true)
        {
            NamespaceManager.AddNamespace("bt", NamespaceBusinessTypes);
            NamespaceManager.AddNamespace("cfg", NamespaceConfiguration);
            NamespaceManager.AddNamespace("xsi", "http://www.w3.org/2001/XMLSchema-instance");
            _idn = idn;
            _kop = kop;
            _cauForImportedParameters = cauForImportedParameters;
        }

        protected override string NamespaceUri { get { return DefaultNamespaceUri; } }

        public override void DoIt()
        {
            try
            {
                XmlNode nodeOrganizer = SelectSingleNode(Document.DocumentElement, "organizer");

                Organizer = new Organizer();
                ParseOrganizer(nodeOrganizer, Organizer);

                OrganizerRowsEntries = new List<OrganizerRows>();

                XmlNode nodeParams = SelectSingleNode(nodeOrganizer, "cfg:params");
                OrganizerRows organizerRowsWithParams = new OrganizerRows();
                ParseConfigurationParams(nodeParams, Organizer, organizerRowsWithParams);
                organizerRowsWithParams.CAU = _cauForImportedParameters;
                OrganizerRowsEntries.Add(organizerRowsWithParams);

                XmlNode nodeActivities = SelectSingleNode(nodeOrganizer, "activities");
                ParseActivities(nodeActivities, OrganizerRowsEntries);
            }
            catch (ImportException ex)
            {
                TULogger.WriteError(ex);
                throw;
            }
            catch (Exception ex)
            {
                TULogger.WriteError(ex);
                throw new ImportContentException(ex);
            }
        }

        public Organizer Organizer { get; protected set; }

        public List<OrganizerRows> OrganizerRowsEntries { get; protected set; }

        protected abstract void ParseOrganizer(XmlNode nodeOrganizer, Organizer organizer);

        protected abstract void ParseConfigurationParams(XmlNode nodeParams, Organizer organizer, OrganizerRows organizerRowsEntry);

        protected abstract void ParseActivities(XmlNode nodeActivities, List<OrganizerRows> organizerRows);
    }

    internal class WorkOrdersXmlImporterV1 : WorkOrderXmlImporter
    {
        public WorkOrdersXmlImporterV1(string idn, string kop, string xmlPathFileName, string xsdsPath, DeviceActivityCauses cauForImportedParameters)
            : base(idn, kop, xmlPathFileName, xsdsPath, cauForImportedParameters)
        {
        }

        protected override void ParseOrganizer(XmlNode nodeOrganizer, Organizer organizer)
        {
            organizer.Idn = _idn;
            organizer.KOP = _kop;

            organizer.CODPRA = GetChildNodeTextOrNull(nodeOrganizer, "codpra");

            organizer.IDTLL = GetChildNodeTextOrNull(nodeOrganizer, "idtll");

            TouchValueInfoItem(nodeOrganizer, "billing/pdr", organizer.MeteringPointID, xmlValue => xmlValue);

            string modelNameDBValue = GetChildNodeTextOrNull(nodeOrganizer, "mod");
            IDeviceModel model = KnownDeviceModels.Instance.GetKnownDeviceModel(modelNameDBValue);
            organizer.Model.GetValuesFrom(model);

            if (organizer.Model.Name == DeviceModelNames.UNDEFINED && !organizer.IDTLL.IsNullOrWhiteSpace())
            {
                IDeviceModel modelBySerialNumber = DeviceModelDB.FindKnownModelOrUndefined(organizer.IDTLL, DeviceModelDB.MeaningfulProtocolForSerialNumberAcknowledgement);
                organizer.Model.GetValuesFrom(modelBySerialNumber);
            }

            organizer.Origin = Organizer.OriginValues.Imported;
            organizer.RequestStatus = RequestStatusValues.OEStatusNew;
        }

        protected override void ParseConfigurationParams(XmlNode nodeParams, Organizer organizer, OrganizerRows organizerRowsEntry)
        {
            organizerRowsEntry.IDN = Organizer.IDN;
            organizerRowsEntry.KID = Organizer.IDT;

            var paramsImporter = new ConfigurationXmlImporterV1Dot1(XmlPathFileName, "odl:retiamm/odl:organizer/cfg:params", null, organizer, organizerRowsEntry);
            paramsImporter.NamespaceManager.AddNamespace("cfg", NamespaceConfiguration);
            paramsImporter.NamespaceManager.AddNamespace("odl", NamespaceOdl);
            paramsImporter.DoIt();
        }

        protected override void ParseActivities(XmlNode nodeActivities, List<OrganizerRows> organizerRows)
        {
            List<OrganizerRows> activities = new List<OrganizerRows>();

            if (nodeActivities != null)
            {
                foreach (XmlNode nodeActivity in nodeActivities.ChildNodes)
                {
                    if (string.Compare(nodeActivity.Name, "activity", true) == 0)
                    {
                        string cauDBValue = nodeActivity.GetNodeAttributeTextOrNull("code");
                        if (!cauDBValue.IsNullOrWhiteSpace())
                        {
                            DeviceActivityCauses activityCause;
                            bool isCauValid = DBEnum<DeviceActivityCauses>.TryParseDBValue(cauDBValue, out activityCause);

                            if (isCauValid)
                            {
                                OrganizerRows or = new OrganizerRows();
                                or.IDN = Organizer.IDN;
                                or.KID = Organizer.IDT;
                                or.CAU = activityCause;
                            }
                            else
                            {
                                AddError(string.Format(BLResources.MessageImportErrorInvalidCausaleMask, cauDBValue));
                            }
                        }
                    }
                }
            }
        }
    }
}