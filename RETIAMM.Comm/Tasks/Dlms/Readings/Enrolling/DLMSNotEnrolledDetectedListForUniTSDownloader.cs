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
    public class DLMSNotEnrolledDetectedListForUniTSDownloader : DLMSHistoricalDataDownloader
    {
        private const int DefaultNotEnrolledMaxBuffer = int.MaxValue;
        private NotEnrolledDetectedListEntriesInUseForUniTSAttribute _attrNotEnrolledDetectedListEntriesInUse;
        private NotEnrolledDetectedListCaptureObjectsForUniTSAttribute _attrNotEnrolledDetectedListCaptureObjects;
        private DLMSEnrollingDetectedListCaptureObjectsSearch<NotEnrolledDetectedListCaptureObjectsForUniTSAttribute.DLMSNotEnrolledDetectedListCaptureObjects> _fldSearch;

        public DLMSNotEnrolledDetectedListForUniTSDownloader(DeviceActivityTaskBaseForDlms<Exception> task, IDeviceOperation ope)
            : base(task, ope)
        {
            ReadOperationDescriptionMask = ClientResources.GetResourceString("DownloadingNotEnrolledDetectedListReadingsMask");
            _attrNotEnrolledDetectedListEntriesInUse = new NotEnrolledDetectedListEntriesInUseForUniTSAttribute(Task.Activity.Device);
            _attrNotEnrolledDetectedListCaptureObjects = new NotEnrolledDetectedListCaptureObjectsForUniTSAttribute(Task.Activity.Device);
            _fldSearch = new DLMSEnrollingDetectedListCaptureObjectsSearch<NotEnrolledDetectedListCaptureObjectsForUniTSAttribute.DLMSNotEnrolledDetectedListCaptureObjects>();
        }

        protected override string ReadOperationDescriptionMask { get; set; }

        protected override void PerformPreLoadSequence()
        {
            IDeviceSequence sequencePreLoad = Task.CreateTemporarySequence();

            IDeviceOperation opeReadNotEnrolledEntries = sequencePreLoad.Add(DeviceOperationType.NED_G);
            opeReadNotEnrolledEntries.IsMandatory = true;
            Task.PerformOperation(opeReadNotEnrolledEntries, _attrNotEnrolledDetectedListEntriesInUse);
            if (opeReadNotEnrolledEntries.Result != DeviceOperationResult.Successful)
                throw new InvalidOperationException(opeReadNotEnrolledEntries.ResultDescription);

        }

        protected override int MaxBufferSize { get { return DefaultNotEnrolledMaxBuffer; } }

        protected override uint ToDownloadItemsCount
        {
            get
            {
                return _attrNotEnrolledDetectedListEntriesInUse.Value;
            }
        }

        protected override DLMSFieldBase CaptureObjects
        {
            get
            {
                return _attrNotEnrolledDetectedListCaptureObjects;
            }
        }

        private void SetupSearchCriteriaCore(DateTime toIndex)
        {
            _fldSearch.ToIndex = toIndex.ToUnixSeconds();
            _fldSearch.FromIndex = 0;
            _fldSearch.FromIndex = _fldSearch.FromIndex >= 0 ? _fldSearch.FromIndex : (uint)0;
            _attrNotEnrolledDetectedListCaptureObjects.SetValue(_fldSearch);
        }

        protected override void SetupSearchCriteria()
        {
            Task.Adapter.Device.NotEnrolledDetectedListCaptureObjects.Value = new List<EnrollingCaptureObjects>();
            SetupSearchCriteriaCore(DateTime.UtcNow.Date.AddDays(1).AddSeconds(-1));
        }

        protected override void SetupNextSearchCriteria()
        {
            //nothing to do here
        }

        protected override int CollectItems()
        {
            Task.Adapter.Device.NotEnrolledDetectedListCaptureObjects.Value.AddRange(_fldSearch.Results);
            return _fldSearch.Results.Count;
        }

        protected override bool IsSearchApplicable()
        {
            return _fldSearch.ToIndex >= 0;
        }
    }
}