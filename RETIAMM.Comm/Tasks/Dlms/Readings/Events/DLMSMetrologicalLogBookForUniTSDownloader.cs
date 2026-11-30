using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using RETIAMM.Contracts.Devices;
using ClientResources = RETIAMM.Resources.ResourcesHelper;
using RETIAMM.Comm.Dlms.Types.Readings.Events;
using RETIAMM.Contracts.Devices.Readings.Events;
using RETIAMM.Comm.Dlms.Attributes.UniTS.Readings.Events;
using RETIAMM.Comm.Dlms;

namespace RETIAMM.Comm.Tasks.Dlms.Readings.Events
{
    public class DLMSMetrologicalLogBookForUniTSDownloader : DLMSHistoricalDataDownloader
    {
        private const int DefaultMetrologicalLogBookMaxBuffer = 7;
        private MetrologicalLogBookEntriesInUseForUniTSAttribute _attrMetrologicalLogBookEntriesInUse;
        private MetrologicalEventCounterForUniTSAttribute _attrMetrologicalEventCounter;
        private MetrologicalLogBookCaptureObjectsForUniTSAttribute _attrMetrologicalLogBookCaptureObjects;
        private DLMSMetrologicalEventLogbookCaptureObjectSearch _fldSearch;
        private int _currentToIndex;

        public DLMSMetrologicalLogBookForUniTSDownloader(DeviceActivityTaskBaseForDlms<Exception> task, IDeviceOperation ope)
            : base(task, ope)
        {
            ReadOperationDescriptionMask = ClientResources.GetResourceString("DownloadingMetrologicalEventReadingsMask");
            _attrMetrologicalLogBookEntriesInUse = new MetrologicalLogBookEntriesInUseForUniTSAttribute(Task.Activity.Device);
            _attrMetrologicalEventCounter = new MetrologicalEventCounterForUniTSAttribute(Task.Activity.Device);
            _attrMetrologicalLogBookCaptureObjects = new MetrologicalLogBookCaptureObjectsForUniTSAttribute(Task.Activity.Device);
            _fldSearch = new DLMSMetrologicalEventLogbookCaptureObjectSearch();
        }

        protected override string ReadOperationDescriptionMask { get; set; }

        protected override void PerformPreLoadSequence()
        {
            IDeviceSequence sequencePreLoad = Task.CreateTemporarySequence();

            IDeviceOperation opeReadMetrologicalLogBookEntries = sequencePreLoad.Add(DeviceOperationType.LBM_G);
            opeReadMetrologicalLogBookEntries.IsMandatory = true;
            Task.PerformOperation(opeReadMetrologicalLogBookEntries, _attrMetrologicalLogBookEntriesInUse);
            if (opeReadMetrologicalLogBookEntries.Result != DeviceOperationResult.Successful)
                throw new InvalidOperationException(opeReadMetrologicalLogBookEntries.ResultDescription);

            IDeviceOperation opeReadMetrologicalLogBookCounter = sequencePreLoad.Add(DeviceOperationType.LMC_G);
            opeReadMetrologicalLogBookCounter.IsMandatory = true;
            Task.PerformOperation(opeReadMetrologicalLogBookCounter, _attrMetrologicalEventCounter);
            if (opeReadMetrologicalLogBookCounter.Result != DeviceOperationResult.Successful)
                throw new InvalidOperationException(opeReadMetrologicalLogBookCounter.ResultDescription);
        }

        protected override int MaxBufferSize
        {
            get
            {
                int maxBufferSize = Task.Adapter.Device.Model.MetrologicalLogBookProfileMaxBufferLength;
                return maxBufferSize > 0 ? maxBufferSize : DefaultMetrologicalLogBookMaxBuffer;
            }
        }

        protected override uint ToDownloadItemsCount
        {
            get
            {
                return _attrMetrologicalLogBookEntriesInUse.Value;
            }
        }

        protected override DLMSFieldBase CaptureObjects
        {
            get
            {
                return _attrMetrologicalLogBookCaptureObjects;
            }
        }

        private void SetupSearchCriteriaCore(int toIndex)
        {
            _currentToIndex = toIndex;
            _fldSearch.ToIndex = (ushort)_currentToIndex;

            int fromIndex = _fldSearch.ToIndex - MaxBufferSize + 1;
            if (fromIndex < 0)
                fromIndex = 0;
            _fldSearch.FromIndex = (ushort)fromIndex;

            _attrMetrologicalLogBookCaptureObjects.SetValue(_fldSearch);
        }

        protected override void SetupSearchCriteria()
        {
            Task.Adapter.Device.MetrologicalEventLogBookCaptureObjects.Value = new List<MetrologicalEventLogBookCaptureObjects>();
            SetupSearchCriteriaCore(_attrMetrologicalEventCounter.Value);
        }

        protected override void SetupNextSearchCriteria()
        {
            SetupSearchCriteriaCore(_fldSearch.FromIndex - 1);
        }

        protected override int CollectItems()
        {
            Task.Adapter.Device.MetrologicalEventLogBookCaptureObjects.Value.AddRange(_fldSearch.Results);
            return _fldSearch.Results.Count;
        }

        protected override bool IsSearchApplicable()
        {
            return _currentToIndex >= 0;
        }
    }
}