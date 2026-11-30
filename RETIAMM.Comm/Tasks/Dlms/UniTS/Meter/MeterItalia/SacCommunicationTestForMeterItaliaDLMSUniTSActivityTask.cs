using RETIAMM.Comm.Dlms;
using RETIAMM.Comm.Dlms.Attributes.UniTS.General;
using RETIAMM.Comm.Dlms.Attributes.UniTSMeterItalia.General;
using RETIAMM.Comm.Dlms.Layers;
using RETIAMM.Comm.Dlms.Types.General;
using RETIAMM.Common;
using RETIAMM.Common.Apm;
using RETIAMM.Contracts.Apm;
using RETIAMM.Contracts.Devices;
using RETIAMM.Contracts.WorkOrder;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using ClientResources = RETIAMM.Resources.ResourcesHelper;


namespace RETIAMM.Comm.Tasks.Dlms.UniTS.Meter.MeterItalia
{
    public class SacCommunicationTestForMeterItaliaDLMSUniTSActivityTask : DeviceActivityTaskBaseForDlms<Exception>
    {
        private bool _mustDelay;
        private PP3StatusForUniTSMeterItaliaAttribute _pp3Status;
        private PP3CellInfoForUniTSAttribute _pp3CellInfo;
        private bool _isCritical;

        public SacCommunicationTestForMeterItaliaDLMSUniTSActivityTask(DLMSDeviceAdapter adapter, IDeviceActivity activity, bool isCritical)
            : base(adapter, activity)
        {
            _pp3Status = new PP3StatusForUniTSMeterItaliaAttribute(Activity.Device);
            _pp3CellInfo = new PP3CellInfoForUniTSAttribute(Activity.Device);
            _isCritical = isCritical;
        }

        public void SetDelayOnExecution(bool mustDelay)
        {
            _mustDelay = mustDelay;
        }

        protected override void OnStartTask(IAsyncResult<Exception> asyncResult)
        {
            IDeviceOperation opeStartTest = Activity.CurrentSequence.Add(DeviceOperationType.TCO_A);
            opeStartTest.IsCritical = _isCritical;

            try
            {
                IsProgressIndeterminate = true;
                if (!CanPerform(ClientResources.GetResourceString("StartComunicationTest"), 0))
                    throw new TaskExecutionCanceledException();

                if (_mustDelay)
                    WaitWithProgress(5, ClientResources.GetResourceString("StartComunicationTest"));

                Adapter.ConnectTalkerWithIdentity(false, null);

                try
                {
                    PerformOperation(opeStartTest);

                    Adapter.DisconnectTalker(Adapter.CurrentSettings);

                    WaitWithProgress(Activity.Device.Model.CommunicationTestAfterWritingDelaySeconds, ClientResources.GetResourceString("CommunicationTestInProgress"));

                    if (opeStartTest.Result == DeviceOperationResult.Successful)
                    {
                        IDeviceOperation opeCheckCommTest = CreateTemporarySequence().Add(DeviceOperationType.COM_G);
                        ReadTestResults(opeCheckCommTest);
                        opeStartTest.SetResult(opeCheckCommTest.Result, true, opeCheckCommTest.ResultDescription, opeCheckCommTest.ResultShortDescription);
                    }
                }
                finally
                {
                    Adapter.DisconnectTalker(Adapter.CurrentSettings);
                }

                asyncResult.SetAsCompleted(null, false);
            }
            catch (Exception ex)
            {
                try
                {
                    opeStartTest.SetResult(DeviceOperationResult.Unsuccessful, false, ex.Message);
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

        private IDeviceOperation ReadStatus()
        {
            string gsmStatusInfoMask = ClientResources.GetResourceString("GsmStatusInfoMask");
            Func<string> getStatusInfoMessage = () => string.Format(gsmStatusInfoMask, RETIAMM.Resources.Comm.ResourcesHelper.GetLocalizedDBDescription(_pp3Status.CustomValue));

            Adapter.ConnectTalkerWithIdentity(false, null);

            IDeviceSequence sequence = CreateTemporarySequence();

            IsProgressIndeterminate = true;
            OnProgressChanged(ClientResources.GetResourceString("VerifyInProgress"), 0);

            IDeviceOperation opeGetCellInfo = sequence.Add(DeviceOperationType.GSM_G);
            PerformOperation(opeGetCellInfo, _pp3CellInfo);

            sequence.RemoveAll();

            IDeviceOperation opeGetStatus = sequence.Add(DeviceOperationType.COM_G);
            PerformOperation(opeGetStatus, _pp3Status);

            Adapter.DisconnectTalker(Adapter.CurrentSettings);

            opeGetStatus.ResultDescription = getStatusInfoMessage();

            return opeGetStatus;
        }


        private void ReadTestResults(IDeviceOperation opeCheckCommTest)
        {
            try
            {
                string waitMessage = ClientResources.GetResourceString("CommunicationTestInProgress");

                int? wakeUpDurationMin = Activity.Device.WakeUpDurationMinutes.Value;
                int cycleCount = wakeUpDurationMin.HasValue ? (wakeUpDurationMin.Value * 4 + 1)
                    : ((Activity.Device.Model.WakeUpDurationMinutes.HasValue ? Activity.Device.Model.WakeUpDurationMinutes.Value : 5) * 4 + 1);

                bool timeoutOperation = true;

                for (int i = 1; i < cycleCount; i++)
                {
                    IDeviceOperation opeGetStatus = ReadStatus();

                    DLMSCellInfo currentCellInfo = _pp3CellInfo.Value;
                    if (currentCellInfo.SignalQuality == 0)
                    {
                        timeoutOperation = false;

                        DLMSPP3CustomStatus currentStatus = _pp3Status.CustomValue;
                        if (currentStatus == DLMSPP3CustomStatus.CallSuccessful)
                            opeCheckCommTest.SetResult(DeviceOperationResult.Successful, true, opeGetStatus.ResultDescription, ClientResources.GetResourceString("OperationActionSuccessfulDetailInfo"));
                        else
                            opeCheckCommTest.SetResult(DeviceOperationResult.Unsuccessful, true, opeGetStatus.ResultDescription);

                        break;

                    }

                    IsProgressIndeterminate = true;
                    Wait(13, waitMessage);
                }

                if (timeoutOperation)
                    opeCheckCommTest.SetResult(DeviceOperationResult.Unsuccessful, true, ClientResources.GetResourceString("OperationTimeout"));
            }
            catch (TaskExecutionCanceledException)
            {
                opeCheckCommTest.SetResult(DeviceOperationResult.Unsuccessful, false, ClientResources.GetResourceString("OperationCanceled"));
                //intentionally not rethrown
            }
            catch (Exception ex)
            {
                opeCheckCommTest.SetResult(DeviceOperationResult.Unsuccessful, false, ex.Message);
                throw;
            }
        }

        protected override Exception DefaultResult { get { return new InvalidOperationException(); } }
    }
}