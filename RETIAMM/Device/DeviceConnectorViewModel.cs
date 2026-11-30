using RETIAMM.BL.Devices.Models;
using RETIAMM.BL.IO;
using RETIAMM.BL.Settings;
using RETIAMM.BL.WorkOrder;
using RETIAMM.Comm;
using RETIAMM.Commands;
using RETIAMM.Common;
using RETIAMM.Common.Apm;
using RETIAMM.Common.Comm.Layers;
using RETIAMM.Common.Events;
using RETIAMM.Common.Extensions;
using RETIAMM.Common.Helpers;
using RETIAMM.Common.IValue;
using RETIAMM.Common.Observable;
using RETIAMM.Common.Security;
using RETIAMM.Contracts;
using RETIAMM.Contracts.Apm;
using RETIAMM.Contracts.Comm;
using RETIAMM.Contracts.Comm.Layers;
using RETIAMM.Contracts.Devices;
using RETIAMM.Contracts.Events;
using RETIAMM.Contracts.Security;
using RETIAMM.Contracts.WorkOrder;
using RETIAMM.CustomUI;
using RETIAMM.Extensions;
using RETIAMM.MVVM.Commands;
using RETIAMM.MVVM.Helpers;
using RETIAMM.WorkOrder;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading;
using ClientResources = RETIAMM.Resources.ResourcesHelper;
using CommResources = RETIAMM.Resources.Comm.Resources;

namespace RETIAMM.Device
{
    public enum DeviceConnectorChangeReason
    {
        ValuesChanged,
        DeviceDetected,
        DeviceRefreshed,
        DeviceWritten
    }

    public enum IdentifyReason
    {
        Detect,
        Refresh,
        Write
    }

    public class DeviceIdentifyEventArgs : EventArgs
    {
        public DeviceIdentifyEventArgs(DeviceConnectorChangeReason reason)
        {
            Reason = reason;
        }

        public DeviceConnectorChangeReason Reason { get; private set; }
    }

    public class DeviceConnectorViewModel : RETIAMMViewModelBase, IPhysicalConnectionCreator, IExclusiveAccessConsumer, ITaskExecutor
    {
        public WeakActionEvent<DeviceIdentifyEventArgs> Changed;

        private bool _resettingDevice;
        private IDeviceKeys _selectedKeys;
        private IDeviceKeys _downloadedKeysFromServer;

        public DeviceConnectorViewModel(WorkOrderPerformViewModel parent, string propertyName)
            : base(parent, propertyName, validateAfterUILoaded: false)
        {
            try
            {
                Parent = parent;
                Initialize();
                CreateCommands();
                EnsureMenuItems();
                Bind();
                SetupValidations();
                AcceptChanges();
            }
            catch (Exception ex)
            {
                TULogger.WriteError(ex);
                MessageBoxEx.ShowError(ex);
            }
        }

        private void SetupValidations()
        {
            this.AddValidationForFatal(() => DeviceLoginPassword)
                .When(() => DeviceLoginPassword.Value.With(x => x.Length) < 1)
                .ExceptWhenNot(() => DeviceLoginPasswordEnabled.Value);
        }

        protected override void Initialize()
        {
            using (MaskChanges())
            {
                ExclusiveAccessQueryCancel = new ManualResetEvent(false);
                ModelDataSource = new ObservableCollectionEx<KVPair<IDeviceModel, string>>();

                SelectedModel = new RETIAMMValueInfo<KVPair<IDeviceModel, string>>(this, "SelectedModel");
                SelectedModel.ValueChanged += (new EventHandler<EventArgs>(DeviceModel_Changed)).MakeWeak(eh => SelectedModel.ValueChanged -= eh);

                _selectedKeys = DeviceKeys.Create(DeviceKeysOrigin.None);
                KeysOrigin = new RETIAMMValueInfo<DeviceKeysOrigin>(this, "KeysOrigin");
                HasKeys = new RETIAMMValueInfo<bool>(this, HasKeysArgs.PropertyName);
                KeysEnabled = new RETIAMMValueInfo<bool>(this, "KeysEnabled");
                DeviceLoginPasswordEnabled = new RETIAMMValueInfo<bool>(this, "DeviceLoginPasswordEnabled");
                DeviceLoginPassword = new RETIAMMValueInfo<string>(this, "DeviceLoginPassword");

                CanConnectWithDevice = new RETIAMMValueInfo<bool>(this, "CanConnectWithDevice");

                UseServerKeys = new RETIAMMValueInfo<bool>(this, "UseServerKeys");
                UseServerKeys.ValueChanged += (new EventHandler<EventArgs>(UseServerKeys_Changed)).MakeWeak(eh => UseServerKeys.ValueChanged -= eh);

                Changed = new WeakActionEvent<DeviceIdentifyEventArgs>();

                DeviceCommunicator.Instance.Initialize(App.Settings.DataPath, this,
                                                        () => App.CreateAMMService(),
                                                        this);
            }
        }

