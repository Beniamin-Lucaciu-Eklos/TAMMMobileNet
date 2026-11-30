using RETIAMM.Contracts.Devices;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace RETIAMM.Common.Devices
{
    public class MiniDLDigitalOutputSettings: IMiniDLDigitalOutputSettings
    {
        public MiniDLDigitalOutputSettings(IDeviceValues parent)
        {
            Mode = new DeviceValue<MiniDLDigitalOutputMode>("MiniDLDigitalOutputMode");
            Prescaler = new DeviceValue<MiniDLDigitalOutputPrescalers>("MiniDLDigitalOutputPrescaler");
            VolumeIdentifier = new DeviceValue<MiniDLDigitalOutputVolumeIdentifier>("MiniDLDigitalOutputVolumeIdentifier");
            CommandState = new DeviceValue<MiniDLDigitalOutputCommandState>("MiniDLDigitalOutputCommandSate");
            CommandLength = new DeviceValue<ushort>("MiniDLDigitalOutputCommandLength");
            CommandPeriod = new DeviceValue<ushort>("MiniDLDigitalOutputCommandPeriod");
            DiagnosticsFlags = new DeviceValue<CurrentDiagnosticsFlags>("MiniDLDigitalOutputCurrentDiagnosticsFlags");
            DiagnosticsFlags.SetValue(new CurrentDiagnosticsFlags());
        }

        public IDeviceValue<MiniDLDigitalOutputMode> Mode { get; protected set; }
        public IDeviceValue<MiniDLDigitalOutputPrescalers> Prescaler { get; protected set; }
        public IDeviceValue<MiniDLDigitalOutputVolumeIdentifier> VolumeIdentifier { get; protected set; }
        public IDeviceValue<MiniDLDigitalOutputCommandState> CommandState { get; protected set; }
        public IDeviceValue<ushort> CommandLength { get; protected set; }
        public IDeviceValue<ushort> CommandPeriod { get; protected set; }
        public IDeviceValue<CurrentDiagnosticsFlags> DiagnosticsFlags { get; protected set; }
    }
}