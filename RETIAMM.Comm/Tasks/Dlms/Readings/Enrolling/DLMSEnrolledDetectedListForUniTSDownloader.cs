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
    public class DLMSEnrolledDetectedListForUniTSDownloader : DLMSHistoricalDataDownloader
    {
        private const int DefaultEnrolledMaxBuffer = int.MaxValue;
        private EnrolledDetectedListEntriesInUseForUniTSAttribute _attrEnrolledDetectedListEntriesInUse;
        private EnrolledDetectedListCaptureObjectsForUniTSAttribute _attrEnrolledDetectedListCaptureObjects;
        private DLMSEnrollingDetectedListCaptureObjectsSearch<EnrolledDetectedListCaptureObjectsForUniTSAttribute.DLMSEnrolledDetectedListCaptureObjects> _fldSearch;

        public DLMSEnrolledDetectedListForUniTSDownloader(DeviceActivityTaskBaseForDlms<Exception> task, IDeviceOperation ope)
            : base(task, ope)
        {
            ReadOperationDescriptionMask = ClientResources.GetResourceString("DownloadingEnrolledDetectedListReadingsMask");
            _attrEnrolledDetectedListEntriesInUse = new EnrolledDetectedListEntriesInUseForUniTSAttribute(Task.Activity.Device);
            _attrEnrolledDetectedListCaptureObjects = new EnrolledDetectedListCaptureObjectsForUniTSAttribute(Task.Activity.Device);
            _fldSearch = new DLMSEnrollingDetectedListCaptureObjectsSearch<EnrolledDetectedListCaptureObjectsForUniTSAttribute.DLMSEnrolledDetectedListCaptureObjects>();
        }

        protected override string ReadOperationDescriptionMask { get; set; }

        protected override void PerformPreLoadSequence()
        {
            IDeviceSequence sequencePreLoad = Task.CreateTemporarySequence();

            IDeviceOperation opeReadEnrolledEntries = sequencePreLoad.Add(DeviceOperationType.EDL_G);
            opeReadEnrolledEntries.IsMandatory = true;
            Task.PerformOperation(opeReadEnrolledEntries, _attrEnrolledDetectedListEntriesInUse);
            if (opeReadEnrolledEntries.Result != DeviceOperationResult.Successful)
                throw new InvalidOperationException(opeReadEnrolledEntries.ResultDescription);
        }

        protected override int MaxBufferSize { get { return DefaultEnrolledMaxBuffer; } }

        protected override uint ToDownloadItemsCount
        {
            get
            {
                return _attrEnrolledDetectedListEntriesInUse.Value;
            }
        }

        protected override DLMSFieldBase CaptureObjects
        {
            get
            {
                return _attrEnrolledDetectedListCaptureObjects;
            }
        }

        private void SetupSearchCriteriaCore(DateTime toIndex)
        {
            _fldSearch.ToIndex = toIndex.ToUnixSeconds();
            _fldSearch.FromIndex = 0;
            _fldSearch.FromIndex = _fldSearch.FromIndex >= 0 ? _fldSearch.FromIndex : (uint)0;
            _attrEnrolledDetectedListCaptureObjects.SetValue(_fldSearch);
        }

        protected override void SetupSearchCriteria()
        {
            Task.Adapter.Device.EnrolledDetectedListCaptureObjects.Value = new List<EnrollingCaptureObjects>();
            SetupSearchCriteriaCore(DateTime.UtcNow.Date.AddDays(1).AddSeconds(-1));
        }

        protected override void SetupNextSearchCriteria()
        {
            //nothing to do here
        }

        protected override int CollectItems()
        {
            Task.Adapter.Device.EnrolledDetectedListCaptureObjects.Value.AddRange(_fldSearch.Results);
            return _fldSearch.Results.Count;
        }

        protected override bool IsSearchApplicable()
        {
            return _fldSearch.ToIndex >= 0;
        }
    }
}