        private void LoadModels(DeviceModelNames mandatoryModel)
        {
            IEnumerable<IDeviceModel> enabledModels = DeviceModelDB.GetLicensedModels(App.UserContext.IDN);

            if (mandatoryModel != DeviceModelNames.UNDEFINED)
                enabledModels = enabledModels.Where(x => x.Name == mandatoryModel);

            ModelDataSource.ClearAndAddRange(ObservableCollectionsHelper.UIDeviceModels(enabledModels.Where(x => x.ModelVersion == DeviceModelVersions.UNDEFINED)).OrderBy(x => x.Value));
        }

        public new void Bind()
        {
            if (_resettingDevice)
                return;

            try
            {
                base.Bind();

                AcknowledgeIdentificationChange(Parent.WorkOrder.Device.Model.Name, IsApp2AppModelMandatory, assignDefaultKeys: true);

                Validate();
            }
            catch (Exception ex)
            {
                TULogger.WriteError(ex);
                MessageBoxEx.ShowError(ex);
            }
        }

        protected void DeviceModel_Changed(object sender, EventArgs e)
        {
            if (!MaskedChanges && !_resettingDevice)
            {
                _resettingDevice = true;
                try
                {
                    DeviceModelNames modelName = SelectedModel.Value.With(x => x.Key).With(x => x.Name);

                    AcknowledgeIdentificationChange(modelName, IsApp2AppModelMandatory, assignDefaultKeys: true);
                }
                catch (Exception ex)
                {
                    TULogger.WriteError(ex);
                    MessageBoxEx.ShowError(ex);
                }
                finally
                {
                    _resettingDevice = false;
                }
            }
        }

        private void ChangeSelectedModel(DeviceModelNames modelName, bool isModelMandatory, bool assignDefaultKeys)
        {
            if (isModelMandatory)
                LoadModels(modelName);
            else
                LoadModels(DeviceModelNames.UNDEFINED);

            KVPair<IDeviceModel, string> knownModel = null;

            if (modelName != DeviceModelNames.UNDEFINED)
                knownModel = ModelDataSource.FirstOrDefault(m => m.Key.Name == modelName);

            SelectedModel.SetValue(knownModel);

            if (assignDefaultKeys)
            {
                DeviceKeys defaultKeys = DeviceKeys.Create(knownModel.With(x => x.Key));
                ChangeSelectedKeys(knownModel.With(x => x.Key), defaultKeys);
                SetDeviceLoginPasswordValue(knownModel);
            }
        }

        protected void UseServerKeys_Changed(object sender, EventArgs e)
        {
            if (!MaskedChanges && !_resettingDevice)
            {
                _resettingDevice = true;
                try
                {
                    AcknowledgeIdentificationChange(SelectedModel.Value.With(x => x.Key).With(x => x.Name), IsApp2AppModelMandatory, assignDefaultKeys: true);
                }
                catch (Exception ex)
                {
                    TULogger.WriteError(ex);
                    MessageBoxEx.ShowError(ex);
                }
                finally
                {
                    _resettingDevice = false;
                }
            }
        }

