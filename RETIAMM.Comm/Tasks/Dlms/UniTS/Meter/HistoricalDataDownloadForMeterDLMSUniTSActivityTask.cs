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
using RETIAMM.Resources;

namespace RETIAMM.Comm.Tasks.Dlms.UniTS.Meter
{
    public class HistoricalDataDownloadForMeterDLMSUniTSActivityTask : DLMSHistoricalDataDownloadActivityTask
    {
        public HistoricalDataDownloadForMeterDLMSUniTSActivityTask(DLMSDeviceAdapter adapter, IDeviceActivity activity)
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

                if (valuesForWriting.IsMetrologicalLogToBeDownloaded.Value)
                {
                    opeCurrent = Activity.CurrentSequence.AddIfSupported(DeviceOperationType.DLM_R);
                    if (opeCurrent != null)
                    {
                        int? resultNumber = null;
                        if (Activity.Device.Model.Supports(SequenceModelParam.SEQUENCE_METROLOGICAL_LOGBOOK_DOWNLOAD_ITRON_GALLUS_CELL_DLMS))
                        {
                            DLMSLLSCPMetrologicalLogBookForItronGallusCellDownloader downloader = new DLMSLLSCPMetrologicalLogBookForItronGallusCellDownloader(this, opeCurrent);
                            downloader.DoIt();
                            resultNumber = downloader.ResultNumber;
                        }
                        else
                        {
                            DLMSMetrologicalLogBookForUniTSDownloader downloader = new DLMSMetrologicalLogBookForUniTSDownloader(this, opeCurrent);
                            downloader.DoIt();
                            resultNumber = downloader.ResultNumber;
                        }
                        opeCurrent.SetResult(DeviceOperationResult.Successful, true, null, resultNumber.HasValue ? string.Format(ResourcesHelper.FindResourceString("ResultNumber"), resultNumber.Value) : null);
                    }
                }

                if (valuesForWriting.IsEventLogToBeDownloaded.Value)
                {
                    opeCurrent = Activity.CurrentSequence.AddIfSupported(DeviceOperationType.DLE_R);
                    if (opeCurrent != null)
                    {
                        int? resultNumber = null;
                        if (Activity.Device.Model.Supports(SequenceModelParam.SEQUENCE_EVENT_LOGBOOK_DOWNLOAD_ITRON_GALLUS_CELL_DLMS))
                        {
                            DLMSLLSCPEventLogBookForItronGallusCellDownloader downloader = new DLMSLLSCPEventLogBookForItronGallusCellDownloader(this, opeCurrent);
                            downloader.DoIt();
                            resultNumber = downloader.ResultNumber;
                        }
                        else
                        {
                            DLMSEventLogBookForUniTSDownloader downloader = new DLMSEventLogBookForUniTSDownloader(this, opeCurrent);
                            downloader.DoIt();
                            resultNumber = downloader.ResultNumber;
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
                        if (Activity.Device.Model.Supports(SequenceModelParam.SEQUENCE_DAILY_LOAD_PROFILE_DOWNLOAD_LANDISGYR_169_DLMS_UNITS))
                        {
                            DailyLoadProfileForLandisGyr169DLMSUniTSDownloader downloader = new DailyLoadProfileForLandisGyr169DLMSUniTSDownloader(this, opeCurrent);
                            downloader.DoIt();
                            resultNumber = downloader.ResultNumber;
                        }
                        else if (Activity.Device.Model.Supports(SequenceModelParam.SEQUENCE_DAILY_LOAD_PROFILE_DOWNLOAD_ITRON_GALLUS_CELL_DLMS))
                        {
                            DLMSLLSCPDailyLoadProfileForItronGallusCellDownloader downloader = new DLMSLLSCPDailyLoadProfileForItronGallusCellDownloader(this, opeCurrent);
                            downloader.DoIt();
                            resultNumber = downloader.ResultNumber;
                        }
                        else
                        {
                            DLMSDailyLoadProfileForUniTSDownloader downloader = new DLMSDailyLoadProfileForUniTSDownloader(this, opeCurrent);
                            downloader.DoIt();
                            resultNumber = downloader.ResultNumber;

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