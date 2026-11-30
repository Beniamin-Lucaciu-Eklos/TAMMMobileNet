using RETIAMM.Comm.IEC21;
using RETIAMM.Comm.IEC21.Layers;
using RETIAMM.Common.Apm;
using RETIAMM.Common.WorkOrder;
using RETIAMM.Contracts.Apm;
using RETIAMM.Contracts.Devices;
using RETIAMM.Contracts.WorkOrder;
using ClientResources = RETIAMM.Resources.ResourcesHelper;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using RETIAMM.Contracts;

namespace RETIAMM.Comm.Tasks.IEC21
{
    public abstract class DeviceActivityTaskBaseForIEC21<TResult> : DeviceActivityTaskBase<IEC21DeviceField, IEC21Settings, TResult>
    {
        public DeviceActivityTaskBaseForIEC21(IEC21DeviceAdapter adapter, IDeviceActivity activity)
            : base(adapter, activity)
        {
            this.Adapter = adapter;
        }

        public new IEC21DeviceAdapter Adapter { get; protected set; }

        public override ITaskResult<IEC21DeviceField[]> PerformOperation(IDeviceOperation deviceOperation, IEC21DeviceField targetAttribute)
        {
            ITaskResult<IEC21DeviceField[]> taskResult = null;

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
                Exception exAcknowledge = null;

                if (deviceOperation.OperationActionType == DeviceOperationActionType.Write || deviceOperation.OperationActionType == DeviceOperationActionType.Action || deviceOperation.OperationActionType == DeviceOperationActionType.ImageTransfer)
                    exAcknowledge = targetAttribute.AcknowledgeWriting(this.Activity.Device, this.Activity.ValuesForWriting, exOperation);
                else if (deviceOperation.OperationActionType == DeviceOperationActionType.Read)
                    exAcknowledge = targetAttribute.AknowledgeReading(this.Activity.Device, exOperation);

                if (exOperation == null && exAcknowledge != null)
                    taskResult = new TaskResult<IEC21DeviceField[]>(new IEC21DeviceField[] { targetAttribute }, false, exAcknowledge);
            }
            else
                taskResult = new TaskResult<IEC21DeviceField[]>(new IEC21DeviceField[] { targetAttribute }, false, null);

            AssignOperationResult(deviceOperation, taskResult);

            return taskResult;
        }

        public override ITaskResult<IEC21DeviceField[]> PerformOperation(IDeviceOperation deviceOperation)
        {
            ITaskResult<IEC21DeviceField[]> result = null;

            foreach (var fi in deviceOperation.OperationInfo.SupportedFieldsInfosBy(Adapter.Device.Model))
            {
                if (fi.Supports(Adapter.Device.Model))
                {
                    IDeviceField fld = fi.CreateField(Adapter.Device);

                    result = PerformOperation(deviceOperation, (IEC21DeviceField)fld);

                    //Se fallisce una lettura di una operazione complessa è giusto continuare il ciclo
                    //Solo nelle scritture o execute si blocca
                    if (deviceOperation.OperationActionType != DeviceOperationActionType.Read && deviceOperation.OperationActionType != DeviceOperationActionType.ReadWithAccessParameters && !result.Outcome.First().IsValid)
                        break;
                }
            }

            return result;
        }

        protected override string GetDetailedOutcomeDescription(IDeviceOperation deviceOperation, IEC21DeviceField taskProperty)
        {
            return null;
        }
    }
}