        private void ChangeSelectedKeys(IDeviceModel model, IDeviceKeys keys)
        {
            _selectedKeys.GetValuesFrom(keys);
            KeysEnabled.SetValue(model.With(x => x.Supports(ModelParam.KEYS_FOR_AUTHENTICATION)));
            KeysOrigin.SetValue(_selectedKeys.Origin);
            UpdateHasKeysFlag();
            UpdateCanConnectFlag();
        }

        private void UpdateHasKeysFlag()
        {
            HasKeys.SetValue(_selectedKeys.HasKeyT || _selectedKeys.HasKeyC || _selectedKeys.HasPWD0);
        }

        private void SetDeviceLoginPasswordValue(KVPair<IDeviceModel, string> knownModel)
        {
            var deviceLoginPasswordEnabled = knownModel != null ? UIDeviceRules.IsDeviceLoginPasswordSupported(knownModel.Key) : false;
            DeviceLoginPasswordEnabled.SetValue(deviceLoginPasswordEnabled);

            var deviceLoginPassword = knownModel.With(x => x.Key.With(z => z.User0Password)).ToASCIIDecodedStringNullIfEmpty();
            DeviceLoginPassword.SetValue(deviceLoginPassword);
        }

        private void ImportKeys(IDeviceKeys keys)
        {
            if (keys != null)
            {
                using (MaskChanges())
                {
                    keys.Origin = DeviceKeysOrigin.Imported;
                    ChangeSelectedKeys(SelectedModel.Value.With(x => x.Key), keys);
                }

                AcknowledgeIdentificationChange(SelectedModel.Value.With(x => x.Key).With(x => x.Name), IsApp2AppModelMandatory, assignDefaultKeys: false);
            }
        }

        private void UpdateCanConnectFlag()
        {
            bool canConnect = false;

            if (HasSelectedModel)
            {
                bool supportKeys = SelectedModel.Value.Key.Supports(ModelParam.KEYS_FOR_AUTHENTICATION);
                bool useServerKeys = UseServerKeys.Value;

                canConnect = (supportKeys && HasKeys.Value) || (supportKeys && useServerKeys) || !supportKeys;
            }

            CanConnectWithDevice.SetValue(canConnect);
        }

        private void AcknowledgeIdentificationChange(DeviceModelNames modelName, bool isModelMandatory, bool assignDefaultKeys)
        {
            using (MaskChanges())
            using (var holder = DeviceCommunicator.Instance.GetExclusiveAccess(this))
            {
                holder.Context.PauseBackgroundWorks(RETIAMMSettings.DefaultCancelOverallTimeout);

                ForgetIdentifiedDevice(holder, RETIAMMSettings.DefaultCancelOverallTimeout);

                ChangeSelectedModel(modelName, isModelMandatory, assignDefaultKeys: assignDefaultKeys);
            }

            OnChanged(new DeviceIdentifyEventArgs(DeviceConnectorChangeReason.ValuesChanged));
        }

        private void ForgetIdentifiedDevice(DeviceCommContextHolder holder, int? timeoutMsecs)
        {
            _downloadedKeysFromServer = null;
            holder.Context.ForgetAdaptersAndProxies();
            Parent.WorkOrder.Device.CommSessionData.Clear();
        }

