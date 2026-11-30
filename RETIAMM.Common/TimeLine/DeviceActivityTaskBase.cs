using RETIAMM.Common.Apm;
using RETIAMM.Common.Devices;
using RETIAMM.Common.Extensions;
using RETIAMM.Contracts.Apm;
using RETIAMM.Contracts.Comm.Layers;
using RETIAMM.Contracts.Devices;
using RETIAMM.Contracts.WorkOrder;
using ClientResources = RETIAMM.Resources.ResourcesHelper;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using RETIAMM.Contracts;
using TaskExecutionCanceledException = RETIAMM.Common.Apm.TaskExecutionCanceledException;

namespace RETIAMM.Common.WorkOrder
{
    public abstract class DeviceActivityTaskBase<TField, TSettings, TResult> : TaskBase<TResult>
        where TField : IDeviceField
        where TSettings : ILayerSettings
    {
        public DeviceActivityTaskBase(DeviceAdapterBase<TField, TSettings> adapter, IDeviceActivity activity)
        {
            Adapter = adapter;
            Activity = activity;
            if (Activity != null)
                Activity.Attach(Adapter);
        }

        public DeviceAdapterBase<TField, TSettings> Adapter { get; protected set; }

        public IDeviceActivity Activity { get; protected set; }

        public IDeviceOperation PreparePendingOperation(DeviceOperationType operationType, bool isNeeded)
        {
            IDeviceOperation ope = Activity.CurrentSequence.AddIfSupported(operationType);
            if (ope != null && !isNeeded)
                ope.SetResultAsNotNecessary();
            return ope;
        }

        protected virtual void PrepareDefaultValues()
        {
        }

        protected abstract void PreparePendingOperations();

        public virtual IDeviceSequence CreateTemporarySequence()
        {
            return Activity.CreateTemporarySequence();
        }

        public void PerformPendingSequenceOperations()
        {
            PerformPendingSequenceOperations(Activity.CurrentSequence);
        }

        public virtual void PerformPendingSequenceOperations(IDeviceSequence sequence)
        {
            IsProgressIndeterminate = false;

            try
            {
                IEnumerable<IDeviceOperation> pendingOperations = sequence.Where(x => x.IsPending);
                int operationsCount = pendingOperations.Count();
                int i = 1;
                foreach (IDeviceOperation operation in pendingOperations)
                {
                    int progress = i * 100 / operationsCount;
                    if (!CanPerform(operation.Description, progress))
                        throw new TaskExecutionCanceledException();

                    bool stillPending = operation.IsPending;
                    if (stillPending)
                    {
                        try
                        {
                            PerformOperation(operation);
                            if (operation.IsMandatory && operation.Result == DeviceOperationResult.Unsuccessful)
                                throw new InvalidOperationException(operation.ResultDescription);
                        }
                        catch (Exception ex)
                        {
                            throw ex;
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

        public abstract ITaskResult<TField[]> PerformOperation(IDeviceOperation deviceOperation, TField targetAttribute);

        public virtual ITaskResult<TField[]> PerformOperation(IDeviceOperation deviceOperation, params TField[] targetAttributes)
        {
            ITaskResult<TField[]> taskResult = null;

            foreach (var field in targetAttributes)
            {
                taskResult = PerformOperation(deviceOperation, field);
                if (deviceOperation.Result == DeviceOperationResult.Unsuccessful)
                    break;
            }

            return taskResult;
        }

        public abstract ITaskResult<TField[]> PerformOperation(IDeviceOperation deviceOperation);

        protected Exception GetOperationException(ITaskResult<TField[]> taskResult)
        {
            Exception taskException = null;

            if (taskResult.Exception != null)
                taskException = taskResult.Exception;
            else
            {
                TField taskProperty = taskResult.Outcome.FirstOrDefault();

                if (!RETIAMMDebug.DEBUG_COMM_DEMO)
                {
                    if (taskProperty.With(x => x.ValueException != null))
                        taskException = taskProperty.ValueException;
                }
            }

            return taskException;
        }

        protected DeviceOperationResult GetOperationResult(ITaskResult<TField[]> taskResult)
        {
            Exception taskException = GetOperationException(taskResult);
            if (taskException == null)
            {
                return DeviceOperationResult.Successful;
            }
            else
            {
                return DeviceOperationResult.Unsuccessful;
            }
        }

        protected void AssignOperationResult(IDeviceOperation deviceOperation, ITaskResult<TField[]> taskResult)
        {
            DeviceOperationResult result = GetOperationResult(taskResult);

            if (result == DeviceOperationResult.Successful)
            {
                TField taskProperty = taskResult.Outcome.FirstOrDefault();

                string description = taskProperty.With(x => GetDetailedOutcomeDescription(deviceOperation, x));

                if (!RETIAMMDebug.DEBUG_COMM_DEMO)
                    deviceOperation.SetResult(DeviceOperationResult.Successful, true, description, ClientResources.GetResourceString("OperationActionSuccessfulDetailInfo"));
                else
                    deviceOperation.SetResult(DeviceOperationResult.Successful, true, "Demo " + description, ClientResources.GetResourceString("OperationActionSuccessfulDetailInfo"));
            }
            else
            {
                Exception taskException = GetOperationException(taskResult);
                deviceOperation.SetResult(DeviceOperationResult.Unsuccessful, false, taskException.Message);
            }
        }

        protected abstract string GetDetailedOutcomeDescription(IDeviceOperation deviceOperation, TField taskProperty);
    }
}