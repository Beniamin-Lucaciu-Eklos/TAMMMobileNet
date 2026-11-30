using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using RETIAMM.Contracts.Devices;
using ClientResources = RETIAMM.Resources.ResourcesHelper;
using RETIAMM.Contracts.Devices.Readings.Events;
using RETIAMM.Comm.Dlms.Types.Readings.Events;
using RETIAMM.Comm.Dlms.Attributes.UniTS.Readings.Events;
using RETIAMM.Comm.Dlms;

namespace RETIAMM.Comm.Tasks.Dlms.Readings.Events
{
    public class DLMSEventLogBookForUniTSDownloader : DLMSHistoricalDataDownloader
    {
        private const int DefaultEventLogBookMaxBuffer = 7;
        private EventLogBookEntriesInUseForUniTSAttribute _attrEventLogBookEntriesInUse;
        private EventCounterForUniTSAttribute _attrEventCounter;
        private EventLogBookCaptureObjectsForUniTSAttribute _attrEventLogBookCaptureObjects;
        private DLMSEventLogbookCaptureObjectSearch _fldSearch;
        private int _currentToIndex;

        public DLMSEventLogBookForUniTSDownloader(DeviceActivityTaskBaseForDlms<Exception> task, IDeviceOperation ope)
            : base(task, ope)
        {
            ReadOperationDescriptionMask = ClientResources.GetResourceString("DownloadingEventReadingsMask");

            _attrEventLogBookEntriesInUse = new EventLogBookEntriesInUseForUniTSAttribute(Task.Activity.Device);
            _attrEventCounter = new EventCounterForUniTSAttribute(Task.Activity.Device);
            _attrEventLogBookCaptureObjects = new EventLogBookCaptureObjectsForUniTSAttribute(Task.Activity.Device);
            _fldSearch = new DLMSEventLogbookCaptureObjectSearch();
        }

        protected override string ReadOperationDescriptionMask { get; set; }

        protected override void PerformPreLoadSequence()
        {
            IDeviceSequence sequencePreLoad = Task.CreateTemporarySequence();

            IDeviceOperation opeReadEventLogBookEntries = sequencePreLoad.Add(DeviceOperationType.LBE_G);
            opeReadEventLogBookEntries.IsMandatory = true;
            Task.PerformOperation(opeReadEventLogBookEntries, _attrEventLogBookEntriesInUse);
            if (opeReadEventLogBookEntries.Result != DeviceOperationResult.Successful)
                throw new InvalidOperationException(opeReadEventLogBookEntries.ResultDescription);

            IDeviceOperation opeReadEventLogBookCounter = sequencePreLoad.Add(DeviceOperationType.LEC_G);
            opeReadEventLogBookCounter.IsMandatory = true;
            Task.PerformOperation(opeReadEventLogBookCounter, _attrEventCounter);
            if (opeReadEventLogBookCounter.Result != DeviceOperationResult.Successful)
                throw new InvalidOperationException(opeReadEventLogBookCounter.ResultDescription);
        }

        protected override int MaxBufferSize
        {
            get
            {
                int maxBufferSize = Task.Adapter.Device.Model.EventLogBookProfileMaxBufferLength;
                return maxBufferSize > 0 ? maxBufferSize : DefaultEventLogBookMaxBuffer;
            }
        }

        protected override uint ToDownloadItemsCount
        {
            get
            {
                return _attrEventLogBookEntriesInUse.Value;
            }
        }

        protected override DLMSFieldBase CaptureObjects
        {
            get
            {
                return _attrEventLogBookCaptureObjects;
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

            _attrEventLogBookCaptureObjects.SetValue(_fldSearch);
        }

        protected override void SetupSearchCriteria()
        {
            Task.Adapter.Device.EventLogBookCaptureObjects.Value = new List<EventLogBookCaptureObjects>();
            SetupSearchCriteriaCore(_attrEventCounter.Value);
        }

        protected override void SetupNextSearchCriteria()
        {
            SetupSearchCriteriaCore(_fldSearch.FromIndex - 1);
        }

        protected override int CollectItems()
        {
            Task.Adapter.Device.EventLogBookCaptureObjects.Value.AddRange(_fldSearch.Results);
            return _fldSearch.Results.Count;
        }

        protected override bool IsSearchApplicable()
        {
            return _currentToIndex >= 0;
        }
    }
}