        public void IdentifyDevice(IdentifyReason identifyReason, SequenceModelParam smpRead)
        {
            if (_resettingDevice)
                return;

            _resettingDevice = true;
            try
            {
                using (var holder = DeviceCommunicator.Instance.GetExclusiveAccess(this))
                {
                    holder.Context.PauseBackgroundWorks(RETIAMMSettings.DefaultCancelOverallTimeout);

                    IDeviceModel currentModel = identifyReason == IdentifyReason.Detect ? SelectedModel.Value.Key : Parent.WorkOrder.Device.Model;

                    if (DeviceLoginPasswordEnabled.Value)
                    {
                        ChangeSelectedKeys(currentModel, DeviceKeys.CreateForUser0Password(DeviceLoginPassword.Value));
                    }

                    DetectAndValidate(holder, currentModel, _selectedKeys, identifyReason);

                    IDevice detectedDevice = holder.Context.Adapter.With(x => x.Device);

                    if (detectedDevice == null || detectedDevice.CommSessionData.IdentificationCanceled)
                        return;

                    if (detectedDevice.CommSessionData.IsConnected)
                    {
                        IDeviceActivity activityForReading = ReadContent(holder, smpRead);

                        holder.Context.StartBackgroundWorks();

                        DeviceConnectorChangeReason reason;
                        switch (identifyReason)
                        {
                            case IdentifyReason.Refresh:
                                reason = DeviceConnectorChangeReason.DeviceRefreshed;
                                break;

                            case IdentifyReason.Write:
                                reason = DeviceConnectorChangeReason.DeviceWritten;
                                break;

                            default:
                                reason = DeviceConnectorChangeReason.DeviceDetected;
                                break;
                        }

                        OnChanged(new DeviceIdentifyEventArgs(reason));

                        if (CFGNEGDB.IsDiagnosticsOutputModuleEnabled(App.UserContext.IDN))
                            NotifyActivityResultsToUser(new ProceedEventArgs(activityForReading));
                    }
                }
            }
            catch (Exception ex)
            {
                TULogger.WriteError(ex);
                MessageBoxEx.ShowError(ex);
            }
            finally
            {
                _resettingDevice = false;
            }
        }

        private void DetectAndValidate(DeviceCommContextHolder holder, IDeviceModel model, IDeviceKeys keys, IdentifyReason identifyReason)
        {
            string title = ResourcesHelper.FindResourceString("DetectingDevice");

            IDeviceModel newChosenModel = null;
            DeviceDetectionChecker checker = null;
            bool mustDownloadKeys = identifyReason == IdentifyReason.Detect ? UseServerKeys.Value : false;

            while (true)
            {
                if (newChosenModel == null)
                    checker = new DeviceDetectionChecker(title, holder, model, keys,
                                                                                canChangeDeviceModel: identifyReason == IdentifyReason.Detect);
                holder.Context.UseDevice(checker.Device);

                bool isSuccess = checker.DetectDevice();

                if (!isSuccess)
                {
                    if (identifyReason == IdentifyReason.Detect)
                    {
                        ForgetIdentifiedDevice(holder, null);
                    }
                    else
                    {
                        Parent.WorkOrder.Device.CommSessionData.IsConnected = false;
                        holder.Context.UseDevice(Parent.WorkOrder.Device);
                    }
                    break;
                }


                // 1) Ricavare i modelli conosciuti che matchano in qualche modo con l'identificativo e il protocollo
                if (isSuccess)
                    isSuccess = checker.LoadAndCheckKnownMatchingModels();

                // 2) Filtrare i modelli che matchano con i moduli sw abilitati
                if (isSuccess)
                    isSuccess = checker.LoadAndCheckLicensedModels();

                // 3) Verificare che il model sia quello previsto, altrimenti chiedere conferma (se non in App2App con modello specificato)
                if (isSuccess)
                {
                    isSuccess = checker.CheckIfModelExpected(identifyReason, out newChosenModel);

                    if (isSuccess && newChosenModel != null)
                    {
                        using (MaskChanges())
                            ChangeSelectedModel(newChosenModel.Name, IsApp2AppModelMandatory, assignDefaultKeys: true);

                        checker.Device.Model.GetValuesFrom(newChosenModel);
                        checker.Device.Keys.GetValuesFrom(_selectedKeys);
                        mustDownloadKeys = UseServerKeys.Value;

                        continue;
                    }
                }

                if (isSuccess && identifyReason == IdentifyReason.Detect)
                {
                    if (mustDownloadKeys)
                        isSuccess = DownloadKeysIfNeededFor(checker.Device);

                    if (isSuccess)
                        mustDownloadKeys = false;

                    if (isSuccess)
                        isSuccess = checker.ReadFirmwareVersionsIfNeeded();

                    if (isSuccess)
                    {
                        bool applyVersioning = checker.ApplyVersioningIfNeeded(out newChosenModel);
                        if (applyVersioning)
                        {
                            checker.Device.Model.GetValuesFrom(newChosenModel);
                            continue;
                        }
                    }
                }

                // 4) Verificare se la matricola è coperto dai moduli sw abilitati (regole custom per ciascun modello)
                if (isSuccess)
                    isSuccess = checker.CheckSoftwareModules();

                // 6) TO DO: nel caso di organizer inizializzata verificare che la
                // matricola rilevata sia quella dell'organizer altrimenti
                // chiedere
                // conferma
                if (isSuccess && identifyReason == IdentifyReason.Detect)
                {
                }

                if (isSuccess && identifyReason == IdentifyReason.Detect)
                    isSuccess = checker.CheckIfSerialNumberExpected();

                if (isSuccess)
                    isSuccess = checker.CheckIfActivitiesSupported();

                checker.Device.CommSessionData.IsIdentified = isSuccess;
                checker.Device.CommSessionData.IsConnected = isSuccess;

                if (isSuccess)
                {
                    if (App.App2App.IsApplicable)
                    {
                        App.App2App.WorkOrder.UpdateIdentity(checker.Device);
                    }
                    else
                    {
                        if (identifyReason != IdentifyReason.Detect)
                        {
                            Parent.WorkOrder.Device.CommSessionData.IsIdentified = isSuccess;
                            Parent.WorkOrder.Device.CommSessionData.IsConnected = isSuccess;
                        }
                        else
                        {
                            BLWorkOrder workOrder = BLWorkOrder.Create<BLWorkOrder>(App.UserContext.IDN, App.UserContext.KOP, checker.Device);
                            Parent.WorkOrder = workOrder;
                        }
                    }

                    bool deviceModelChanged = checker.Device.Model.Name != SelectedModel.Value.Key.Name;
                    if (IsApp2AppModelMandatory || deviceModelChanged)
                    {
                        using (MaskChanges())
                            ChangeSelectedModel(checker.Device.Model.Name, IsApp2AppModelMandatory, assignDefaultKeys: false);
                    }

                    holder.Context.UseDevice(Parent.WorkOrder.Device);

                    LogIdentificationSuccess();
                }

                break;
            }
        }

