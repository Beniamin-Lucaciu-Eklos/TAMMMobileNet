using RETIAMM.Contracts;
using RETIAMM.Contracts.Devices.Readings.Events;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace RETIAMM.Comm.Dlms.Types.Readings.Events
{
    public abstract class DLMSDemandManagementEventLogCaptureObjects : DLMSEventLogCaptureObjectsBase
    {
        public double? CurrentlyApparentPowerThreshold { get; protected set; }
        public UnitMeasures? CurrentlyApparentPowerThresholdUnitMeasure { get; protected set; }

        public DLMSDemandManagementEventLogCaptureObjects(object[] rawValues)
            : base(rawValues)
        {
            
        }
    }
}
