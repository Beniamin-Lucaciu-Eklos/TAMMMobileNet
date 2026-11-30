using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using RETIAMM.Contracts.Devices;
using RETIAMM.Comm.Modbus.Types.FIO.MiniDL;
using System.Globalization;

namespace RETIAMM.Comm.Modbus.Methods.FIO.MiniDL
{
    public class MiniDLDeviceStatusMethod : MiniDLMasterCommandMethod
    {
        public MiniDLDeviceStatusMethod(IDevice device)
            : base(device)
        {
        }

        public static DeviceFieldInfo CreateInfo()
        {
            return new DeviceFieldInfo(typeof(MiniDLDeviceStatusMethod), SupportedMicroOpeParam, SupportedModelParams);
        }

        public override void SetValue(IDeviceValues valuesForReading, IDeviceValues valuesForWriting)
        {
            if (valuesForWriting.Status.Value == DeviceStatus.Normal)
                SetValue((ushort)MiniDLCommandValues.EnterNormalOperationStatus);

            else if(valuesForWriting.Status.Value == DeviceStatus.Maintenance)
                SetValue((ushort)MiniDLCommandValues.EnterMaintenanceStatus);
        }

        protected override void OnAcknowledgeWriting(IDeviceValues valuesForReading, IDeviceValues valuesForWriting)
        {
            valuesForReading.Status.SetValue(valuesForWriting.Status.Value, valuesForWriting.Status.ValueException);
        }
     }
}
