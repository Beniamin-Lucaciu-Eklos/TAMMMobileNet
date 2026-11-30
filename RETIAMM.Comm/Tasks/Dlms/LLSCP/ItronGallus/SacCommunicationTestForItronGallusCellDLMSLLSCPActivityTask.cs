using RETIAMM.Comm.Dlms;
using RETIAMM.Comm.Dlms.Attributes.LLSCP.ItronGallus.General;
using RETIAMM.Comm.Dlms.Attributes.UniTS.General;
using RETIAMM.Comm.Dlms.Layers;
using RETIAMM.Comm.Dlms.Types.General;
using RETIAMM.Common;
using RETIAMM.Common.Apm;
using RETIAMM.Common.Extensions;
using RETIAMM.Contracts.Apm;
using RETIAMM.Contracts.Devices;
using RETIAMM.Contracts.MDMServiceAMMReference;
using RETIAMM.Contracts.Security;
using RETIAMM.Contracts.Services;
using RETIAMM.Contracts.WorkOrder;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using ClientResources = RETIAMM.Resources.ResourcesHelper;

namespace RETIAMM.Comm.Tasks.Dlms.LLSCP.ItronGallus
{
    public class SacCommunicationTestForItronGallusCellDLMSLLSCPActivityTask : DeviceActivityTaskBaseForDlms<Exception>
    {
        private bool _mustDelay;
        private DeviceSacConnectionInfo _deviceSacConnectionBeforeTest;
        private DeviceSacConnectionInfo _deviceSacConnectionAfterTest;
        private bool _isCritical;

