using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using RETIAMM.Contracts.Devices;
using ClientResources = RETIAMM.Resources.ResourcesHelper;
using RETIAMM.Common.Extensions;
using RETIAMM.Comm.Dlms.Types.Readings.DailyLoadProfile;
using RETIAMM.Contracts.Devices.Readings.Billing;
using RETIAMM.Comm.Dlms.Attributes.UniTS.Readings.DailyLoadProfile;
using RETIAMM.Comm.Dlms;
using RETIAMM.Comm.Tasks.Dlms.Readings;

namespace RETIAMM.Comm.Tasks.Dlms.UniTS.Meter.LandisGyr
{
    public class DailyLoadProfileForLandisGyr169DLMSUniTSDownloader : DLMSHistoricalDataDownloader
    {
        private static DateTime MaxToIndex = new DateTime(DateTime.Now.Year, DateTime.Now.Month, DateTime.Now.Day,0,0,0).AddDays(1);
        private static DateTime MinFromIndex = new DateTime(1970, 1, 1, 0, 0, 0);
        private DateTime LastFromIndex = MinFromIndex;
        private const int DefaultDailyLoadProfileMaxBuffer = 5;
        private DailyLoadProfileEntriesInUseForUniTSAttribute _attrDailyLoadProfileEntriesInUse;
        private DailyLoadProfileCaptureObjectsForUniTSAttribute _attrDailyLoadProfileCaptureObjects;
        private DLMSDailyLoadProfileCaptureObjectsSearch _fldSearch;

        public DailyLoadProfileForLandisGyr169DLMSUniTSDownloader(DeviceActivityTaskBaseForDlms<Exception> task, IDeviceOperation ope)
            : base(task, ope)
        {
            ReadOperationDescriptionMask = ClientResources.GetResourceString("DownloadingDailyLoadProfileReadingsMask");
            _attrDailyLoadProfileEntriesInUse = new DailyLoadProfileEntriesInUseForUniTSAttribute(Task.Activity.Device);
            _attrDailyLoadProfileCaptureObjects = new DailyLoadProfileCaptureObjectsForUniTSAttribute(Task.Activity.Device);
            _fldSearch = new DLMSDailyLoadProfileCaptureObjectsSearch();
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

        private void SetupSearchCriteriaCore(DateTime fromIndex)
        {
            LastFromIndex = fromIndex;
            _fldSearch.FromIndex = fromIndex.ToUnixSeconds();
            _fldSearch.ToIndex = MaxToIndex.ToUnixSeconds();
            _attrDailyLoadProfileCaptureObjects.SetValue(_fldSearch);
        }

        protected override void SetupSearchCriteria()
        {
            Task.Adapter.Device.DailyLoadProfileCaptureObjects.Value = new List<DailyLoadProfileCaptureObjects>();
            SetupSearchCriteriaCore(MinFromIndex);
        }

        protected override void SetupNextSearchCriteria()
        {
            DateTime fromIndex = MaxToIndex;

            if (_fldSearch.Results != null
                && _fldSearch.Results.Count > 0)
            {
                int lastIndex = _fldSearch.Results.Count -1;
                DateTime lastResult = _fldSearch.Results[lastIndex].UnixTime;
                fromIndex = new DateTime(lastResult.Year, lastResult.Month, lastResult.Day,0,0,0).AddDays(1);
            }

            SetupSearchCriteriaCore(fromIndex);
        }

        protected override int CollectItems()
        {
            Task.Adapter.Device.DailyLoadProfileCaptureObjects.Value.AddRange(_fldSearch.Results);
            return _fldSearch.Results.Count;
        }

        protected override bool IsSearchApplicable()
        {
            return _fldSearch.Results != null && _fldSearch.Results.Count > 0 && LastFromIndex < MaxToIndex;
        }
    }
}