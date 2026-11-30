using RETIAMM.Comm.Dlms;
using RETIAMM.Comm.Dlms.Attributes.LLSCP.Janz.Events;
using RETIAMM.Common.Apm;
using RETIAMM.Contracts.Devices;
using RETIAMM.Contracts.Devices.Readings;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace RETIAMM.Comm.Tasks.Dlms.LLSCP.Janz
{
    public abstract class HistoricalEventsDataDownloaderForJanz
    {
        private DeviceEventsSearchCriteria SearchCriteria;
        protected IDeviceValue<DeviceEventsSearchResult> Store;

        public HistoricalEventsDataDownloaderForJanz(DeviceActivityTaskBaseForDlms<Exception> task, IDeviceOperation ope)
        {
            this.Task = task;
            this.ReadOperation = ope;

            SearchCriteria = new DeviceEventsSearchCriteria();
        }        

        public void DoIt()
        {
            Task.IsProgressIndeterminate = true;

            PerformPreLoadSequence();

            SetupSearchCriteria();

            string progressDescription = ReadOperationDescription;
            if (!Task.CanPerform(progressDescription, 0))
                throw new TaskCanceledException();

            Task.PerformOperation(ReadOperation, CaptureObjectsAttribute);
            if (ReadOperation.Result != DeviceOperationResult.Successful)
                throw new InvalidOperationException(ReadOperation.ResultDescription);

            CollectItems();            
        }

        protected virtual void SetupSearchCriteria()
        {
            IDeviceValues valuesForWriting = Task.Activity.ValuesForWriting;
            IDevice device = Task.Activity.Device;

            SearchCriteria.GetValuesFrom(GetSearchCriteria());

            if (SearchCriteria == null)
                SearchCriteria = new DeviceEventsSearchCriteria();

            if (!SearchCriteria.To.HasValue)
                SearchCriteria.To = device.LocalTime.IsValid
                    ? device.LocalTime.Value.AddDays(1)
                    : DateTime.Now;

            if (!SearchCriteria.From.HasValue)
                SearchCriteria.From = SearchCriteria.To.Value.AddYears(-1);

            Store = GetDeviceValue();
            Store.SetValue(new DeviceEventsSearchResult());
            Store.Value.SearchCriteria.GetValuesFrom(SearchCriteria);

            CaptureObjectsAttribute.SetValue(SearchCriteria);
        }

        protected void CollectItems()
        {
            Store.Value.Events.AddRange(CaptureObjectsAttribute.GetSearchResult.Events);
        }

        public int ResultNumber { get { return Store.Value.Events.Count; } }

        protected abstract DeviceEventsSearchCriteria GetSearchCriteria();
        protected abstract IDeviceValue<DeviceEventsSearchResult> GetDeviceValue();
        protected DeviceActivityTaskBaseForDlms<Exception> Task { get; private set; }
        protected IDeviceOperation ReadOperation { get; private set; }
        protected abstract void PerformPreLoadSequence();
        protected abstract string ReadOperationDescription { get; set; }        
        protected abstract EventLogCaptureObjectsBaseForJanzAttribute CaptureObjectsAttribute { get; }
    }
}