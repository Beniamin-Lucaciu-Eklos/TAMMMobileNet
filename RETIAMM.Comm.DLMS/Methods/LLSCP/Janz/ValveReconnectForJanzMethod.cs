using RETIAMM.Comm.Dlms.Methods.UniTS.Valve;
using RETIAMM.Contracts.Devices;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using TSM;

namespace RETIAMM.Comm.Dlms.Methods.LLSCP.Janz
{
    public class ValveReconnectForJanzMethod: ValveReconnectForUniTSMethod
    {
        public ValveReconnectForJanzMethod(IDevice device)
            : base(device)
        {
        }

        public static new DeviceFieldInfo CreateInfo()
        {
            return new DeviceFieldInfo(typeof(ValveReconnectForJanzMethod), SupportedMicroOpeParam, SupportedModelParams);
        }        

        protected override void OnAcknowledgeWriting(IDeviceValues valuesForReading, IDeviceValues valuesForWriting)
        {
            valuesForReading.ValveControlState.SetValue(ValveControlStateValues.Connected);
            valuesForReading.ValveOutputState.SetValue(true);
        }
    }
}
