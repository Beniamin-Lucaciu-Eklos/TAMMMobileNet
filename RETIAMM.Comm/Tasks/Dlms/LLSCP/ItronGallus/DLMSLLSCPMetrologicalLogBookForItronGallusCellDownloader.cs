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
    public class DLMSLLSCPMetrologicalLogBookForItronGallusCellDownloader : DLMSHistoricalDataDownloader
    {
        private const int DefaultMetrologicalLogBookMaxBuffer = 5;
        private MetrologicalLogBookEntriesInUseForUniTSAttribute _attrMetrologicalLogBookEntriesInUse;
        private MetrologicalLogBookCaptureObjectsForItronGallusAttribute _attrMetrologicalLogBookCaptureObjects;
        private DLMSItronGallusMetrologicalEventLogbookCaptureObjectSearch _fldSearch;
        private int _currentToIndex;

        public DLMSLLSCPMetrologicalLogBookForItronGallusCellDownloader(DeviceActivityTaskBaseForDlms<Exception> task, IDeviceOperation ope)
            : base(task, ope)
        {
            ReadOperationDescriptionMask = ClientResources.GetResourceString("DownloadingMetrologicalEventReadingsMask");
            _attrMetrologicalLogBookEntriesInUse = new MetrologicalLogBookEntriesInUseForUniTSAttribute(Task.Activity.Device);
            _attrMetrologicalLogBookCaptureObjects = new MetrologicalLogBookCaptureObjectsForItronGallusAttribute(Task.Activity.Device);
            _fldSearch = new DLMSItronGallusMetrologicalEventLogbookCaptureObjectSearch();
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

            if (_currentToIndex < 0)
                _currentToIndex = 0;

            _fldSearch.ToIndex = (ushort)_currentToIndex;
           _fldSearch.FromIndex = 0;

            _attrMetrologicalLogBookCaptureObjects.SetValue(_fldSearch);
        }

        protected override void SetupSearchCriteria()
        {
            Task.Adapter.Device.MetrologicalEventLogBookCaptureObjects.Value = new List<MetrologicalEventLogBookCaptureObjects>();

            SetupSearchCriteriaCore(Task.Adapter.Device.MetrologicalEventLogBookEntriesCount.IsValid ? (int)Task.Adapter.Device.MetrologicalEventLogBookEntriesCount.Value : 65535);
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
            Task.Adapter.Device.MetrologicalEventLogBookCaptureObjects.Value.AddRange(_fldSearch.Results);
            return _fldSearch.Results.Count;
        }

        protected override bool IsSearchApplicable()
        {
            return _fldSearch.Results != null && _fldSearch.Results.Count > 0 && _currentToIndex > 0;
        }
    }
}