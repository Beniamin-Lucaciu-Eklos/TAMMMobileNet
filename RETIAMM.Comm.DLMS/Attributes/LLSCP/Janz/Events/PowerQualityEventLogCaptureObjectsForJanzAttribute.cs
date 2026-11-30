using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using TSM;
using RETIAMM.Contracts;
using RETIAMM.Comm.Dlms.Types.Readings.Events;
using RETIAMM.Contracts.Devices;
using RETIAMM.Contracts.Devices.Readings;
using RETIAMM.Comm.Dlms.Types.Readings.Janz;

namespace RETIAMM.Comm.Dlms.Attributes.LLSCP.Janz.Events
{
    public class PowerQualityEventLogCaptureObjectsForJanzAttribute : EventLogCaptureObjectsBaseForJanzAttribute
    {
        protected static readonly MicroOperationParam SupportedMicroOpeParam = MicroOperationParam.Unassigned;
        protected static readonly ModelParam[] SupportedModelParams = new ModelParam[] { ModelParam.POWER_FAILURES_EVENT };
        
        public PowerQualityEventLogCaptureObjectsForJanzAttribute(IDevice device)
            : base(new byte[] { 0, 0, 99, 98, 5, 255 }, 7, 2, device, SupportedMicroOpeParam, SupportedModelParams)
        {
            
        }

        public static DeviceFieldInfo CreateInfo()
        {
            return new DeviceFieldInfo(typeof(PowerQualityEventLogCaptureObjectsForJanzAttribute), SupportedMicroOpeParam, SupportedModelParams);
        }

        protected override DLMSEventLogCaptureObjectsBase ParseCaptureObject(object[] rawValue)
        {
            return new DLMSPowerQualityEventLogCaptureObjectsForJanz(rawValue);
        }        

        public override DeviceEventsSearchCriteria Value { get; protected set; }
    }
}
