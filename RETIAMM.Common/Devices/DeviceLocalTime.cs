using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using RETIAMM.Common.Events;
using RETIAMM.Contracts.Devices;

namespace RETIAMM.Common.Devices
{
    public class DeviceLocalTime : DeviceValue<DateTime>, IDeviceLocalTime
    {
        private long _systemTicksWhenLocalTimeWasRead;

        public DeviceLocalTime(IDeviceValues parent)
            : base("LocalTime", true)
        {
        }

        protected override void OnValueChanged(object sender, EventArgs e)
        {
            base.OnValueChanged(sender, e);

            _systemTicksWhenLocalTimeWasRead = DateTime.Now.Ticks;
        }

        public DateTime ActualValue
        {
            get
            {
                DateTime dtActual = Value.AddTicks(DateTime.Now.Ticks - _systemTicksWhenLocalTimeWasRead);
                return dtActual;
            }
        }
    }
}