        private void LogIdentificationSuccess()
        {
            StringBuilder sb = new StringBuilder();

            IDevice device = Parent.WorkOrder.Device;

            sb.Append("Model:" + device.Model.Name.ToString());

            if (!device.FirmwareVersion.Value.IsNullOrEmpty())
                sb.Append(", Firmware:" + device.FirmwareVersion.Value);

            if (!device.MetrologicalFirmwareVersion.Value.IsNullOrEmpty())
                sb.Append(", Metrological Firmware:" + device.MetrologicalFirmwareVersion.Value);

            if (!device.MetrologicalFirmwareVersion.Value.IsNullOrEmpty())
                sb.Append(", Non Metrological Firmware:" + device.NonMetrologicalFirmwareVersion.Value);

            if (!device.SerialNumber.Value.IsNullOrEmpty())
                sb.Append(", Serial Number:" + device.SerialNumber.Value);

            if (!device.MeteringPointID.Value.IsNullOrEmpty())
                sb.Append(", MeteringPointID:" + device.MeteringPointID.Value);

            TULogger.WriteInfo("IDENTIFICATION SUCCESS: {0}", sb.ToString());
        }

        private bool DownloadKeysIfNeededFor(IDevice device)
        {
            if (device.Model.Supports(ModelParam.KEYS_FOR_AUTHENTICATION))
            {
                MDMSecurityKeys securityKeys = new MDMSecurityKeys();

                DeviceKeysDownloadFromServerCommand cmdAcquireKeysFromServer = new DeviceKeysDownloadFromServerCommand(
                                                                               () => device,
                                                                               () => App.CreateAMMService(),
                                                                               () => false,
                                                                               () => true);
                cmdAcquireKeysFromServer.CommandCompleted += k => securityKeys = k;
                cmdAcquireKeysFromServer.Execute();

                if (securityKeys != null && securityKeys.WSKeys != null)
                {
                    TULogger.WriteInfo("One set of keys acquired from Server");
                    _downloadedKeysFromServer = securityKeys.Keys;
                    device.Keys.GetValuesFrom(securityKeys.Keys);
                }
                else
                {
                    string errorMessage = (string)ResourcesHelper.FindResource("NoDeviceKeyReceived");
                    TULogger.WriteInfo(errorMessage);
                    return false;
                }
            }

            return true;
        }

