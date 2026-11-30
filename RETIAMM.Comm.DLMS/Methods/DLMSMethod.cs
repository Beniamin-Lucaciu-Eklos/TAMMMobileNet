using RETIAMM.Contracts.Devices;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using TSM;

namespace RETIAMM.Comm.Dlms.Methods
{
    public abstract class DLMSMethod<T> : DLMSFieldBase<T>
    {
        public DLMSMethod(byte[] obis, int classId, int id, IDevice device, params ModelParam[] modelParams)
            : this(obis, classId, id, device, MicroOperationParam.Unassigned, modelParams)
        {
        }

        public DLMSMethod(byte[] obis, int classId, int id, IDevice device, MicroOperationParam microOpeParam, params ModelParam[] modelParams)
            : base(obis, classId, id, device, microOpeParam, modelParams)
        {
            WriteMode = DeviceFieldWriteMode.Exec;
        }

        public sealed override bool CanRead { get { return true; } }

        public override DLMSReadMode ReadMode { get { return DLMSReadMode.None; } }

        protected override void OnAcquireValue(object value)
        {
        }

        public override T Value { get; protected set; }
    }
}