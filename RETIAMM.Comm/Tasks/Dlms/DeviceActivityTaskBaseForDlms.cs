using RETIAMM.Comm.Dlms;
using RETIAMM.Comm.Dlms.Layers;
using RETIAMM.Common.Apm;
using RETIAMM.Common.WorkOrder;
using RETIAMM.Contracts;
using RETIAMM.Contracts.Apm;
using RETIAMM.Contracts.Devices;
using RETIAMM.Contracts.WorkOrder;
using System;
using System.Linq;

namespace RETIAMM.Comm.Tasks.Dlms
{
    public abstract class DeviceActivityTaskBaseForDlms<TResult> : DeviceActivityTaskBase<DLMSFieldBase, DLMSSettings, TResult>
    {
        public DeviceActivityTaskBaseForDlms(DLMSDeviceAdapter adapter, IDeviceActivity activity)
            : base(adapter, activity)
        {
            Adapter = adapter;
        }

        public new DLMSDeviceAdapter Adapter { get; protected set; }

        public override ITaskResult<DLMSFieldBase[]> PerformOperation(IDeviceOperation deviceOperation, DLMSFieldBase targetAttribute)
        {
            ITaskResult<DLMSFieldBase[]> taskResult = null;

            if (!RETIAMMDebug.DEBUG_COMM_DEMO)
            {
                if (deviceOperation.OperationActionType == DeviceOperationActionType.Write || deviceOperation.OperationActionType == DeviceOperationActionType.Action || deviceOperation.OperationActionType == DeviceOperationActionType.ImageTransfer)
                {
                    targetAttribute.SetValue(Activity.Device, Activity.ValuesForWriting);

                    taskResult = Adapter.Talker.Write(Adapter.CurrentSettings, Adapter.Device, targetAttribute);
                }
                else
                {
                    taskResult = Adapter.Talker.Read(Adapter.CurrentSettings, Adapter.Device, targetAttribute);
                }

                Exception exOperation = GetOperationException(taskResult);
                Exception exAcknowledge = null;

                if (deviceOperation.OperationActionType == DeviceOperationActionType.Write || deviceOperation.OperationActionType == DeviceOperationActionType.Action || deviceOperation.OperationActionType == DeviceOperationActionType.ImageTransfer)
                    exAcknowledge = targetAttribute.AcknowledgeWriting(Activity.Device, Activity.ValuesForWriting, exOperation);
                else if (deviceOperation.OperationActionType == DeviceOperationActionType.Read)
                    exAcknowledge = targetAttribute.AknowledgeReading(Activity.Device, exOperation);

                if (exOperation == null && exAcknowledge != null)
                    taskResult = new TaskResult<DLMSFieldBase[]>(new DLMSFieldBase[] { targetAttribute }, false, exAcknowledge);
            }
            else
            {
                if (deviceOperation.OperationActionType == DeviceOperationActionType.Write || deviceOperation.OperationActionType == DeviceOperationActionType.Action || deviceOperation.OperationActionType == DeviceOperationActionType.ImageTransfer)
                {
                    targetAttribute.SetValue(DLMSDemoValuesStore.Instance.Values, Activity.ValuesForWriting);
                    targetAttribute.AcknowledgeWriting(Activity.Device, Activity.ValuesForWriting, null);
                    targetAttribute.AcknowledgeWriting(DLMSDemoValuesStore.Instance.Values, Activity.ValuesForWriting, null);
                }
                else if (deviceOperation.OperationActionType == DeviceOperationActionType.Read)
                {
                    //targetAttribute.SetValue(DLMSDemoValuesStore.Instance.Values, Activity.Device);
                    //targetAttribute.AknowledgeReading(Activity.Device, null);
                }

                System.Threading.Thread.Sleep(100);
                taskResult = new TaskResult<DLMSFieldBase[]>(new DLMSFieldBase[] { targetAttribute }, false, null);
            }

            AssignOperationResult(deviceOperation, taskResult);

            return taskResult;
        }

        public override ITaskResult<DLMSFieldBase[]> PerformOperation(IDeviceOperation deviceOperation)
        {
            ITaskResult<DLMSFieldBase[]> result = null;

            foreach (var fi in deviceOperation.OperationInfo.SupportedFieldsInfosBy(Adapter.Device.Model))
            {
                if (fi.Supports(Adapter.Device.Model))
                {
                    IDeviceField fld = fi.CreateField(Adapter.Device);

                    result = PerformOperation(deviceOperation, (DLMSFieldBase)fld);

                    //Se fallisce una lettura di una operazione complessa è giusto continuare il ciclo
                    //Solo nelle scritture o execute si blocca
                    if (deviceOperation.OperationActionType != DeviceOperationActionType.Read && deviceOperation.OperationActionType != DeviceOperationActionType.ReadWithAccessParameters && !result.Outcome.First().IsValid)
                        break;
                }
            }

            return result;
        }

        protected override string GetDetailedOutcomeDescription(IDeviceOperation deviceOperation, DLMSFieldBase taskProperty)
        {
            return Adapter.GetDetailedOutcomeDescription(deviceOperation, taskProperty, Activity.ValuesForWriting);
        }
    }
}