        private IDeviceActivity ReadContent(DeviceCommContextHolder holder, SequenceModelParam smpRead)
        {
            IDeviceActivity activityForReading = Parent.WorkOrder.CreateActivityIfNeeded(DeviceActivityCauses.ReadDiagnostics);

            IDeviceSequence sequenceForReading = activityForReading.CreateSequenceIfNeededAndMakeCurrent(smpRead);
            activityForReading.ClearSequence(sequenceForReading.ID, true);

            if (activityForReading.DB.SDATE == null)
                activityForReading.DB.SDATE = DateTime.Now;

            string title = ResourcesHelper.FindResourceString("ReadingDevice");

            ITask<Exception> tReadDeviceData = DeviceActivityTaskFactory.Create(activityForReading, holder.Context.Adapter);

            ITaskResult<Exception> readResult = ProgressDialog.Execute(title, tReadDeviceData);

            if (!readResult.Canceled)
            {
                if (readResult.Exception == null)
                {
                    activityForReading.ReconciliateSequenceResult(sequenceForReading.ID);
                }
                else
                    throw readResult.Exception;
            }

            return activityForReading;
        }

        public ProceedResult ProceedCore(IDeviceActivityPerformer performer)
        {
            ProceedResult result = new ProceedResult();

            if (_resettingDevice)
                return result;

            _resettingDevice = true;
            try
            {
                result.ValidationStatus = performer.Validate();
                if (result.ValidationStatus.IsValid)
                {
                    try
                    {
                        ProceedEventArgs eBeforeExecute = new ProceedEventArgs(performer.Activity);
                        performer.OnBeforeExecute(eBeforeExecute);

                        if (!eBeforeExecute.Cancel)
                        {
                            TULogger.WriteInfo("Performing activity {0} - Start", performer.Activity.Description);

                            ProceedEventArgs eExecutionResult = new ProceedEventArgs(performer.Activity);

                            using (var holder = DeviceCommunicator.Instance.GetExclusiveAccess(this))
                            {
                                holder.Context.PauseBackgroundWorks(RETIAMMSettings.DefaultCancelOverallTimeout);

                                try
                                {
                                    ITaskResult<Exception> writeResult;
                                    IDevice device = performer.WorkOrder.Device;
                                    bool isDeviceConnected = false;

                                    if (!eBeforeExecute.IsSkipIdentification)
                                    {
                                        DetectAndValidate(holder, device.Model, device.Keys, IdentifyReason.Write);
                                        isDeviceConnected = holder.Context.Adapter.With(x => x.Device).With(x => x.CommSessionData.IsConnected);
                                    }
                                    else
                                    {
                                        isDeviceConnected = device.CommSessionData.IsConnected;
                                    }

                                    if (!isDeviceConnected)
                                    {
                                        MessageBoxEx.ShowError(CommResources.NoDeviceDetected);
                                    }
                                    else
                                    {
                                        if (performer.Activity.StartDate == null)
                                            performer.Activity.StartDate = DateTime.Now;

                                        ITask<Exception> tWrite = DeviceActivityTaskFactory.Create(performer.Activity, holder.Context.Adapter);
                                        tWrite.ProgressRequestConfirmation += new Action<TaskProgressRequestConfirmationEventArgs>(eConfirm => performer.OnProgressRequestConfirmation(eConfirm));

                                        performer.PrepareActivitySequenceForWriting();
                                        performer.OnSetupActivityForWriting();

                                        string doingTitle = performer.Activity.CAU != DeviceActivityCauses.DataReadings ? "WritingDevice" : "ReadingDevice";
                                        writeResult = ProgressDialog.Execute(ResourcesHelper.FindResourceString(doingTitle), tWrite);

                                        if (!writeResult.Canceled || performer.InterestedToPartialResults())
                                        {
                                            if (writeResult.Exception == null || performer.InterestedToPartialResults())
                                            {
                                                TULogger.WriteInfo("ProceedCore activity {0}", performer.Activity.Description);

                                                performer.ReconciliateSequenceResult(performer.Activity.CurrentSequence.ID);

                                                performer.ReconciliateOrganizer();

                                                eExecutionResult.IsShowOutputToUser = !writeResult.Canceled;
                                                performer.OnExecutionResult(eExecutionResult);

                                                result.Executed = true;
                                                result.AreAllCriticalOperationsSuccessfulOrUnapplicable = performer.Activity.CurrentSequence.AreAllCriticalOperationsSuccessfulOrUnapplicable;

                                                TULogger.WriteInfo("Performing activity {0} - Notify Device Content Changed", performer.Activity.Description);
                                                Mediator.Instance.NotifyColleagues(App.MessageDeviceContentChanged, false);
                                            }
                                            else if (!writeResult.Canceled)
                                            {
                                                MessageBoxEx.ShowError(writeResult.Exception);
                                            }
                                        }
                                    }
                                }
                                finally
                                {
                                    holder.Context.StartBackgroundWorks();
                                }
                            }

                            if (eExecutionResult.IsShowOutputToUser)
                            {
                                NotifyActivityResultsToUser(eExecutionResult);
                            }
                        }
                    }
                    finally
                    {
                        performer.OnAfterExecute();
                        TULogger.WriteInfo("Performing activity {0} ended", performer.Activity.Description);
                    }
                }
                else
                    performer.RaiseScrollToFirstElementInError();
            }
            catch (Exception ex)
            {
                TULogger.WriteError(ex);
                throw;
            }
            finally
            {
                _resettingDevice = false;
            }

            return result;
        }

