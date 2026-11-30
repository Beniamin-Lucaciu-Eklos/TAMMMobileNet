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
using RETIAMM.Contracts.Devices.Readings;
using RETIAMM.Comm.Dlms.Attributes.LLSCP.Janz.Events;
using RETIAMM.Comm.Dlms.Attributes.LLSCP.Janz.Billing;

namespace RETIAMM.Comm.Tasks.Dlms.LLSCP.Janz
{
    public class LoadProfileForJanzDownloader : HistoricalLoadDataDownloaderForJanz
    {
        private LoadProfilePeriod1CaptureObjectsForJanzAttribute _attrCaptureObjects;
        private DeviceReadingsSearchResult _attrSearchSearchResult;
        private LoadProfilePeriod1CapturePeriodForJanzAttribute _attrPeriod;

        uint? DevicePeriod;

        public LoadProfileForJanzDownloader(DeviceActivityTaskBaseForDlms<Exception> task, IDeviceOperation ope)
            : base(task, ope)
        {
            ReadOperationDescription = ClientResources.GetResourceString("DownloadingTraceLoad");
            _attrCaptureObjects = new LoadProfilePeriod1CaptureObjectsForJanzAttribute(Task.Activity.Device);
            _attrSearchSearchResult = new DeviceReadingsSearchResult();
            _attrPeriod = new LoadProfilePeriod1CapturePeriodForJanzAttribute(Task.Activity.Device);
        }

        protected override DataKind Kind { get { return DataKind.Trace; } }

        protected override string ReadOperationDescription { get; set; }

        protected override void PerformPreLoadSequence()
        {
            IDeviceSequence sequencePreLoad = Task.CreateTemporarySequence();

            IDeviceOperation opeLoadProfilePeriod = sequencePreLoad.Add(DeviceOperationType.LPS_G);
            opeLoadProfilePeriod.IsMandatory = false;
            Task.PerformOperation(opeLoadProfilePeriod, _attrPeriod);
            if (opeLoadProfilePeriod.Result == DeviceOperationResult.Successful)
            {
                DevicePeriod = _attrPeriod.Value;
            }

        }

        protected override void SetupSearchCriteria()
        {            
            DeviceReadingSamplingKind samplingKind = DevicePeriod.HasValue && DevicePeriod.Value != 900 
                ? DeviceReadingSamplingKind.Other 
                : DeviceReadingSamplingKind.QHourly;

            _attrCaptureObjects.SetSamplingParameters(samplingKind, DevicePeriod);

            base.SetupSearchCriteria();
        }

        protected override LoadCaptureObjectsBaseForJanzAttribute CaptureObjectsAttribute
        {
            get
            {
                return _attrCaptureObjects;
            }
        }

        protected override DeviceReadingsSearchCriteria GetSearchCriteria()
        {
            IDeviceValues valuesForWriting = Task.Activity.ValuesForWriting;
            return valuesForWriting.TraceEnergySamples.Value.SearchCriteria;
        }

        protected override IDeviceValue<DeviceReadingsSearchResult> GetDeviceValue()
        {
            return Task.Adapter.Device.TraceEnergySamples;
        }
    }
}