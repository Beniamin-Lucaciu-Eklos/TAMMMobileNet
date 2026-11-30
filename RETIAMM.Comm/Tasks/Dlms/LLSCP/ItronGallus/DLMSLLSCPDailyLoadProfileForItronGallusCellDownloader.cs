using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using RETIAMM.Contracts.Devices;
using ClientResources = RETIAMM.Resources.ResourcesHelper;
using RETIAMM.Common.Extensions;
using RETIAMM.Contracts.Devices.Readings.Billing;
using RETIAMM.Comm.Dlms.Attributes.UniTS.Readings.DailyLoadProfile;
using RETIAMM.Comm.Dlms;
using RETIAMM.Comm.Tasks.Dlms.Readings;
using RETIAMM.Comm.Dlms.Attributes.LLSCP.Readings.DailyLoadProfile;
using RETIAMM.Comm.Dlms.Types.Readings.Events.ItronGallus;

namespace RETIAMM.Comm.Tasks.Dlms.LLSCP.ItronGallus
{
    public class DLMSLLSCPDailyLoadProfileForItronGallusCellDownloader : DLMSHistoricalDataDownloader
    {
        private DateTime lastToIndex = DateTime.Now;
        private const int DefaultDailyLoadProfileMaxBuffer = 5;
        private DailyLoadProfileEntriesInUseForUniTSAttribute _attrDailyLoadProfileEntriesInUse;
        private DailyLoadProfileCaptureObjectsForItronGallusAttribute _attrDailyLoadProfileCaptureObjects;
        private DLMSItronGallusDailyLoadProfileCaptureObjectsSearch _fldSearch;

        public DLMSLLSCPDailyLoadProfileForItronGallusCellDownloader(DeviceActivityTaskBaseForDlms<Exception> task, IDeviceOperation ope)
            : base(task, ope)
        {
            ReadOperationDescriptionMask = ClientResources.GetResourceString("DownloadingDailyLoadProfileReadingsMask");
            _attrDailyLoadProfileEntriesInUse = new DailyLoadProfileEntriesInUseForUniTSAttribute(Task.Activity.Device);
            _attrDailyLoadProfileCaptureObjects = new DailyLoadProfileCaptureObjectsForItronGallusAttribute(Task.Activity.Device);
            _fldSearch = new DLMSItronGallusDailyLoadProfileCaptureObjectsSearch();
        }

        protected override string ReadOperationDescriptionMask { get; set; }

        protected override void PerformPreLoadSequence()
        {
            IDeviceSequence sequencePreLoad = Task.CreateTemporarySequence();

            IDeviceOperation opeReadDailyLoadProfileEntries = sequencePreLoad.Add(DeviceOperationType.DLP_G);
            opeReadDailyLoadProfileEntries.IsMandatory = true;
            Task.PerformOperation(opeReadDailyLoadProfileEntries, _attrDailyLoadProfileEntriesInUse);
            if (opeReadDailyLoadProfileEntries.Result != DeviceOperationResult.Successful)
                throw new InvalidOperationException(opeReadDailyLoadProfileEntries.ResultDescription);
        }

        protected override int MaxBufferSize
        {
            get
            {
                int maxBufferSize = Task.Adapter.Device.Model.DailyLoadProfileMaxBufferLength;
                return maxBufferSize > 0 ? maxBufferSize : DefaultDailyLoadProfileMaxBuffer;
            }
        }

        protected override uint ToDownloadItemsCount
        {
            get
            {
                return _attrDailyLoadProfileEntriesInUse.Value;
            }
        }

        protected override DLMSFieldBase CaptureObjects
        {
            get
            {
                return _attrDailyLoadProfileCaptureObjects;
            }
        }

        private void SetupSearchCriteriaCore(DateTime toIndex)
        {
            lastToIndex = toIndex;
            _fldSearch.ToIndex = toIndex.ToUnixSeconds();
            _fldSearch.FromIndex = 0;
            _attrDailyLoadProfileCaptureObjects.SetValue(_fldSearch);
        }

        protected override void SetupSearchCriteria()
        {
            Task.Adapter.Device.DailyLoadProfileCaptureObjects.Value = new List<DailyLoadProfileCaptureObjects>();
            SetupSearchCriteriaCore(DateTime.Now.Date.AddDays(1).AddSeconds(-1));
        }

        protected override void SetupNextSearchCriteria()
        {
            DateTime toIndex = _fldSearch.Results != null 
                && _fldSearch.Results.Count > 0
                && (_fldSearch.Results[0].UnixTime.Year != 1970 && _fldSearch.Results[0].UnixTime.Month != 1 && _fldSearch.Results[0].UnixTime.Day != 1)
                ? _fldSearch.Results[0].UnixTime.AddDays(-1) : new DateTime(1970, 1, 1);

            SetupSearchCriteriaCore(toIndex);
        }

        protected override int CollectItems()
        {
            Task.Adapter.Device.DailyLoadProfileCaptureObjects.Value.InsertRange(0, _fldSearch.Results);
            return _fldSearch.Results.Count;
        }

        protected override bool IsSearchApplicable()
        {
            return _fldSearch.Results != null && _fldSearch.Results.Count > 0 && lastToIndex != DateTime.MinValue;
        }
    }
}