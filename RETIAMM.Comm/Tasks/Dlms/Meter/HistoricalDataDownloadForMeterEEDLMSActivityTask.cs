using RETIAMM.Contracts.WorkOrder;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using RETIAMM.Contracts.Devices;
using ClientResources = RETIAMM.Resources.ResourcesHelper;
using RETIAMM.Contracts.Apm;
using RETIAMM.Common;
using RETIAMM.Comm.Tasks.Dlms.Readings.Events;
using RETIAMM.Comm.Dlms;
using RETIAMM.Comm.Tasks.Dlms.Readings.DailyLoadProfile;
using RETIAMM.Comm.Tasks.Dlms.Readings;
using RETIAMM.Common.Apm;
using RETIAMM.Comm.Tasks.Dlms.UniTS.Meter.LandisGyr;
using RETIAMM.Comm.Tasks.Dlms.LLSCP.ItronGallus;
using RETIAMM.Comm.Dlms.Layers;
using RETIAMM.Contracts;
using RETIAMM.Comm.Tasks.Dlms.LLSCP.Janz;
using RETIAMM.Resources;

namespace RETIAMM.Comm.Tasks.Dlms.Meter
{
    public class HistoricalDataDownloadForMeterEEDLMSActivityTask : DLMSHistoricalDataDownloadActivityTask
    {
        public HistoricalDataDownloadForMeterEEDLMSActivityTask(DLMSDeviceAdapter adapter, IDeviceActivity activity)
            : base(adapter, activity)
        {
        }

