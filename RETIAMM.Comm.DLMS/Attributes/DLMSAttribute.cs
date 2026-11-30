using RETIAMM.Contracts.Devices;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using TSM;

namespace RETIAMM.Comm.Dlms.Attributes
{
    public abstract class DLMSAttribute<T> : DLMSFieldBase<T>
    {
        private bool _canRead;
        private DLMSReadMode _readMode;

        public DLMSAttribute(byte[] obis, int classID, int id, IDevice device, params ModelParam[] modelParams)
            : this(obis, classID, id, true, DLMSReadMode.Value, DeviceFieldWriteMode.Program, device, MicroOperationParam.Unassigned, modelParams)
        {
        }

        public DLMSAttribute(byte[] obis, int classID, int id, IDevice device, MicroOperationParam microOpeParam, params ModelParam[] modelParams)
            : this(obis, classID, id, true, DLMSReadMode.Value, DeviceFieldWriteMode.Program, device, microOpeParam, modelParams)
        {
        }

        public DLMSAttribute(byte[] obis, int classID, int id, bool canRead, DLMSReadMode readMode, DeviceFieldWriteMode writeMode, IDevice device, params ModelParam[] modelParams)
            : this(obis, classID, id, canRead, readMode, writeMode, device, MicroOperationParam.Unassigned, modelParams)
        {
        }

        public DLMSAttribute(byte[] obis, int classID, int id, bool canRead, DLMSReadMode readMode, DeviceFieldWriteMode writeMode, IDevice device, MicroOperationParam microOpeParam, params ModelParam[] modelParams)
            : base(obis, classID, id, device, microOpeParam, modelParams)
        {
            _canRead = canRead;
            _readMode = readMode;
            WriteMode = writeMode;
        }

        public override bool CanRead { get { return _canRead; } }

        public override DLMSReadMode ReadMode { get { return _readMode; } }
    }
}