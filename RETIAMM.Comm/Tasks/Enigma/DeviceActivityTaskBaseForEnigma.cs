using RETIAMM.Comm.Enigma;
using RETIAMM.Comm.Enigma.Layers;
using RETIAMM.Common.Apm;
using RETIAMM.Common.WorkOrder;
using RETIAMM.Common.Extensions;
using RETIAMM.Contracts.Apm;
using RETIAMM.Contracts.Devices;
using RETIAMM.Contracts.WorkOrder;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace RETIAMM.Comm.Tasks.Enigma
{
    public abstract class DeviceActivityTaskBaseForEnigma<TResult> : DeviceActivityTaskBase<EnigmaFieldBase, EnigmaSettings, TResult>
    {
        protected StructuresExecution _structuresExecution;

        public DeviceActivityTaskBaseForEnigma(EnigmaDeviceAdapter adapter, IDeviceActivity activity)
            : base(adapter, activity)
        {
            Adapter = adapter;
            _structuresExecution = new StructuresExecution();
        }

        public new EnigmaDeviceAdapter Adapter { get; protected set; }

        public override ITaskResult<EnigmaFieldBase[]> PerformOperation(IDeviceOperation deviceOperation, EnigmaFieldBase targetAttribute)
        {
            ITaskResult<EnigmaFieldBase[]> taskResult = null;

            try
            {
            if (deviceOperation.OperationActionType == DeviceOperationActionType.Write
                || deviceOperation.OperationActionType == DeviceOperationActionType.Action
                || deviceOperation.OperationActionType == DeviceOperationActionType.ImageTransfer)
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

            if (deviceOperation.OperationActionType == DeviceOperationActionType.Write
                || deviceOperation.OperationActionType == DeviceOperationActionType.Action)
                exAcknowledge = targetAttribute.AcknowledgeWriting(Activity.Device, Activity.ValuesForWriting, exOperation);
            else if (deviceOperation.OperationActionType == DeviceOperationActionType.Read)
                exAcknowledge = targetAttribute.AknowledgeReading(Activity.Device, exOperation);

            if (exOperation == null && exAcknowledge != null)
                taskResult = new TaskResult<EnigmaFieldBase[]>(new EnigmaFieldBase[] { targetAttribute }, false, exAcknowledge);

            AssignOperationResult(deviceOperation, taskResult);
            }
            catch (Exception ex)
            {
                throw ex;
            }
            return taskResult;
        }

        public override ITaskResult<EnigmaFieldBase[]> PerformOperation(IDeviceOperation deviceOperation)
        {
            ITaskResult<EnigmaFieldBase[]> result = null;

            foreach (var fi in deviceOperation.OperationInfo.SupportedFieldsInfosBy(Adapter.Device.Model))
            {
                if (fi.Supports(Adapter.Device.Model))
                {
                    EnigmaFieldBase fld = (EnigmaFieldBase)fi.CreateField(Adapter.Device);

                    if (!_structuresExecution.IsEnabled || !_structuresExecution.IsStructureWorked(fld.StructureID))
                    {
                        result = PerformOperation(deviceOperation, fld);
                        _structuresExecution.AddWorkedStructure(fld.StructureID, result);
                        //Se fallisce una lettura di una operazione complessa è giusto continuare il ciclo
                        //Solo nelle scritture o execute si blocca
                        if (deviceOperation.OperationActionType != DeviceOperationActionType.Read
                            && deviceOperation.OperationActionType != DeviceOperationActionType.ReadWithAccessParameters
                            && !result.Outcome.First().IsValid)
                            break;
                    }
                    else
                    {
                        result = _structuresExecution.GetWorkedResult(fld.StructureID);
                        AssignOperationResult(deviceOperation, result);
                    }
                }
            }

            return result;
        }

        protected override string GetDetailedOutcomeDescription(IDeviceOperation deviceOperation, EnigmaFieldBase taskProperty)
        {
            return null;
        }
    }
}
