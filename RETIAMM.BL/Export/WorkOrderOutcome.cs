using DBEnum;
using SimpleOrm;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Xml.Serialization;
using RETIAMM.BL.Devices;
using RETIAMM.BL.WorkOrder;
using RETIAMM.BL.App2App;
using RETIAMM.Common.Extensions;
using RETIAMM.Contracts.WorkOrder;

namespace RETIAMM.BL.Export
{
    [XmlRoot("retiamm", Namespace = "http://retiamm.terranovasoftware.eu/workorderoutcome")]
    public class WorkOrderOutcomeV1
    {
        public WorkOrderOutcomeV1()
        {
        }

        public WorkOrderOutcomeV1(Organizer organizer, App2AppStatus status)
        {
            Version = "1.0";
            Organizer = new WorkOrderOrganizerOutcomeV1(organizer, status);
        }

        [XmlElement("version")]
        public string Version { get; set; }

        [XmlElement("organizer")]
        public WorkOrderOrganizerOutcomeV1 Organizer { get; set; }
    }

    public class WorkOrderOrganizerOutcomeV1
    {
        public WorkOrderOrganizerOutcomeV1()
        {
        }

        public WorkOrderOrganizerOutcomeV1(Organizer organizer, App2AppStatus status)
        {
            Idtll = organizer.IDTLL;
            CODPRA = organizer.CODPRA.With(x => x, string.Empty);
            Result = status.Result;
            Message = status.ResultDescription.With(x => x, string.Empty);
            DeviceInfo = new WorkOrderDeviceInfoOutcomeV1();
            Billing = new WorkOrderBillingOutcomeV1();
            DataArchive = new WorkOrderDataArchiveOutcomeV1();
            Activities = new List<WorkOrderActivityOutcomeV1>();
        }

        [XmlElement("codpra")]
        public string CODPRA { get; set; }

        [XmlElement("idtll")]
        public string Idtll { get; set; }

        [XmlElement("pdr")]
        public string Pdr { get; set; }

        [XmlIgnore()]
        public App2AppStatusValues Result { get; set; }

        [XmlElement("result")]
        public int ResultDBValue { get { return (int)Result; } set { Result = (App2AppStatusValues)value; } }

        [XmlElement("message")]
        public string Message { get; set; }

        [XmlElement("deviceinfo")]
        public WorkOrderDeviceInfoOutcomeV1 DeviceInfo { get; set; }

        [XmlElement("billing")]
        public WorkOrderBillingOutcomeV1 Billing { get; set; }

        [XmlElement("data_archive")]
        public WorkOrderDataArchiveOutcomeV1 DataArchive { get; set; }

        [XmlArray("activities")]
        [XmlArrayItem("activity")]
        public List<WorkOrderActivityOutcomeV1> Activities { get; set; }
    }

    public class WorkOrderDeviceInfoOutcomeV1
    {
        [XmlElement("manufacturer")]
        public string Manufacturer { get; set; }

        [XmlElement("model")]
        public string Model { get; set; }

        [XmlElement("digits")]
        public int? Digits { get; set; }
    }

    public class WorkOrderBillingOutcomeV1
    {
        [XmlElement("vdate")]
        public string ReadingsDate { get; set; }

        [XmlElement("vb")]
        public string VB { get; set; }

        [XmlElement("vm")]
        public string VM { get; set; }
    }

    public class WorkOrderDataArchiveOutcomeV1
    {
        [XmlElement("total_data_to_sync")]
        public int TotalDataToSync { get; set; }

        [XmlElement("odl_downloaded_data")]
        public int OdlDownloadedData { get; set; }

        [XmlElement("odl_data_to_sync")]
        public int OdlDataToSync { get; set; }
    }

    public class WorkOrderActivityOutcomeV1
    {
        public WorkOrderActivityOutcomeV1()
        {
        }

        public WorkOrderActivityOutcomeV1(IDeviceActivity activity)
        {
            Initialize(activity);
        }

        private void Initialize(IDeviceActivity activity)
        {
            Operations = new List<BLDeviceOperation>();
            foreach (var sequence in activity.Sequences)
            {
                foreach (var ope in activity.LastPerformedOperations(sequence.ID))
                {
                    if (ope is BLDeviceOperation)
                        Operations.Add((BLDeviceOperation)ope);
                    else
                    {
                        BLDeviceOperation opeBL = new BLDeviceOperation(sequence, ope.OperationType);
                        opeBL.GetValuesFrom(ope);
                        Operations.Add(opeBL);
                    }
                }
            }

            Cau = DBEnum<DeviceActivityCauses>.GetDBValue(activity.DB.CAU);
            StartDate = activity.DB.SDATE;
            EndDate = activity.DB.EDATE;
            Result = activity.DB.EsitoID == ActivityOutcome.Positive;
        }

        [XmlElement("code")]
        public string Cau { get; set; }

        [XmlIgnore()]
        public DateTime? StartDate { get; set; }

        [XmlElement("sdate")]
        public string StartDateDescription { get { return StartDate.PackDateTime(); } set { StartDate = value.UnpackDateTime(); } }

        [XmlIgnore()]
        public DateTime? EndDate { get; set; }

        [XmlElement("edate")]
        public string EndDateDescription { get { return EndDate.PackDateTime(); } set { EndDate = value.UnpackDateTime(); } }

        [XmlIgnore()]
        public bool Result { get; set; }

        [XmlElement("result")]
        public string ResultDBValue { get { return Result ? "1" : "0"; } set {; } }

        [XmlArray("operations")]
        [XmlArrayItem("operation")]
        public List<BLDeviceOperation> Operations { get; set; }
    }
}
