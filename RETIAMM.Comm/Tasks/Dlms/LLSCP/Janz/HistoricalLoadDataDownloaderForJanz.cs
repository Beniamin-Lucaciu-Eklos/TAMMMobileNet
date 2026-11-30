using RETIAMM.Comm.Dlms;
using RETIAMM.Comm.Dlms.Attributes.LLSCP.Janz.Billing;
using RETIAMM.Comm.Dlms.Attributes.LLSCP.Janz.Events;
using RETIAMM.Common.Apm;
using RETIAMM.Contracts.Devices;
using RETIAMM.Contracts.Devices.Readings;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using RETIAMM.Common.Extensions;

namespace RETIAMM.Comm.Tasks.Dlms.LLSCP.Janz
{
    public abstract class HistoricalLoadDataDownloaderForJanz
    {
        private DeviceReadingsSearchCriteria SearchCriteria;
        protected IDeviceValue<DeviceReadingsSearchResult> Store;

        protected enum DataKind
        {
            Monthly,
            Daily,
            Trace,
        }

        public HistoricalLoadDataDownloaderForJanz(DeviceActivityTaskBaseForDlms<Exception> task, IDeviceOperation ope)
        {
            this.Task = task;
            this.ReadOperation = ope;

            SearchCriteria = new DeviceReadingsSearchCriteria();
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
                SearchCriteria = new DeviceReadingsSearchCriteria();

            if (!SearchCriteria.To.HasValue)
                SearchCriteria.To = device.LocalTime.IsValid
                    ? device.LocalTime.Value.AddDays(1)
                    : DateTime.Now;

            if (!SearchCriteria.From.HasValue)
                SearchCriteria.From = SearchCriteria.To.Value.AddYears(-1);

            Store = GetDeviceValue();
            Store.SetValue(new DeviceReadingsSearchResult());
            Store.Value.SearchCriteria.GetValuesFrom(SearchCriteria);

            if (Kind == DataKind.Monthly)
            {
                //La ricerca effettiva la faccio estendendo il range dato che 
                //i consumi di fine mese teoricamente vengono campionati
                //ogni 1 del mese alle 00 ma sono stati trovati anche a orari diversi
                //e cmq nella UI si mette il mese di competenza quindi se metto Febbraio in realtà
                //sul dispositivo devo cercare fino al 1 Marzo (almeno)
                //Aggiorno solo il dato di effettiva ricerca perchè sulla UI non voglio alterare i dati
                SearchCriteria.To = SearchCriteria.To.Value.ToNextMonthFirstDay();

            }

            CaptureObjectsAttribute.SetValue(SearchCriteria);
        }

        protected void CollectItems()
        {
            Store.Value.Readings.AddRange(CaptureObjectsAttribute.GetSearchResult.Readings);
        }

        public int ResultNumber { get { return Store.Value.Readings.Count; } }

        protected abstract DataKind Kind { get; }
        protected abstract DeviceReadingsSearchCriteria GetSearchCriteria();
        protected abstract IDeviceValue<DeviceReadingsSearchResult> GetDeviceValue();
        protected DeviceActivityTaskBaseForDlms<Exception> Task { get; private set; }
        protected IDeviceOperation ReadOperation { get; private set; }
        protected abstract void PerformPreLoadSequence();
        protected abstract string ReadOperationDescription { get; set; }
        protected abstract LoadCaptureObjectsBaseForJanzAttribute CaptureObjectsAttribute { get; }
    }
}