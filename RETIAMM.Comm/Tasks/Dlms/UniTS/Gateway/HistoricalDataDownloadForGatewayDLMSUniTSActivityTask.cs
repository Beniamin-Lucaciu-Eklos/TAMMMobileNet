using RETIAMM.Contracts.WorkOrder;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using RETIAMM.Contracts.Devices;
using ClientResources = RETIAMM.Resources.ResourcesHelper;
using RETIAMM.Contracts.Apm;
using RETIAMM.Common;
using RETIAMM.Comm.Tasks.Dlms.Readings.Enrolling;
using RETIAMM.Comm.Dlms;
using RETIAMM.Comm.Tasks.Dlms.Readings;
using RETIAMM.Comm.Tasks.Dlms.Readings.Events;
using RETIAMM.Comm.Tasks.Dlms.Readings.DailyLoadProfile;
using RETIAMM.Common.Apm;
using RETIAMM.Comm.Dlms.Layers;
using RETIAMM.Resources;

namespace RETIAMM.Comm.Tasks.Dlms.UniTS.Gateway
{
    public class HistoricalDataDownloadForGatewayDLMSUniTSActivityTask : DLMSHistoricalDataDownloadActivityTask
    {
        public HistoricalDataDownloadForGatewayDLMSUniTSActivityTask(DLMSDeviceAdapter adapter, IDeviceActivity activity)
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

                if (valuesForWriting.IsEventLogToBeDownloaded.Value)
                {
                    opeCurrent = Activity.CurrentSequence.AddIfSupported(DeviceOperationType.DLE_R);
                    if (opeCurrent != null)
                    {
                        int? resultNumber = null;
                        DLMSEventLogBookForUniTSDownloader downloader = new DLMSEventLogBookForUniTSDownloader(this, opeCurrent);
                        downloader.DoIt();
                        resultNumber = downloader.ResultNumber;
                        opeCurrent.SetResult(DeviceOperationResult.Successful, true, null, resultNumber.HasValue ? string.Format(ResourcesHelper.FindResourceString("ResultNumber"), resultNumber.Value) : null);
                    }
                }
                
                if (valuesForWriting.IsDailyLoadProfileToBeDownloaded.Value)
                {
                    opeCurrent = Activity.CurrentSequence.AddIfSupported(DeviceOperationType.DLP_R);
                    if (opeCurrent != null)
                    {
                        int? resultNumber = null;
                        DLMSDailyLoadProfileForUniTSDownloader downloader = new DLMSDailyLoadProfileForUniTSDownloader(this, opeCurrent);
                        downloader.DoIt();
                        resultNumber = downloader.ResultNumber;
                        opeCurrent.SetResult(DeviceOperationResult.Successful, true, null, resultNumber.HasValue ? string.Format(ResourcesHelper.FindResourceString("ResultNumber"), resultNumber.Value) : null);
                    }
                }

                if (valuesForWriting.IsNotEnrolledListToBeDownloaded.Value)
                {
                    opeCurrent = Activity.CurrentSequence.AddIfSupported(DeviceOperationType.NED_R);
                    if (opeCurrent != null)
                    {
                        int? resultNumber = null;
                        DLMSNotEnrolledDetectedListForUniTSDownloader downloader = new DLMSNotEnrolledDetectedListForUniTSDownloader(this, opeCurrent);
                        downloader.DoIt();
                        resultNumber = downloader.ResultNumber;
                        opeCurrent.SetResult(DeviceOperationResult.Successful, true, null, resultNumber.HasValue ? string.Format(ResourcesHelper.FindResourceString("ResultNumber"), resultNumber.Value) : null);
                    }
                }

                if (valuesForWriting.IsEnrolledListToBeDownloaded.Value)
                {
                    opeCurrent = Activity.CurrentSequence.AddIfSupported(DeviceOperationType.EDL_R);
                    if (opeCurrent != null)
                    {
                        int? resultNumber = null;
                        DLMSEnrolledDetectedListForUniTSDownloader downloader = new DLMSEnrolledDetectedListForUniTSDownloader(this, opeCurrent);
                        downloader.DoIt();
                        resultNumber = downloader.ResultNumber;
                        opeCurrent.SetResult(DeviceOperationResult.Successful, true, null, resultNumber.HasValue ? string.Format(ResourcesHelper.FindResourceString("ResultNumber"), resultNumber.Value) : null);
                    }
                }

                if (valuesForWriting.IsWhiteListToBeDownloaded.Value)
                {
                    opeCurrent = Activity.CurrentSequence.AddIfSupported(DeviceOperationType.WHL_R);
                    if (opeCurrent != null)
                    {
                        int? resultNumber = null;
                        DLMSWhiteListForUniTSDownloader downloader = new DLMSWhiteListForUniTSDownloader(this, opeCurrent);
                        downloader.DoIt();
                        resultNumber = downloader.ResultNumber;
                        opeCurrent.SetResult(DeviceOperationResult.Successful, true, null, resultNumber.HasValue ? string.Format(ResourcesHelper.FindResourceString("ResultNumber"), resultNumber.Value) : null);
                    }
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