using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using RETIAMM.Common.WorkOrder;
using RETIAMM.Comm.Ctr.Layers;
using RETIAMM.Contracts.WorkOrder;
using RETIAMM.Contracts.Apm;
using RETIAMM.Contracts.Devices;
using RETIAMM.Common.Apm;
using ClientResources = RETIAMM.Resources.ResourcesHelper;
using RETIAMM.Comm.Ctr;
using RETIAMM.Contracts;

namespace RETIAMM.Comm.Tasks.Ctr
{
    public abstract class DeviceActivityTaskBaseForCtr<TResult> : DeviceActivityTaskBase<CtrFieldBase, CtrSettings, TResult>
    {
        private int _currentPendingFieldIndexForWriting;
        private int _pendingFieldsCountForWriting;

        public DeviceActivityTaskBaseForCtr(CtrDeviceAdapter adapter, IDeviceActivity activity)
            : base(adapter, activity)
        {
            this.Adapter = adapter;
        }

        public new CtrDeviceAdapter Adapter { get; protected set; }

        public override void PerformPendingSequenceOperations(IDeviceSequence sequence)
        {
            PerformPendingSequenceOperations(sequence, false);
        }

        public void PerformPendingSequenceOperations(IDeviceSequence sequence, bool isProgressIndeterminate)
        {
            IsProgressIndeterminate = isProgressIndeterminate;

            try
            {
                IEnumerable<IDeviceOperation> pendingOperations = sequence.Where(x => x.IsPending);

                _pendingFieldsCountForWriting = pendingOperations.Where(x => x.OperationActionType == DeviceOperationActionType.Write)
                                                                    .Select(x => x.OperationInfo.SupportedFieldsInfosBy(Adapter.Device.Model).Count)
                                                                    .Sum();
                _currentPendingFieldIndexForWriting = -1;

                int operationsCount = pendingOperations.Count();
                int i = 1;
                foreach (IDeviceOperation operation in pendingOperations)
                {
                    int progress = i * 100 / operationsCount;
                    if (!CanPerform(operation.Description, progress))
                        throw new TaskCanceledException();

                    bool stillPending = operation.IsPending;
                    if (stillPending)
                    {
                        try
                        {
                            PerformOperation(operation);
                            if (operation.IsMandatory && operation.Result == DeviceOperationResult.Unsuccessful)
                                throw new InvalidOperationException(operation.ResultDescription);
                        }
                        catch (Exception)
                        {
                            throw;
                        }
                    }

                    i++;
                }
            }
            catch (Exception)
            {
                throw;
            }
        }

        public override ITaskResult<CtrFieldBase[]> PerformOperation(IDeviceOperation deviceOperation, CtrFieldBase targetAttribute)
        {
            ITaskResult<CtrFieldBase[]> taskResult = null;

            if (deviceOperation.OperationActionType == DeviceOperationActionType.Write)
            {
                _currentPendingFieldIndexForWriting++;
                targetAttribute.IsFirstItem = _currentPendingFieldIndexForWriting == 0;
                targetAttribute.IsLastItem = _currentPendingFieldIndexForWriting == _pendingFieldsCountForWriting - 1;
            }

            if (!RETIAMMDebug.DEBUG_COMM_DEMO)
            {
                if (deviceOperation.OperationActionType == DeviceOperationActionType.Write || deviceOperation.OperationActionType == DeviceOperationActionType.Action || deviceOperation.OperationActionType == DeviceOperationActionType.ImageTransfer)
                {
                    targetAttribute.SetValue(this.Activity.Device, this.Activity.ValuesForWriting);

                    taskResult = Adapter.Talker.Write(Adapter.CurrentSettings, Adapter.Device, targetAttribute);
                }
                else
                {
                    taskResult = Adapter.Talker.Read(Adapter.CurrentSettings, Adapter.Device, targetAttribute);
                }

                Exception exOperation = GetOperationException(taskResult);

                if (deviceOperation.OperationActionType == DeviceOperationActionType.Write && exOperation is CtrBeforeConversationException)
                {
                    _currentPendingFieldIndexForWriting--;
                    _pendingFieldsCountForWriting--;
                }

                Exception exAcknowledge = null;

                if (deviceOperation.OperationActionType == DeviceOperationActionType.Write || deviceOperation.OperationActionType == DeviceOperationActionType.Action || deviceOperation.OperationActionType == DeviceOperationActionType.ImageTransfer)
                    exAcknowledge = targetAttribute.AcknowledgeWriting(this.Activity.Device, this.Activity.ValuesForWriting, exOperation);
                else if (deviceOperation.OperationActionType == DeviceOperationActionType.Read)
                    exAcknowledge = targetAttribute.AknowledgeReading(this.Activity.Device, exOperation);

                if (exOperation == null && exAcknowledge != null)
                    taskResult = new TaskResult<CtrFieldBase[]>(new CtrFieldBase[] { targetAttribute }, false, exAcknowledge);
            }
            else
            {
                if (deviceOperation.OperationActionType == DeviceOperationActionType.Write || deviceOperation.OperationActionType == DeviceOperationActionType.Action || deviceOperation.OperationActionType == DeviceOperationActionType.ImageTransfer)
                {
                    targetAttribute.SetValue(CtrDemoValuesStore.Instance.Values, Activity.ValuesForWriting);
                    targetAttribute.AcknowledgeWriting(Activity.Device, Activity.ValuesForWriting, null);
                    targetAttribute.AcknowledgeWriting(CtrDemoValuesStore.Instance.Values, this.Activity.ValuesForWriting, null);
                }
                taskResult = new TaskResult<CtrFieldBase[]>(new CtrFieldBase[] { }, false, null);
            }

            AssignOperationResult(deviceOperation, taskResult);

            return taskResult;
        }

        public override ITaskResult<CtrFieldBase[]> PerformOperation(IDeviceOperation deviceOperation)
        {
            ITaskResult<CtrFieldBase[]> result = null;

            foreach (var fi in deviceOperation.OperationInfo.SupportedFieldsInfosBy(Adapter.Device.Model))
            {
                CtrFieldBase fld = (CtrFieldBase)fi.CreateField(Adapter.Device);

                result = PerformOperation(deviceOperation, (CtrFieldBase)fld);

                if (!RETIAMMDebug.DEBUG_COMM_DEMO)
                {
                    //Se fallisce una lettura di una operazione complessa è giusto continuare il ciclo
                    //Solo nelle scritture si blocca o execute
                    if (deviceOperation.OperationActionType != DeviceOperationActionType.Read && deviceOperation.OperationActionType != DeviceOperationActionType.ReadWithAccessParameters && !result.Outcome.First().IsValid)
                        break;
                }
            }

            return result;
        }

        protected override string GetDetailedOutcomeDescription(IDeviceOperation deviceOperation, CtrFieldBase taskProperty)
        {
            return null;
            //return this.Adapter.GetDetailedOutcomeDescription(deviceOperation, taskProperty, this.Activity.ValuesForWriting);
        }

        protected void ConnectTalker()
        {
            IDevice device = Activity.Device;
            IDeviceModel model = device.Model;
            Adapter.ConnectTalker(model.KeyC, CtrSettings.DefaultTimeout, CtrSettings.DefaultRetries, device.CommSessionData.CurrentBaudRate, model.StopBits);
        }

        protected void DisconnectTalker()
        {
            Adapter.DisconnectTalker(Adapter.CurrentSettings);
        }
    }
}