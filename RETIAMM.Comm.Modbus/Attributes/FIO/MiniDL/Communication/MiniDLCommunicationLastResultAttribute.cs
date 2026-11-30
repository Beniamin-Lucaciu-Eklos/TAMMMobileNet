using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Globalization;
using RETIAMM.Contracts.Devices;

namespace RETIAMM.Comm.Modbus.Attributes.FIO.MiniDL.Communication
{
    public class MiniDLCommunicationLastResultAttribute : ModbusUShortAttribute
    {
        protected static readonly MicroOperationParam SupportedMicroOpeParam = MicroOperationParam.Unassigned;
        protected static readonly ModelParam[] SupportedModelParams = new ModelParam[] { ModelParam.MINIDL };

        public MiniDLCommunicationLastResultAttribute(IDevice device)
            : base(525, ModbusSlaves.Slave6, device, SupportedMicroOpeParam, SupportedModelParams)
        {
        }

        public static DeviceFieldInfo CreateInfo()
        {
            return new DeviceFieldInfo(typeof(MiniDLCommunicationLastResultAttribute), SupportedMicroOpeParam, SupportedModelParams);
        }

        public GsmStatus Status
        {
            get
            {
                return FiotecHelpers.GetGsmStatus(this.Value);
            }
        }
    }
}
