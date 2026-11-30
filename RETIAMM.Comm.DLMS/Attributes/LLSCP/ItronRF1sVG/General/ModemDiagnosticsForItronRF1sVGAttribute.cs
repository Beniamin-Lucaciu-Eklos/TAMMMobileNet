using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using RETIAMM.Contracts.Devices;
using RETIAMM.Contracts;
using System.Collections;

namespace RETIAMM.Comm.Dlms.Attributes.LLSCP.ItronRF1sVG.General
{
    public class ModemDiagnosticsForItronRF1sVGAttribute : DLMSAttribute<CurrentDiagnosticsFlags>
    {
        protected static readonly MicroOperationParam SupportedMicroOpeParam = MicroOperationParam.CURRENT_DIAGNOSTICS_MODEM_ITRON_RF1sVG;
        protected static readonly ModelParam[] SupportedModelParams = new ModelParam[] { ModelParam.CURRENT_DIAGNOSTICS_MODEM_ITRON_RF1sVG };

        public ModemDiagnosticsForItronRF1sVGAttribute(IDevice device)
            : base(new byte[] { 0, 0, 96, 5, 2, 255 }, 3, 2, device, SupportedMicroOpeParam, SupportedModelParams)
        {
        }

        public static DeviceFieldInfo CreateInfo()
        {
            return new DeviceFieldInfo(typeof(ModemDiagnosticsForItronRF1sVGAttribute), SupportedMicroOpeParam, SupportedModelParams);
        }

        protected override void OnAcquireValue(object value)
        {
            BitArray baValue = (BitArray)value;

            Value = new CurrentDiagnosticsFlags();

            Value.SetFlag(CurrentDiagnosticsValues.BatteryLevelCritical, baValue.Get(0));
            Value.SetFlag(CurrentDiagnosticsValues.NoExternalPower, baValue.Get(1));
            Value.SetFlag(CurrentDiagnosticsValues.SocketOpeningError, baValue.Get(2));
            Value.SetFlag(CurrentDiagnosticsValues.SIMCardLock, baValue.Get(5));
            Value.SetFlag(CurrentDiagnosticsValues.IncorrectPIN, baValue.Get(7));
            Value.SetFlag(CurrentDiagnosticsValues.NetworkNotFound, baValue.Get(14));
            Value.SetFlag(CurrentDiagnosticsValues.ClockSynchronizationFailed, baValue.Get(15));
            Value.SetFlag(CurrentDiagnosticsValues.EventLogComplete, baValue.Get(18));
            Value.SetFlag(CurrentDiagnosticsValues.EventLogEqualOrMoreThan90Percent, baValue.Get(19));
            Value.SetFlag(CurrentDiagnosticsValues.FCFWCRCError, baValue.Get(24));
            Value.SetFlag(CurrentDiagnosticsValues.FCParametersCRCError, baValue.Get(25));
            Value.SetFlag(CurrentDiagnosticsValues.ParamLogFull, baValue.Get(26));
            Value.SetFlag(CurrentDiagnosticsValues.ParamLog90Percent, baValue.Get(27));
            Value.SetFlag(CurrentDiagnosticsValues.DatabaseCorrupt, baValue.Get(28));
            Value.SetFlag(CurrentDiagnosticsValues.GeneralAlarm, baValue.Get(30));
            Value.SetFlag(CurrentDiagnosticsValues.IncorrectRemoteIP, baValue.Get(32));
            Value.SetFlag(CurrentDiagnosticsValues.GSMGPRSRegistrationFailure, baValue.Get(33));
            Value.SetFlag(CurrentDiagnosticsValues.IncorrectRemotePort, baValue.Get(34));
            Value.SetFlag(CurrentDiagnosticsValues.NoRegistration, baValue.Get(35));
            Value.SetFlag(CurrentDiagnosticsValues.OtherSIMCardError, baValue.Get(36));
            Value.SetFlag(CurrentDiagnosticsValues.IncorrectPassword, baValue.Get(40));
            Value.SetFlag(CurrentDiagnosticsValues.CCMBTimeSyncError, baValue.Get(41));
            Value.SetFlag(CurrentDiagnosticsValues.AccessRightsSyncError, baValue.Get(42));
            Value.SetFlag(CurrentDiagnosticsValues.PasswordSyncError, baValue.Get(43));
            Value.SetFlag(CurrentDiagnosticsValues.OtherNetworkFailures, baValue.Get(45));
            Value.SetFlag(CurrentDiagnosticsValues.NetworkNoConnection, baValue.Get(47));
            Value.SetFlag(CurrentDiagnosticsValues.BlinkaAuthenticationFailure, baValue.Get(56));
            Value.SetFlag(CurrentDiagnosticsValues.BlinkaError, baValue.Get(57));
            Value.SetFlag(CurrentDiagnosticsValues.ExternalMemoryError, baValue.Get(61));
            Value.SetFlag(CurrentDiagnosticsValues.SelfCheckWDT, baValue.Get(62));
            Value.SetFlag(CurrentDiagnosticsValues.StackError, baValue.Get(63));
        }

        protected override void OnAcknowledgeReading(IDeviceValues valuesForReading)
        {
            valuesForReading.ModemCurrentDiagnostics.SetValue(Value);
        }

        protected override void InvalidateReading(ValueExceptionBase exInvalidate, IDeviceValues valuesForReading)
        {
            valuesForReading.ModemCurrentDiagnostics.Invalidate(exInvalidate);
        }

        public override CurrentDiagnosticsFlags Value { get; protected set; }
    }
}