        public ITaskResult<T> Execute<T>(DeviceCommContextHolder holder, string title, ITask<T> task)
        {
            return ProgressDialog.Execute(title, task, null);
        }

        public ITaskResult<T> Execute<T>(DeviceCommContextHolder holder, string title, ITask<T> task, int? overallTimeout)
        {
            return ProgressDialog.Execute(title, task, overallTimeout);
        }

        public static void NotifyActivityResultsToUser(ProceedEventArgs eExecutionResult)
        {
            TULogger.WriteInfo("Performing activity {0} - Show results", eExecutionResult.Activity.Description);

            using (DeviceOperationsOutcomeViewModel vmOutcome = new DeviceOperationsOutcomeViewModel(null, null, eExecutionResult))
            {
                WindowHelper.ShowDialog<DeviceOperationsOutcomeWindow, DeviceOperationsOutcomeViewModel>(vmOutcome);
            }
        }

        public IConnectableLowerLayer CreatePhysicalConnection(IPhysicalConnectionSettings settings)
        {
            string portName = App.Settings.OpticalProbePort;

            RETIAMMDebug.Log(DebugLogSources.DeviceIO, "CONNECTOR: Creating SerialPort for {0}...", portName);

            IConnectableLowerLayer physicalLayer;

            if (!RETIAMMDebug.DEBUG_COMM_DEMO)
            {
                ITaskResult<List<ISerialPortInfo>> enumerateSerialPortsTaskResult = null;

                AppDispatcher.Invoke(new Action(() =>
                {
                    try
                    {
                        var enumerateSerialPortsTask = new EnumerateSerialPortsTask();
                        Action doWork = () => enumerateSerialPortsTaskResult = enumerateSerialPortsTask.ExecuteSync();
                        WaitTask tWait = new WaitTask(doWork, null, 500, ClientResources.GetResourceString("EnumeratingCommPorts"), "CONFIGURATION");
                        var tskSerialPortResult = ProgressDialog.Execute("Setup Serial Port", tWait);
                    }
                    catch (Exception ex)
                    {
                        TULogger.WriteError(ex);
                        //intentionally not rethrown
                    }
                }));

                ISerialPortInfo portInfo = null;

                if (enumerateSerialPortsTaskResult != null && enumerateSerialPortsTaskResult.Exception == null)
                    portInfo = enumerateSerialPortsTaskResult.Outcome.FirstOrDefault(x => x.DeviceID.ToUpper() == portName.ToUpper());

                if (portInfo == null)
                    portInfo = new Common.Comm.SerialPortInfo(portName);

                physicalLayer = new SerialLayer(portInfo, settings);
            }
            else
            {
                Comm.Layers.DemoData sampleData = Comm.Layers.DemoData.Create(@"Data\DemoPhysicalLayer20140731Firmware1.16.xml");
                physicalLayer = new Comm.Layers.DemoPhysicalLayer(sampleData);
            }

            return physicalLayer;
        }

