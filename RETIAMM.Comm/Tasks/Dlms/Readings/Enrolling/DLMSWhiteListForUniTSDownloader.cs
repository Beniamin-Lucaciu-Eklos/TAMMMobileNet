using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using RETIAMM.Contracts.Devices;
using ClientResources = RETIAMM.Resources.ResourcesHelper;
using RETIAMM.Comm.Dlms.Types.Readings.Enrolling;
using RETIAMM.Contracts.Devices.Readings.Enrolling;
using RETIAMM.Common.Extensions;
using RETIAMM.Comm.Dlms.Attributes.UniTS.Readings.Enrolling;
using RETIAMM.Comm.Dlms;

namespace RETIAMM.Comm.Tasks.Dlms.Readings.Enrolling
{
    public class DLMSWhiteListForUniTSDownloader : DLMSHistoricalDataDownloader
    {
        private const int DefaultWhiteListMaxBuffer = int.MaxValue;
        private WhiteListEntriesInUseForUniTSAttribute _attrWhiteListEntriesInUse;
        private WhiteListCaptureObjectsForUniTSAttribute _attrWhiteListCaptureObjects;
        private DLMSEnrollingDetectedListCaptureObjectsSearch<WhiteListCaptureObjectsForUniTSAttribute.DLMSWhiteListCaptureObjects> _fldSearch;

        public DLMSWhiteListForUniTSDownloader(DeviceActivityTaskBaseForDlms<Exception> task, IDeviceOperation ope)
            : base(task, ope)
        {
            ReadOperationDescriptionMask = ClientResources.GetResourceString("DownloadingWhiteListReadingsMask");
            _attrWhiteListEntriesInUse = new WhiteListEntriesInUseForUniTSAttribute(Task.Activity.Device);
            _attrWhiteListCaptureObjects = new WhiteListCaptureObjectsForUniTSAttribute(Task.Activity.Device);
            _fldSearch = new DLMSEnrollingDetectedListCaptureObjectsSearch<WhiteListCaptureObjectsForUniTSAttribute.DLMSWhiteListCaptureObjects>();
        }

        protected override string ReadOperationDescriptionMask { get; set; }

        protected override void PerformPreLoadSequence()
        {
            IDeviceSequence sequencePreLoad = Task.CreateTemporarySequence();

            IDeviceOperation opeReadWhiteListEntries = sequencePreLoad.Add(DeviceOperationType.WHL_G);
            opeReadWhiteListEntries.IsMandatory = true;
            Task.PerformOperation(opeReadWhiteListEntries, _attrWhiteListEntriesInUse);
            if (opeReadWhiteListEntries.Result != DeviceOperationResult.Successful)
                throw new InvalidOperationException(opeReadWhiteListEntries.ResultDescription);
        }

        protected override int MaxBufferSize { get { return DefaultWhiteListMaxBuffer; } }

        protected override uint ToDownloadItemsCount
        {
            get
            {
                return _attrWhiteListEntriesInUse.Value;
            }
        }

        protected override DLMSFieldBase CaptureObjects
        {
            get
            {
                return _attrWhiteListCaptureObjects;
            }
        }

        private void SetupSearchCriteriaCore(DateTime toIndex)
        {
            _fldSearch.ToIndex = toIndex.ToUnixSeconds();
            _fldSearch.FromIndex = 0;
            _fldSearch.FromIndex = _fldSearch.FromIndex >= 0 ? _fldSearch.FromIndex : (uint)0;
            _attrWhiteListCaptureObjects.SetValue(_fldSearch);
        }

        protected override void SetupSearchCriteria()
        {
            Task.Adapter.Device.WhiteListCaptureObjects.Value = new List<EnrollingCaptureObjects>();
            SetupSearchCriteriaCore(DateTime.UtcNow.Date.AddDays(1).AddSeconds(-1));
        }

        protected override void SetupNextSearchCriteria()
        {
            //nothing to do here
        }

        protected override int CollectItems()
        {
            Task.Adapter.Device.WhiteListCaptureObjects.Value.AddRange(_fldSearch.Results);
            return _fldSearch.Results.Count;
        }

        protected override bool IsSearchApplicable()
        {
            return _fldSearch.ToIndex >= 0;
        }
    }
}