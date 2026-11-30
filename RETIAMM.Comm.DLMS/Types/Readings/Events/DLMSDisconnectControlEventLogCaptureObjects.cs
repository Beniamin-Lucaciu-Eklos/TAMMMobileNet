using RETIAMM.Contracts;
using RETIAMM.Contracts.Devices;
using RETIAMM.Contracts.Devices.Readings.Events;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace RETIAMM.Comm.Dlms.Types.Readings.Events
{
    public abstract class DLMSDisconnectControlEventLogCaptureObjects : DLMSEventLogCaptureObjectsBase
    {
        public bool? PreviousValveOutputState { get; protected set; }
        public ValveControlStateValues? PreviousValveControlState { get; protected set; }
        public bool? CurrentValveOutputState { get; protected set; }
        public ValveControlStateValues? CurrentValveControlState { get; protected set; }

        public double? CurrentlyActivePowerThreshold { get; protected set; }
        public UnitMeasures? CurrentlyActivePowerThresholdUnitMeasure { get; protected set; }

        public DLMSDisconnectControlEventLogCaptureObjects(object[] rawValues)
            : base(rawValues)
        {
        }
    }
}