        public new WorkOrderPerformViewModel Parent { get; protected set; }

        public string ExclusiveAccessCaller { get { return "CONNECTOR"; } }

        public int? ExclusiveAccessTimeoutMsecs { get { return Timeout.Infinite; } }

        public bool ExclusiveAccessSilently { get { return false; } }

        public ManualResetEvent ExclusiveAccessQueryCancel { get; private set; }

        [MediatorMessageSink(App.MessageConfigurationChanged)]
        public void OnNotifyConfigurationChanged(bool dummy)
        {
            AppDispatcher.Invoke(new Action(() =>
        {
            try
            {
                Bind();

                OnChanged(new DeviceIdentifyEventArgs(DeviceConnectorChangeReason.ValuesChanged));
            }
            catch (Exception ex)
            {
                TULogger.WriteError(ex);
                MessageBoxEx.ShowError(ex);
            }
        }));
        }

        protected virtual void OnChanged(DeviceIdentifyEventArgs e)
        {
            if (!MaskedChanges)
            {
                WeakActionEventBase<DeviceIdentifyEventArgs> handler = Changed;
                if (handler != null)
                    handler.Invoke(e);
            }
        }

        public RETIAMMValueInfo<KVPair<IDeviceModel, string>> SelectedModel { get; private set; }

        private bool HasSelectedModel
        {
            get { return SelectedModel.Value.With(x => x.Key) != null && !SelectedModel.Value.Key.IsUndefined; }
        }

        private bool IsApp2AppModelMandatory { get { return App.App2App.IsApplicable && !App.App2App.CanChangeDevice; } }

        public ObservableCollectionEx<KVPair<IDeviceModel, string>> ModelDataSource { get; private set; }

        public RETIAMMValueInfo<bool> KeysEnabled { get; protected set; }

        public RETIAMMValueInfo<DeviceKeysOrigin> KeysOrigin { get; private set; }

        private static readonly ValueInfoPropertyChangedEventArgs HasKeysArgs = ValueInfoPropertyChangedEventArgs.Create<DeviceConnectorViewModel>(x => x.HasKeys);
        public RETIAMMValueInfo<bool> HasKeys { get; protected set; }

        public RETIAMMValueInfo<bool> CanConnectWithDevice { get; protected set; }

        public RETIAMMValueInfo<bool> UseServerKeys { get; protected set; }

        public RETIAMMValueInfo<bool> DeviceLoginPasswordEnabled { get; protected set; }

        public RETIAMMValueInfo<string> DeviceLoginPassword { get; protected set; }

        public DeviceKeysImportFromFileCommand ImportDeviceKeysFromFileCommand { get; private set; }

        public RelayCommand IdentifyDeviceCommand { get; private set; }

        protected override void CreateCommands()
        {
            base.CreateCommands();

            ImportDeviceKeysFromFileCommand = new DeviceKeysImportFromFileCommand(this, () => SelectedModel.Value != null);
            ImportDeviceKeysFromFileCommand.CommandCompleted += ImportKeys;

            IdentifyDeviceCommand = new RelayCommand(() => IdentifyDevice(IdentifyReason.Detect, SequenceModelParam.SEQUENCE_DEFAULT), () => SelectedModel.Value != null);
        }

        public override void Dispose()
        {
            ExclusiveAccessQueryCancel.Dispose();
            base.Dispose();
        }
    }
}