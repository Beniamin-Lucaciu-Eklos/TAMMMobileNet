using RETIAMM.Contracts.Devices;
using RETIAMM.Contracts.WorkOrder;
using System.Collections;
using System.Collections.Generic;
using System.Linq;

namespace RETIAMM.BL.Devices.Sequences
{
    public class BLDeviceSequence : IDeviceSequence
    {
        private List<IDeviceOperation> _operations = new List<IDeviceOperation>();

        internal BLDeviceSequence(IDeviceActivity parent, SequenceModelParam sequenceID)
        {
            Parent = parent;
            ID = sequenceID;
        }

        public IDeviceActivity Parent { get; private set; }

        IDeviceActivity IDeviceSequence.Parent { get { return this.Parent; } }

        public SequenceModelParam ID { get; private set; }

        public IDeviceOperation GetCommunicationTestOperation()
        {
            var testOperation = this.FirstOrDefault(x => x.OperationType == DeviceOperationType.TCO_A);
            return testOperation;
        }

        public bool Contains(DeviceOperationType operationType)
        {
            IDeviceOperation operation = _operations.FirstOrDefault(x => x.OperationType == operationType);
            return operation != null;
        }

        public IDeviceOperation Item(DeviceOperationType operationType)
        {
            IDeviceOperation operation = _operations.First(x => x.OperationType == operationType);
            return operation;
        }

        public IDeviceOperation Insert(int index, DeviceOperationType operationType)
        {
            IDeviceOperation operation = _operations.FirstOrDefault(x => x.OperationType == operationType);
            if (operation == null)
            {
                operation = new BLDeviceOperation(this, operationType);
                _operations.Insert(index, operation);
            }

            return operation;
        }

        public List<IDeviceOperation> AddRange(IEnumerable<DeviceOperationType> operationTypes)
        {
            return operationTypes.Select(x => Add(x)).ToList();
        }

        public IDeviceOperation Add(DeviceOperationType operationType)
        {
            IDeviceOperation operation = _operations.FirstOrDefault(x => x.OperationType == operationType);
            if (operation == null)
            {
                operation = new BLDeviceOperation(this, operationType);
                _operations.Add(operation);
            }
            return operation;
        }

        public IDeviceOperation AddIfSupported(DeviceOperationType operationType)
        {
            if (this.Parent.Device.Model.Supports(operationType))
            {
                IDeviceOperation operation = _operations.FirstOrDefault(x => x.OperationType == operationType);
                if (operation == null)
                {
                    operation = Add(operationType);
                }
                return operation;
            }
            else
                return null;
        }

        public void SetInPendingIfApplicable(DeviceOperationType operationType)
        {
            if (this.IsApplicable(operationType))
            {
                this.Add(operationType).SetInPending(true);
            }
        }

        public virtual bool IsApplicable(DeviceOperationType operationType)
        {
            bool isApplicable = Parent.Device.Model.Supports(operationType);
            return isApplicable;
        }

        public void Remove(IDeviceOperation operation)
        {
            _operations.Remove(operation);
        }

        public void RemoveAll()
        {
            _operations.RemoveAll(x => true);
        }

        public void JoinResults(IDeviceSequence sequence)
        {
            foreach (IDeviceOperation inOpe in sequence)
            {
                IDeviceOperation existingOpe = _operations.FirstOrDefault(x => x.OperationType == inOpe.OperationType);
                if (existingOpe != null)
                {
                    existingOpe.SetResult(inOpe.Result, inOpe.IsExecuted, inOpe.ResultDescription, inOpe.ResultShortDescription);
                }
            }
        }

        public bool AreAllCriticalOperationsSuccessfulOrUnapplicable { get { return _operations.Count > 0 && _operations.Where(x => x.IsCritical).Count(x => !x.IsSuccessfulOrUnapplicable) == 0; } }

        public bool AreAllOperationExecuted { get { return _operations.All(x => x.IsExecuted); } }

        public List<IDeviceOperation> SuccessfulOrUnapplicableOperations { get { return this.GetSuccessfulOrUnapplicableOperations().ToList(); } }

        List<IDeviceOperation> IDeviceSequence.SuccessfulOrUnapplicableOperations { get { return this.GetSuccessfulOrUnapplicableOperations().ToList<IDeviceOperation>(); } }

        private IEnumerable<IDeviceOperation> GetSuccessfulOrUnapplicableOperations()
        {
            var successfulOrUnapplicableOperations = _operations.Where(x => x.Result == DeviceOperationResult.Successful || x.Result == DeviceOperationResult.Unapplicable);
            return successfulOrUnapplicableOperations;
        }

        public List<IDeviceOperation> FailedOperations { get { return GetFailedOperations().ToList(); } }

        List<IDeviceOperation> IDeviceSequence.FailedOperations { get { return GetFailedOperations().ToList<IDeviceOperation>(); } }

        private IEnumerable<IDeviceOperation> GetFailedOperations()
        {
            var failedOperations = _operations.Where(x => x.Result == DeviceOperationResult.Unsuccessful);
            return failedOperations;
        }

        public int CompletedOperationsCount { get { return _operations.Count(x => x.Result == DeviceOperationResult.Successful || x.Result == DeviceOperationResult.Unapplicable); } }

        public int FailedOperationsCount { get { return FailedOperations.Count; } }

        public int TotalOperationsCount { get { return _operations.Count; } }

        public IEnumerator<IDeviceOperation> GetEnumerator()
        {
            return _operations.GetEnumerator();
        }

        IEnumerator IEnumerable.GetEnumerator()
        {
            return this.GetEnumerator();
        }

        public override string ToString()
        {
            string result = string.Format("Total: {0}, Completed: {1}, Failed: {2}", TotalOperationsCount, CompletedOperationsCount, FailedOperationsCount);
            return result;
        }
    }
}