        protected override void OnStartTask(IAsyncResult<Exception> asyncResult)
        {
            Activity.CurrentSequence.RemoveAll();

            IDeviceValues valuesForWriting = Activity.ValuesForWriting;
            IDeviceOperation opeCurrent = null;
            try
            {
                IsProgressIndeterminate = true;
                if (!CanPerform(ClientResources.GetResourceString("StartCommunication"), 0))
                    throw new TaskCanceledException();

                Adapter.ConnectTalkerWithIdentity(false, null);

                //Consumi e trace
                if (valuesForWriting.IsMonthlyLoadProfileToBeDownloaded.Value)
                {
                    opeCurrent = Activity.CurrentSequence.AddIfSupported(DeviceOperationType.DML_R);
                    if (opeCurrent != null)
                    {
                        int? resultNumber = null;
                        if (Activity.Device.Model.Supports(SequenceModelParam.SEQUENCE_MONTHLY_LOAD_PROFILE_DOWNLOAD_JANZ_EE_DLMS))
                        {
                            DataOfBillingPeriod1ForJanzDownloader downloader = new DataOfBillingPeriod1ForJanzDownloader(this, opeCurrent);
                            downloader.DoIt();
                            resultNumber = downloader.ResultNumber;
                        }
                        else
                        {
                            throw new NotImplementedException();
                        }
                        opeCurrent.SetResult(DeviceOperationResult.Successful, true, null, resultNumber.HasValue ? string.Format(ResourcesHelper.FindResourceString("ResultNumber"), resultNumber.Value) : null);
                    }
                }
                if (valuesForWriting.IsDailyLoadProfileToBeDownloaded.Value)
                {
                    opeCurrent = Activity.CurrentSequence.AddIfSupported(DeviceOperationType.DLP_R);
                    if (opeCurrent != null)
                    {
                        int? resultNumber = null;
                        if (Activity.Device.Model.Supports(SequenceModelParam.SEQUENCE_DAILY_LOAD_PROFILE_DOWNLOAD_JANZ_EE_DLMS))
                        {
                            DataOfBillingPeriod2ForJanzDownloader downloader = new DataOfBillingPeriod2ForJanzDownloader(this, opeCurrent);
                            downloader.DoIt();
                            resultNumber = downloader.ResultNumber;
                        }
                        else
                        {
                            throw new NotImplementedException();
                        }
                        opeCurrent.SetResult(DeviceOperationResult.Successful, true, null, resultNumber.HasValue ? string.Format(ResourcesHelper.FindResourceString("ResultNumber"), resultNumber.Value) : null);
                    }
                }
                if (valuesForWriting.IsTraceLoadProfileToBeDownloaded.Value)
                {
                    opeCurrent = Activity.CurrentSequence.AddIfSupported(DeviceOperationType.DTL_R);
                    if (opeCurrent != null)
                    {
                        int? resultNumber = null;
                        if (Activity.Device.Model.Supports(SequenceModelParam.SEQUENCE_TRACE_LOAD_PROFILE_DOWNLOAD_JANZ_EE_DLMS))
                        {
                            LoadProfileForJanzDownloader downloader = new LoadProfileForJanzDownloader(this, opeCurrent);
                            downloader.DoIt();
                            resultNumber = downloader.ResultNumber;
                        }
                        else
                        {
                            throw new NotImplementedException();
                        }
                        opeCurrent.SetResult(DeviceOperationResult.Successful, true, null, resultNumber.HasValue ? string.Format(ResourcesHelper.FindResourceString("ResultNumber"), resultNumber.Value) : null);
                    }
                }
                
                //Eventi
                if (valuesForWriting.IsStandardEventsToBeDownloaded.Value)
                {
                    opeCurrent = Activity.CurrentSequence.AddIfSupported(DeviceOperationType.DSE_R);
                    if (opeCurrent != null)
                    {
                        int? resultNumber = null;
                        if (Activity.Device.Model.Supports(SequenceModelParam.SEQUENCE_STANDARD_EVENTS_DOWNLOAD_JANZ_EE_DLMS))
                        {
                            StandardEventsForJanzDownloader downloader = new StandardEventsForJanzDownloader(this, opeCurrent);
                            downloader.DoIt();
                            resultNumber = downloader.ResultNumber;
                        }
                        else
                        {
                            throw new NotImplementedException();
                        }
                        opeCurrent.SetResult(DeviceOperationResult.Successful, true, null, resultNumber.HasValue ? string.Format(ResourcesHelper.FindResourceString("ResultNumber"), resultNumber.Value) : null);
                    }
                }
                if (valuesForWriting.IsPowerContractEventsToBeDownloaded.Value)
                {
                    opeCurrent = Activity.CurrentSequence.AddIfSupported(DeviceOperationType.DPC_R);
                    if (opeCurrent != null)
                    {
                        int? resultNumber = null;
                        if (Activity.Device.Model.Supports(SequenceModelParam.SEQUENCE_POWER_CONTRACT_EVENTS_DOWNLOAD_JANZ_EE_DLMS))
                        {
                            PowerContractEventsForJanzDownloader downloader = new PowerContractEventsForJanzDownloader(this, opeCurrent);
                            downloader.DoIt();
                            resultNumber = downloader.ResultNumber;
                        }
                        else
                        {
                            throw new NotImplementedException();
                        }
                        opeCurrent.SetResult(DeviceOperationResult.Successful, true, null, resultNumber.HasValue ? string.Format(ResourcesHelper.FindResourceString("ResultNumber"), resultNumber.Value) : null);
                    }
                }
                if (valuesForWriting.IsFirmwareEventsToBeDownloaded.Value)
                {
                    opeCurrent = Activity.CurrentSequence.AddIfSupported(DeviceOperationType.DFE_R);
                    if (opeCurrent != null)
                    {
                        int? resultNumber = null;
                        if (Activity.Device.Model.Supports(SequenceModelParam.SEQUENCE_FIRMWARE_EVENTS_DOWNLOAD_JANZ_EE_DLMS))
                        {
                            FirmwareEventsForJanzDownloader downloader = new FirmwareEventsForJanzDownloader(this, opeCurrent);
                            downloader.DoIt();
                            resultNumber = downloader.ResultNumber;
                        }
                        else
                        {
                            throw new NotImplementedException();
                        }
                        opeCurrent.SetResult(DeviceOperationResult.Successful, true, null, resultNumber.HasValue ? string.Format(ResourcesHelper.FindResourceString("ResultNumber"), resultNumber.Value) : null);
                    }
                }
                if (valuesForWriting.IsSynchronizationEventsToBeDownloaded.Value)
                {
                    opeCurrent = Activity.CurrentSequence.AddIfSupported(DeviceOperationType.DSY_R);
                    if (opeCurrent != null)
                    {
                        int? resultNumber = null;
                        if (Activity.Device.Model.Supports(SequenceModelParam.SEQUENCE_SYNCHRONIZATION_EVENTS_DOWNLOAD_JANZ_EE_DLMS))
                        {
                            SynchronizationEventsForJanzDownloader downloader = new SynchronizationEventsForJanzDownloader(this, opeCurrent);
                            downloader.DoIt();
                            resultNumber = downloader.ResultNumber;
                        }
                        else
                        {
                            throw new NotImplementedException();
                        }
                        opeCurrent.SetResult(DeviceOperationResult.Successful, true, null, resultNumber.HasValue ? string.Format(ResourcesHelper.FindResourceString("ResultNumber"), resultNumber.Value) : null);
                    }
                }
                if (valuesForWriting.IsConfigurationEventsToBeDownloaded.Value)
                {
                    opeCurrent = Activity.CurrentSequence.AddIfSupported(DeviceOperationType.DCO_R);
                    if (opeCurrent != null)
                    {
                        int? resultNumber = null;
                        if (Activity.Device.Model.Supports(SequenceModelParam.SEQUENCE_CONFIGURATION_EVENTS_DOWNLOAD_JANZ_EE_DLMS))
                        {
                            ConfigurationEventsForJanzDownloader downloader = new ConfigurationEventsForJanzDownloader(this, opeCurrent);
                            downloader.DoIt();
                            resultNumber = downloader.ResultNumber;
                        }
                        else
                        {
                            throw new NotImplementedException();
                        }
                        opeCurrent.SetResult(DeviceOperationResult.Successful, true, null, resultNumber.HasValue ? string.Format(ResourcesHelper.FindResourceString("ResultNumber"), resultNumber.Value) : null);
                    }
                }
                if (valuesForWriting.IsDisconnectControlEventsToBeDownloaded.Value)
                {
                    opeCurrent = Activity.CurrentSequence.AddIfSupported(DeviceOperationType.DDC_R);
                    if (opeCurrent != null)
                    {
                        int? resultNumber = null;
                        if (Activity.Device.Model.Supports(SequenceModelParam.SEQUENCE_DISCONNECT_CONTROL_EVENTS_DOWNLOAD_JANZ_EE_DLMS))
                        {
                            DisconnectControlEventsForJanzDownloader downloader = new DisconnectControlEventsForJanzDownloader(this, opeCurrent);
                            downloader.DoIt();
                            resultNumber = downloader.ResultNumber;
                        }
                        else
                        {
                            throw new NotImplementedException();
                        }
                        opeCurrent.SetResult(DeviceOperationResult.Successful, true, null, resultNumber.HasValue ? string.Format(ResourcesHelper.FindResourceString("ResultNumber"), resultNumber.Value) : null);
                    }
                }
                if (valuesForWriting.IsPowerFailuresEventsToBeDownloaded.Value)
                {
                    opeCurrent = Activity.CurrentSequence.AddIfSupported(DeviceOperationType.DPQ_R);
                    if (opeCurrent != null)
                    {
                        int? resultNumber = null;
                        if (Activity.Device.Model.Supports(SequenceModelParam.SEQUENCE_POWER_QUALITY_EVENTS_DOWNLOAD_JANZ_EE_DLMS))
                        {
                            PowerQualityEventsForJanzDownloader downloader = new PowerQualityEventsForJanzDownloader(this, opeCurrent);
                            downloader.DoIt();
                            resultNumber = downloader.ResultNumber;
                        }
                        else
                        {
                            throw new NotImplementedException();
                        }
                        opeCurrent.SetResult(DeviceOperationResult.Successful, true, null, resultNumber.HasValue ? string.Format(ResourcesHelper.FindResourceString("ResultNumber"), resultNumber.Value) : null);
                    }
                }
                if (valuesForWriting.IsQualityOfServiceEventsToBeDownloaded.Value)
                {
                    opeCurrent = Activity.CurrentSequence.AddIfSupported(DeviceOperationType.DFQ_R);
                    if (opeCurrent != null)
                    {
                        int? resultNumber = null;
                        if (Activity.Device.Model.Supports(SequenceModelParam.SEQUENCE_FINISHED_POWER_QUALITY_EVENTS_DOWNLOAD_JANZ_EE_DLMS))
                        {
                            FinishedQualityEventsForJanzDownloader downloader = new FinishedQualityEventsForJanzDownloader(this, opeCurrent);
                            downloader.DoIt();
                            resultNumber = downloader.ResultNumber;
                        }
                        else
                        {
                            throw new NotImplementedException();
                        }
                        opeCurrent.SetResult(DeviceOperationResult.Successful, true, null, resultNumber.HasValue ? string.Format(ResourcesHelper.FindResourceString("ResultNumber"), resultNumber.Value) : null);
                    }
                }
                if (valuesForWriting.IsFraudEventsToBeDownloaded.Value)
                {
                    opeCurrent = Activity.CurrentSequence.AddIfSupported(DeviceOperationType.DFD_R);
                    if (opeCurrent != null)
                    {
                        int? resultNumber = null;
                        if (Activity.Device.Model.Supports(SequenceModelParam.SEQUENCE_FRAUD_DETECTION_EVENTS_DOWNLOAD_JANZ_EE_DLMS))
                        {
                            FraudEventsForJanzDownloader downloader = new FraudEventsForJanzDownloader(this, opeCurrent);
                            downloader.DoIt();
                            resultNumber = downloader.ResultNumber;
                        }
                        else
                        {
                            throw new NotImplementedException();
                        }
                        opeCurrent.SetResult(DeviceOperationResult.Successful, true, null, resultNumber.HasValue ? string.Format(ResourcesHelper.FindResourceString("ResultNumber"), resultNumber.Value) : null);
                    }
                }
                if (valuesForWriting.IsDemandManagementEventsToBeDownloaded.Value)
                {
                    opeCurrent = Activity.CurrentSequence.AddIfSupported(DeviceOperationType.DDM_R);
                    if (opeCurrent != null)
                    {
                        int? resultNumber = null;
                        if (Activity.Device.Model.Supports(SequenceModelParam.SEQUENCE_DEMAND_MANAGEMENT_EVENTS_DOWNLOAD_JANZ_EE_DLMS))
                        {
                            DemandManagementEventsForJanzDownloader downloader = new DemandManagementEventsForJanzDownloader(this, opeCurrent);
                            downloader.DoIt();
                            resultNumber = downloader.ResultNumber;
                        }
                        else
                        {
                            throw new NotImplementedException();
                        }
                        opeCurrent.SetResult(DeviceOperationResult.Successful, true, null, resultNumber.HasValue ? string.Format(ResourcesHelper.FindResourceString("ResultNumber"), resultNumber.Value) : null);
                    }
                }
                if (valuesForWriting.IsCommonEventsToBeDownloaded.Value)
                {
                    opeCurrent = Activity.CurrentSequence.AddIfSupported(DeviceOperationType.DCM_R);
                    if (opeCurrent != null)
                    {
                        int? resultNumber = null;
                        if (Activity.Device.Model.Supports(SequenceModelParam.SEQUENCE_COMMON_EVENTS_DOWNLOAD_JANZ_EE_DLMS))
                        {
                            CommonEventsForJanzDownloader downloader = new CommonEventsForJanzDownloader(this, opeCurrent);
                            downloader.DoIt();
                            resultNumber = downloader.ResultNumber;
                        }
                        else
                        {
                            throw new NotImplementedException();
                        }
                        opeCurrent.SetResult(DeviceOperationResult.Successful, true, null, resultNumber.HasValue ? string.Format(ResourcesHelper.FindResourceString("ResultNumber"), resultNumber.Value) : null);
                    }
                }
               
                if (RETIAMMDebug.DEBUG_COMM_DEMO)
                {
                    DLMSDemoValuesStore.Instance.AcknowledgeWritingHistoricalDataDownloads(Activity.Device, valuesForWriting);
                    DLMSDemoValuesStore.Instance.AcknowledgeWritingHistoricalDataDownloads(DLMSDemoValuesStore.Instance.Values, valuesForWriting);
                }

                Adapter.DisconnectTalker(Adapter.CurrentSettings);

                asyncResult.SetAsCompleted(null, false);
            }
            catch (Exception ex)
            {
                try
                {
                    if (opeCurrent != null)
                        opeCurrent.SetResult(DeviceOperationResult.Unsuccessful, false, ex.Message);
                }
                catch
                {
                    //intentionally empty
                }

                try
                {
                    Adapter.DisconnectTalker(Adapter.CurrentSettings.ForForcedDisconnection<DLMSSettings>());
                }
                catch
                {
                    //intentionally empty
                }

                TULogger.WriteError(ex);
                asyncResult.SetAsCompleted(ex, false);
            }
        }

        protected override void PreparePendingOperations()
        {
            throw new NotImplementedException();
        }
    }
}