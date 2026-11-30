using RETIAMM.Comm.Dlms;
using RETIAMM.Common;
using RETIAMM.Contracts.Apm;
using RETIAMM.Contracts.Devices;
using RETIAMM.Contracts.WorkOrder;
using RETIAMM.Common.Extensions;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using ClientResources = RETIAMM.Resources.ResourcesHelper;
using RETIAMM.Common.Apm;
using RETIAMM.Contracts;
using RETIAMM.Comm.Dlms.Layers;
using RETIAMM.Contracts.Devices.Readings.Enrolling;
using RETIAMM.Comm.Dlms.Types.Readings.DailyLoadProfile;
using RETIAMM.Contracts.Devices.Readings.Billing;
using RETIAMM.Comm.Dlms.Types.Readings.Events;
using RETIAMM.Contracts.Devices.Readings.Events;
using RETIAMM.Comm.Dlms.Types.General;
using RETIAMM.Comm.Dlms.Attributes.LLSCP.Janz.Events;
using RETIAMM.Contracts.Devices.Readings;
using RETIAMM.Comm.Dlms.Attributes.LLSCP.Janz.Billing;

namespace RETIAMM.Comm.Tasks.Dlms.Meter
{
    public class ReadDeviceContentForMeterEEDLMSActivityTask : DeviceActivityTaskBaseForDlms<Exception>
    {
        public ReadDeviceContentForMeterEEDLMSActivityTask(DLMSDeviceAdapter adapter, IDeviceActivity activity)
            : base(adapter, activity)
        {
        }

        protected override void OnStartTask(IAsyncResult<Exception> asyncResult)
        {
            try
            {
                Activity.CurrentSequence.RemoveAll();

                IsProgressIndeterminate = true;
                if (!CanPerform(ClientResources.GetResourceString("StartCommunication"), 0))
                    throw new TaskCanceledException();

                Adapter.ConnectTalkerWithIdentity(true, null);

                PrepareDefaultValues();
                PreparePendingOperations();
                PerformPendingSequenceOperations();

#if DEBUG
                /*
                
                IDeviceOperation ope2Current = Activity.CurrentSequence.AddIfSupported(DeviceOperationType.DBG_R);
                LoadProfilePeriod1CaptureObjectsForJanzAttribute _attr = new LoadProfilePeriod1CaptureObjectsForJanzAttribute(Activity.Device);
                _attr.SetValue(new Contracts.Devices.Readings.DeviceReadingsSearchCriteria() { From = new DateTime(2018,9,3,15,15,0), To = new DateTime(2018, 9, 3, 17, 45, 0) });
                PerformOperation(ope2Current, _attr);
                DeviceReadingsSearchResult search = _attr.GetSearchResult;

                IDeviceOperation ope2Current = Activity.CurrentSequence.AddIfSupported(DeviceOperationType.DBG_R);
                DataOfBillingPeriod1CaptureObjectsForJanzAttribute _attr = new DataOfBillingPeriod1CaptureObjectsForJanzAttribute(Activity.Device);
                _attr.SetValue(new Contracts.Devices.Readings.DeviceReadingsSearchCriteria() { From = new DateTime(2000, 1, 1), To = new DateTime(2018, 9, 1) });
                PerformOperation(ope2Current, _attr);
                DeviceReadingsSearchResult search = _attr.GetSearchResult;

                
                IDeviceOperation opeEntries = Activity.CurrentSequence.AddIfSupported(DeviceOperationType.DBG_G);
                FirmwareEventEntriesInUseForJanzAttribute _attrEntries = new FirmwareEventEntriesInUseForJanzAttribute(Activity.Device);
                PerformOperation(opeEntries, _attrEntries);

                IDeviceOperation ope2Current = Activity.CurrentSequence.AddIfSupported(DeviceOperationType.DBG_R);
                FirmwareEventLogCaptureObjectsForJanzAttribute _attr = new FirmwareEventLogCaptureObjectsForJanzAttribute(Activity.Device);
                _attr.SetValue(new Contracts.Devices.Readings.DeviceEventsSearchCriteria() { From = new DateTime(2000,1,1), To = new DateTime(2018, 9, 1) });                
                PerformOperation(ope2Current, _attr);
                DeviceEventsSearchResult search = _attr.GetSearchResult;

                _attr.SetValue(new Contracts.Devices.Readings.DeviceEventsSearchCriteria() { From = new DateTime(2018, 8, 31), To = new DateTime(2018, 8, 31,23,23,59) });
                PerformOperation(ope2Current, _attr);
                search = _attr.GetSearchResult;
                */
#endif

                if (RETIAMMDebug.DEBUG_COMM_DEMO)
                    DLMSDemoValuesStore.Instance.AcknowledgeReading(Activity.Device);

                Adapter.DisconnectTalker(Adapter.CurrentSettings);

                asyncResult.SetAsCompleted(null, false);
            }
            catch (Exception ex)
            {
                TULogger.WriteError(ex);
                try
                {
                    Adapter.DisconnectTalker(Adapter.CurrentSettings.ForForcedDisconnection<DLMSSettings>());
                }
                catch
                {
                    //intentionally empty
                }
                asyncResult.SetAsCompleted(ex, false);
            }
        }

        protected override void PrepareDefaultValues()
        {
            IDeviceValues valuesForReading = Activity.Device;

            //EX99: TODO: do it for EE fields
            //valuesForReading.VB.UnitMeasure = UnitMeasures.SMc;
        }

        protected override void PreparePendingOperations()
        {
            Activity.CurrentSequence.AddIfSupported(DeviceOperationType.SRN_G);
            Activity.CurrentSequence.AddIfSupported(DeviceOperationType.MPI_G);
            Activity.CurrentSequence.AddIfSupported(DeviceOperationType.GDI_G);
            Activity.CurrentSequence.AddIfSupported(DeviceOperationType.CLO_G);
            Activity.CurrentSequence.AddIfSupported(DeviceOperationType.TZO_G);
            Activity.CurrentSequence.AddIfSupported(DeviceOperationType.DST_G);
            Activity.CurrentSequence.AddIfSupported(DeviceOperationType.SPS_G);
            Activity.CurrentSequence.AddIfSupported(DeviceOperationType.FWV_G);
            Activity.CurrentSequence.AddIfSupported(DeviceOperationType.TEN_G);
            Activity.CurrentSequence.AddIfSupported(DeviceOperationType.VGI_G);
            Activity.CurrentSequence.AddIfSupported(DeviceOperationType.SMO_G);
            Activity.CurrentSequence.AddIfSupported(DeviceOperationType.APN_G);
            Activity.CurrentSequence.AddIfSupported(DeviceOperationType.PPP_G);
            Activity.CurrentSequence.AddIfSupported(DeviceOperationType.PIN_G);
            Activity.CurrentSequence.AddIfSupported(DeviceOperationType.SAC_G);
            Activity.CurrentSequence.AddIfSupported(DeviceOperationType.LPS_G);
            Activity.CurrentSequence.AddIfSupported(DeviceOperationType.CAL_G);
            Activity.CurrentSequence.AddIfSupported(DeviceOperationType.INR_G);

#if DEBUG
            //Activity.CurrentSequence.AddIfSupported(DeviceOperationType.DBG_R);
            //Activity.CurrentSequence.AddIfSupported(DeviceOperationType.DBG_A);
            //Activity.CurrentSequence.AddIfSupported(DeviceOperationType.DBG_G);
#endif
        }

        protected override Exception DefaultResult { get { return new InvalidOperationException(); } }
    }
}