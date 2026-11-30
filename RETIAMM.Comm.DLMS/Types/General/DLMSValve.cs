using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace RETIAMM.Comm.Dlms.Types.General
{
    [Flags]
    public enum DLMSValveConfigurationPGVFlags : ushort
    {
        None = 0x0,
        MustBeClosedWhenCommAbsenceForAConfigurableTime = 0x1,
        MustBeClosedWhenTamperingAttemptsAboveThreshold = 0x2,
        MustBeClosedWhenCriticalBatteryLevel = 0x4,
        MustBeClosedWhenUnauthorizedBatteryChange = 0x8,
        MustBeClosedWhenTooLongBatteryChange = 0x10,
        MustBeClosedWhenMeasuringSystemFault = 0x20,
        CannotBeClosedOnSpecialDays = 0x40,
        PINNeededForOpening = 0x80,
        MandatoryTestOnLossInOpening = 0x100,
        Reserved1 = 0x200,
        Reserved2 = 0x400,
        Reserved3 = 0x800,
        Reserved4 = 0x1000,
        Reserved5 = 0x2000,
        Reserved6 = 0x4000,
        Reserved7 = 0x8000
    }

    public class DLMSValveConfigurationPGV
    {
        public DLMSValveConfigurationPGV()
        {
        }

        public DLMSValveConfigurationPGV(DLMSValveConfigurationPGVFlags content)
        {
            this.Content = content;
        }

        public DLMSValveConfigurationPGVFlags Content { get; set; }

        public bool MustBeClosedWhenCommAbsenceForAConfigurableTime
        {
            get { return this.Content.HasFlag(DLMSValveConfigurationPGVFlags.MustBeClosedWhenCommAbsenceForAConfigurableTime); }
            set { SetContentFlag(DLMSValveConfigurationPGVFlags.MustBeClosedWhenCommAbsenceForAConfigurableTime, value); }
        }

        public bool MustBeClosedWhenTamperingAttemptsAboveThreshold
        {
            get { return this.Content.HasFlag(DLMSValveConfigurationPGVFlags.MustBeClosedWhenTamperingAttemptsAboveThreshold); }
            set { SetContentFlag(DLMSValveConfigurationPGVFlags.MustBeClosedWhenTamperingAttemptsAboveThreshold, value); }
        }

        public bool MustBeClosedWhenCriticalBatteryLevel
        {
            get { return this.Content.HasFlag(DLMSValveConfigurationPGVFlags.MustBeClosedWhenCriticalBatteryLevel); }
            set { SetContentFlag(DLMSValveConfigurationPGVFlags.MustBeClosedWhenCriticalBatteryLevel, value); }
        }

        public bool MustBeClosedWhenUnauthorizedBatteryChange
        {
            get { return this.Content.HasFlag(DLMSValveConfigurationPGVFlags.MustBeClosedWhenUnauthorizedBatteryChange); }
            set { SetContentFlag(DLMSValveConfigurationPGVFlags.MustBeClosedWhenUnauthorizedBatteryChange, value); }
        }

        public bool MustBeClosedWhenTooLongBatteryChange
        {
            get { return this.Content.HasFlag(DLMSValveConfigurationPGVFlags.MustBeClosedWhenTooLongBatteryChange); }
            set { SetContentFlag(DLMSValveConfigurationPGVFlags.MustBeClosedWhenTooLongBatteryChange, value); }
        }

        public bool MustBeClosedWhenMeasuringSystemFault
        {
            get { return this.Content.HasFlag(DLMSValveConfigurationPGVFlags.MustBeClosedWhenMeasuringSystemFault); }
            set { SetContentFlag(DLMSValveConfigurationPGVFlags.MustBeClosedWhenMeasuringSystemFault, value); }
        }

        public bool CannotBeClosedOnSpecialDays
        {
            get { return this.Content.HasFlag(DLMSValveConfigurationPGVFlags.CannotBeClosedOnSpecialDays); }
            set { SetContentFlag(DLMSValveConfigurationPGVFlags.CannotBeClosedOnSpecialDays, value); }
        }

        public bool PINNeededForOpening
        {
            get { return this.Content.HasFlag(DLMSValveConfigurationPGVFlags.PINNeededForOpening); }
            set { SetContentFlag(DLMSValveConfigurationPGVFlags.PINNeededForOpening, value); }
        }

        public bool MandatoryTestOnLossInOpening
        {
            get { return this.Content.HasFlag(DLMSValveConfigurationPGVFlags.MandatoryTestOnLossInOpening); }
            set { SetContentFlag(DLMSValveConfigurationPGVFlags.MandatoryTestOnLossInOpening, value); }
        }

        private void SetContentFlag(DLMSValveConfigurationPGVFlags flag, bool unsetOrSet)
        {
            if (unsetOrSet)
                this.Content |= flag;
            else
                this.Content &= ~flag;
        }
    }

    [Flags]
    public enum DLMSValveClosureCauseFlags : ushort
    {
        ValveClosedDueToCommunicationAbsenceForFewDays = 0x1,
        ValveClosedDueToFewTamperingAttempts = 0x2,
        ValveClosedDueToBatteryLevelBelowDefinedValue = 0x4,
        ValveClosedDueToUnauthorizedBatteryChange = 0x8,
        ValveClosedDueToBatteryChangeTimeExceededMaximumLimit = 0x10,
        ValveClosedDueToMeasuringSystemFault = 0x20,
        ValveClosedDueToRemoteOrLocalCommand = 0x40
    }

    public class DLMSValveClosureCause
    {
        public DLMSValveClosureCause()
        {
        }

        public DLMSValveClosureCause(DLMSValveClosureCauseFlags content)
        {
            this.Content = content;
        }

        public DLMSValveClosureCauseFlags Content { get; set; }

        public bool ValveClosedDueToCommunicationAbsenceForFewDays
        {
            get
            {
                return this.Content.HasFlag(DLMSValveClosureCauseFlags.ValveClosedDueToCommunicationAbsenceForFewDays);
            }
        }

        public bool ValveClosedDueToFewTamperingAttempts
        {
            get
            {
                return this.Content.HasFlag(DLMSValveClosureCauseFlags.ValveClosedDueToFewTamperingAttempts);
            }
        }


        public bool ValveClosedDueToBatteryLevelBelowDefinedValue
        {
            get
            {
                return this.Content.HasFlag(DLMSValveClosureCauseFlags.ValveClosedDueToBatteryLevelBelowDefinedValue);
            }
        }


        public bool ValveClosedDueToUnauthorizedBatteryChange
        {
            get
            {
                return this.Content.HasFlag(DLMSValveClosureCauseFlags.ValveClosedDueToUnauthorizedBatteryChange);
            }
        }


        public bool ValveClosedDueToBatteryChangeTimeExceededMaximumLimit
        {
            get
            {
                return this.Content.HasFlag(DLMSValveClosureCauseFlags.ValveClosedDueToBatteryChangeTimeExceededMaximumLimit);
            }
        }

        public bool ValveClosedDueToMeasuringSystemFault
        {
            get
            {
                return this.Content.HasFlag(DLMSValveClosureCauseFlags.ValveClosedDueToMeasuringSystemFault);
            }
        }

        public bool ValveClosedDueToRemoteOrLocalCommand
        {
            get
            {
                return this.Content.HasFlag(DLMSValveClosureCauseFlags.ValveClosedDueToRemoteOrLocalCommand);
            }
        }
    }
}
