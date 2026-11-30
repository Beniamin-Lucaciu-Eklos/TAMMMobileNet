using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using RETIAMM.Contracts.Devices;
using ClientResources = RETIAMM.Resources.ResourcesHelper;
using RETIAMM.Contracts.Devices.Readings.Events;
using RETIAMM.Comm.Dlms.Attributes.UniTS.Readings.Events;
using RETIAMM.Comm.Dlms;
using RETIAMM.Comm.Tasks.Dlms.Readings;
using RETIAMM.Comm.Dlms.Attributes.LLSCP.Readings.Events;
using RETIAMM.Comm.Dlms.Types.Readings.Events.ItronGallus;

namespace RETIAMM.Comm.Tasks.Dlms.LLSCP.ItronGallus
{
    public class DLMSLLSCPEventLogBookForItronGallusCellDownloader : DLMSHistoricalDataDownloader
    {
        private const int DefaultEventLogBookMaxBuffer = 5;
        private EventLogBookEntriesInUseForUniTSAttribute _attrEventLogBookEntriesInUse;
        private EventLogBookCaptureObjectsForItronGallusAttribute _attrEventLogBookCaptureObjects;
        private DLMSItronGallusEventLogbookCaptureObjectSearch _fldSearch;
        private int _currentToIndex;

        public DLMSLLSCPEventLogBookForItronGallusCellDownloader(DeviceActivityTaskBaseForDlms<Exception> task, IDeviceOperation ope)
            : base(task, ope)
        {
            ReadOperationDescriptionMask = ClientResources.GetResourceString("DownloadingEventReadingsMask");
            _attrEventLogBookEntriesInUse = new EventLogBookEntriesInUseForUniTSAttribute(Task.Activity.Device);
            _attrEventLogBookCaptureObjects = new EventLogBookCaptureObjectsForItronGallusAttribute(Task.Activity.Device);
            _fldSearch = new DLMSItronGallusEventLogbookCaptureObjectSearch();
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

            if (_currentToIndex < 0)
                _currentToIndex = 0;

            _fldSearch.ToIndex = (ushort)_currentToIndex;
           _fldSearch.FromIndex = 0;

            _attrEventLogBookCaptureObjects.SetValue(_fldSearch);
        }

        protected override void SetupSearchCriteria()
        {
            Task.Adapter.Device.EventLogBookCaptureObjects.Value = new List<EventLogBookCaptureObjects>();

            SetupSearchCriteriaCore(Task.Adapter.Device.EventLogBookEntriesCount.IsValid ? (int)Task.Adapter.Device.EventLogBookEntriesCount.Value : 65535);
        }

        protected override void SetupNextSearchCriteria()
        {
            int minEventCounter = _currentToIndex -1;

            if (_fldSearch.Results != null && _fldSearch.Results.Count > 0)
            {
                minEventCounter = _fldSearch.Results.OrderByDescending(x => x.EventCounter).Last().EventCounter -1;
            }

            SetupSearchCriteriaCore(minEventCounter);
        }

        protected override int CollectItems()
        {
            Task.Adapter.Device.EventLogBookCaptureObjects.Value.AddRange(_fldSearch.Results);
            return _fldSearch.Results.Count;
        }

        protected override bool IsSearchApplicable()
        {
            return _fldSearch.Results != null && _fldSearch.Results.Count > 0 && _currentToIndex > 0;
        }
    }
}