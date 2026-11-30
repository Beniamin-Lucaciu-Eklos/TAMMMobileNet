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

namespace RETIAMM.Comm.Tasks.Dlms.LLSCP.Janz
{
    public class FinishedQualityEventsForJanzDownloader : HistoricalEventsDataDownloaderForJanz
    {
        private FinishedPowerQualityEventLogCaptureObjectsForJanzAttribute _attrCaptureObjects;
        private DeviceEventsSearchResult _attrSearchSearchResult;

        public FinishedQualityEventsForJanzDownloader(DeviceActivityTaskBaseForDlms<Exception> task, IDeviceOperation ope)
            : base(task, ope)
        {
            ReadOperationDescription = ClientResources.GetResourceString("DownloadingFinishedPowerQualityEvents");
            _attrCaptureObjects = new FinishedPowerQualityEventLogCaptureObjectsForJanzAttribute(Task.Activity.Device);
            _attrSearchSearchResult = new DeviceEventsSearchResult();
        }

        protected override string ReadOperationDescription { get; set; }

        protected override void PerformPreLoadSequence() { }

        protected override EventLogCaptureObjectsBaseForJanzAttribute CaptureObjectsAttribute
        {
            get
            {
                return _attrCaptureObjects;
            }
        }

        protected override DeviceEventsSearchCriteria GetSearchCriteria()
        {
            IDeviceValues valuesForWriting = Task.Activity.ValuesForWriting;
            return valuesForWriting.FinishedPowerQualityEventsSearchResult.Value.SearchCriteria;
        }

        protected override IDeviceValue<DeviceEventsSearchResult> GetDeviceValue()
        {
            return Task.Adapter.Device.FinishedPowerQualityEventsSearchResult;
        }
    }
}