        public SacCommunicationTestForItronGallusCellDLMSLLSCPActivityTask(DLMSDeviceAdapter adapter, IDeviceActivity activity, bool isCritical)
            : base(adapter, activity)
        {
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
                    throw new TaskCanceledException();

                if (_mustDelay)
                    WaitWithProgress(5, ClientResources.GetResourceString("StartComunicationTest"));

                _deviceSacConnectionBeforeTest = GetLastDeviceConnectionWithSac(ClientResources.GetResourceString("CheckingDeviceConnectionsOnSacBeforeTest"));

                Adapter.ConnectTalkerWithIdentity(false, null);

                try
                {
                    OnProgressChanged(ClientResources.GetResourceString("StartComunicationTest"), 0);

                    PerformOperation(opeStartTest);

                    Adapter.DisconnectTalker(Adapter.CurrentSettings.ForForcedDisconnection<DLMSSettings>());

                    //Non valutare l'esito dell'avvio del test perchè il dispositivo avvia la chiamata ma va in stabilized

                    if (!Activity.Device.Model.Supports(ModelParam.MDM_SAC_COMM_TEST_RESULT))
                    {
                        opeStartTest.SetResult(opeStartTest.Result, true, ClientResources.GetResourceString("TestCommWithOnlyMDMCheckOutcomeUnverifiable"));
                    }
                    else
                    {
                        WaitWithProgress(Activity.Device.Model.CommunicationTestAfterWritingDelaySeconds, ClientResources.GetResourceString("CommunicationTestInProgress"));

                        IDeviceOperation opeCheckCommTest = CreateTemporarySequence().Add(DeviceOperationType.COM_G);
                        CheckTestResults(opeCheckCommTest);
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


        private void CheckTestResults(IDeviceOperation opeCheckCommTest)
        {
            try
            {
                int? wakeUpDurationMin = Activity.Device.WakeUpDurationMinutes.Value;
                int cycleCount = wakeUpDurationMin.HasValue ? (wakeUpDurationMin.Value * 12 + 10)
                    : ((Activity.Device.Model.WakeUpDurationMinutes.HasValue ? Activity.Device.Model.WakeUpDurationMinutes.Value : 5) * 12 + 10);

                IDevice device = Activity.Device;
                IDeviceModel model = device.Model;
                IsProgressIndeterminate = true;

                for (int i = 1; i <= cycleCount; i++)
                {
                    if (!_deviceSacConnectionBeforeTest.IsWebRequestValid)
                    {
                        opeCheckCommTest.SetResult(DeviceOperationResult.Successful, true, ClientResources.GetResourceString("TestCommWithOnlyMDMCheckOutcomeUnverifiable"));
                        return;
                    }

                    _deviceSacConnectionAfterTest = GetLastDeviceConnectionWithSac(ClientResources.GetResourceString("CheckingDeviceConnectionsOnSacAfterTest"));

                    if (HasDeviceBeenConnectedWithSac())
                    {
                        opeCheckCommTest.SetResult(DeviceOperationResult.Successful, true, GetCommunicationResultEndedSuccessfullyInfoMessage());
                        return;
                    }

                    string waitMessage = ClientResources.GetResourceString("CommunicationTestInProgress");
                    Wait(5, waitMessage);
                }

                opeCheckCommTest.SetResult(DeviceOperationResult.Unsuccessful, true, ClientResources.GetResourceString("OperationTimeout"));
            }
            catch (TaskCanceledException)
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

        private DeviceSacConnectionInfo GetLastDeviceConnectionWithSac(string progressDescription)
        {
            bool previousIsProgressIndeterminate = IsProgressIndeterminate;
            try
            {
                IsProgressIndeterminate = true;

                if (IsCheckResultsBySacApplicable())
                {
                    OnProgressChanged(progressDescription, 0);
                    WebServiceOutcome<MDMCollegamento[]> outcome = Adapter.AMMService.GetElencoCollegamentiOdierni(Adapter.Device, true);
                    return new DeviceSacConnectionInfo(outcome.Result.With(x => x.FirstOrDefault()), outcome.Outcome == DataOutcomes.Success);
                }
                else
                    return new DeviceSacConnectionInfo(null, false);
            }
            catch (Exception ex)
            {
                TULogger.WriteError(ex);
                return new DeviceSacConnectionInfo(null, false);
            }
            finally
            {
                IsProgressIndeterminate = previousIsProgressIndeterminate;
            }
        }

        private bool HasDeviceBeenConnectedWithSac()
        {
            DateTime dtBeforeTest = _deviceSacConnectionBeforeTest != null && _deviceSacConnectionBeforeTest.IsWebRequestValid && _deviceSacConnectionBeforeTest.Connection != null ? _deviceSacConnectionBeforeTest.Connection.Data : DateTime.Now.AddDays(-1);
            DateTime dtAfterTest = _deviceSacConnectionAfterTest != null && _deviceSacConnectionAfterTest.IsWebRequestValid && _deviceSacConnectionAfterTest.Connection != null ? _deviceSacConnectionAfterTest.Connection.Data : dtBeforeTest;
            return dtAfterTest != dtBeforeTest;
        }

        private bool IsCheckResultsBySacApplicable()
        {
            return !Adapter.Device.MeteringPointID.IsNullOrWhiteSpace()
                    && Adapter.Device.Model.Supports(ModelParam.MDM_SAC_COMM_TEST_RESULT)
                    && Adapter.AMMService.IsSacModuleEnabled
                    && Adapter.AMMService.Status == WebServiceStatus.Online;
        }

        private string GetCommunicationResultEndedSuccessfullyInfoMessage()
        {
            string infoMask = ClientResources.GetResourceString("TestCommWithOnlyMDMCheckOutcomeSuccessful");
            return string.Format(infoMask, _deviceSacConnectionAfterTest.Connection.Data.ToString(DateTimeExtensions.FullDateTimeFormatString));
        }

        private class DeviceSacConnectionInfo
        {
            public DeviceSacConnectionInfo(MDMCollegamento connection, bool isWebRequestValid)
            {
                Connection = connection;
                IsWebRequestValid = isWebRequestValid;
            }

            public MDMCollegamento Connection { get; private set; }
            public bool IsWebRequestValid { get; private set; }
        }

        protected override Exception DefaultResult { get { return new InvalidOperationException(); } }
    }
}