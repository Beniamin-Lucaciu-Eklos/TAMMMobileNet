using RETIAMM.Contracts.Devices;
using RETIAMM.Contracts.WorkOrder;
using RETIAMM.Common.Extensions;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using RETIAMM.BL.Devices.Models;

namespace RETIAMM.BL.App2App
{
    public class App2AppParametersData
    {
        public App2AppParametersData(string defaultOutputPath, string odlPathFileName, string outputPathFileName)
        {
            DefaultOutputPath = defaultOutputPath;
            ODLPathFileName = odlPathFileName;
            OutputPathFilename = outputPathFileName;
            ActivityCauses = new List<DeviceActivityCauses>();
        }

        public string DefaultOutputPath { get; private set; }

        public string ODLPathFileName { get; private set; }

        public string OutputPathFilename { get; private set; }

        public string WFACode { get; set; }

        public string Idn { get; set; }

        public string Username { get; set; }

        public string Password { get; set; }

        public string SerialNumber { get; set; }

        public string MeteringPointID { get; set; }

        public DeviceModelNames ModelName { get; set; }

        public string ActivityCausesCsvList { get; set; }

        public List<DeviceActivityCauses> ActivityCauses { get; private set; }

        public App2AppMode Mode { get { return !ODLPathFileName.IsNullOrEmpty() ? App2AppMode.XmlMode : App2AppMode.FlatMode; } }

        public bool HasSerialNumber { get { return !SerialNumber.IsNullOrEmpty(); } }

        public bool HasMeteringPointID { get { return !MeteringPointID.IsNullOrEmpty(); } }

        public bool HasActivityCauses { get { return ActivityCauses.Count > 0; } }

        public string SimPin { get; set; }

        public string SimTel { get; set; }

        public string Apn { get; set; }

        public string ApnUser { get; set; }

        public string ApnPassword { get; set; }

    }
}
