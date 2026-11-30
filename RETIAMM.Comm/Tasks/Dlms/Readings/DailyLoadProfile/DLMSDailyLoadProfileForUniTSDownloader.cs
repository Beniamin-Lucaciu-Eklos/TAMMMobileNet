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

namespace RETIAMM.Comm.Tasks.Dlms.Readings.DailyLoadProfile
{
    public class DLMSDailyLoadProfileForUniTSDownloader : DLMSHistoricalDataDownloader
    {
        private const int DefaultDailyLoadProfileMaxBuffer = 7;
        private DailyLoadProfileEntriesInUseForUniTSAttribute _attrDailyLoadProfileEntriesInUse;
        private DailyLoadProfileCaptureObjectsForUniTSAttribute _attrDailyLoadProfileCaptureObjects;
        private DLMSDailyLoadProfileCaptureObjectsSearch _fldSearch;

        public DLMSDailyLoadProfileForUniTSDownloader(DeviceActivityTaskBaseForDlms<Exception> task, IDeviceOperation ope)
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

        private void SetupSearchCriteriaCore(DateTime toIndex)
        {
            _fldSearch.ToIndex = toIndex.ToUnixSeconds();
            _fldSearch.FromIndex = (uint)(_fldSearch.ToIndex - MaxBufferSize * 86400);
            _fldSearch.FromIndex = _fldSearch.FromIndex >= 0 ? _fldSearch.FromIndex : (uint)0;
            _attrDailyLoadProfileCaptureObjects.SetValue(_fldSearch);
        }

        protected override void SetupSearchCriteria()
        {
            Task.Adapter.Device.DailyLoadProfileCaptureObjects.Value = new List<DailyLoadProfileCaptureObjects>();
            SetupSearchCriteriaCore(DateTime.Now.Date.AddDays(1).AddSeconds(-1));
        }

        protected override void SetupNextSearchCriteria()
        {
            SetupSearchCriteriaCore(_fldSearch.FromIndex.UnixSecondsToUtcTime());
        }

        protected override int CollectItems()
        {
            Task.Adapter.Device.DailyLoadProfileCaptureObjects.Value.InsertRange(0, _fldSearch.Results);
            return _fldSearch.Results.Count;
        }

        protected override bool IsSearchApplicable()
        {
            return _fldSearch.ToIndex >= 0;
        }
    }
}