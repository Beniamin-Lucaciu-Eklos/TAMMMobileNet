using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using SimpleOrm;
using DBEnum;
using RETIAMM.Common.Extensions;
using RETIAMM.Contracts.Attributes;
using BLResources = RETIAMM.Resources.BL.ResourcesHelper;
using RETIAMM.Contracts;
using RETIAMM.Contracts.WorkOrder;
using RETIAMM.Contracts.Devices;
using RETIAMM.Contracts.IValue;
using RETIAMM.Common.IValue;

namespace RETIAMM.BL.WorkOrder
{
    [Serializable()]
    public class OrganizerRows : IOrganizerRows
    {
        public OrganizerRows()
        {
            Initialize();
        }

        private void Initialize()
        {
            TimeZone = new ValueInfo<KnownTimeZoneValues?>(null, "TimeZone");
            AutoDst = new ValueInfo<AutoDSTValues?>(null, "AutoDst");

            StartOfConventionalGasDay = new ValueInfo<TimeSpan?>(null, "StartOfConventionalGasDay");

            AwakeningTime1 = new ValueInfo<TimeSpan?>(null, "AwakeningTime1");
            AwakeningTime2 = new ValueInfo<TimeSpan?>(null, "AwakeningTime2");
            AwakeningTime3 = new ValueInfo<TimeSpan?>(null, "AwakeningTime3");
            AwakeningTime4 = new ValueInfo<TimeSpan?>(null, "AwakeningTime4");
            WakeUpDuration = new ValueInfo<int?>(null, "WakeUpDuration");
            WakeUpRandomInterval = new ValueInfo<TimeSpan?>(null, "WakeUpRandomInterval");

            SimPin = new ValueInfo<string>(null, "SimPin");
            Iccid = new ValueInfo<string>(null, "Iccid");
            SimTelephoneNumber = new ValueInfo<string>(null, "SimTelephoneNumber");
            IsSimOnChip = new ValueInfo<bool?>(null, "IsSimOnChip");

            PLMN = new ValueInfo<string>(null, "PLMN");

            PMInstMode = new ValueInfo<string>(null, "PMInstMode");
            Apn = new ValueInfo<string>(null, "Apn");
            ApnUsn = new ValueInfo<string>(null, "ApnUsn");
            ApnPwd = new ValueInfo<string>(null, "ApnPwd");

            SacIp = new ValueInfo<string>(null, "SacIp");
            SacPort = new ValueInfo<string>(null, "SacPort");

            ValveEnablePin = new ValueInfo<string>(null, "ValveEnablePin");

            RemoteClient1 = new ValueInfo<RemoteClient>(null, "RemoteClient1");
            RemoteClient2 = new ValueInfo<RemoteClient>(null, "RemoteClient2");
            RemoteClient3 = new ValueInfo<RemoteClient>(null, "RemoteClient3");
            RemoteClient4 = new ValueInfo<RemoteClient>(null, "RemoteClient4");

            PhysicalChannelInformationPlan = new ValueInfo<PhysicalChannelInformationPlan>(null, "PhysicalChannelInformationPlan");

            PM1RFMode = new ValueInfo<bool?>(null, "PM1RFMode");
            FileName = new ValueInfo<string>(null, "FileName");
            SACCommunicationEnabled = new ValueInfo<bool?>(null, "SACCommunicationEnabled");

            ValveMustBeClosedWhenCommAbsenceForAConfigurableTime = new ValueInfo<bool?>(null, "ValveMustBeClosedWhenCommAbsenceForAConfigurableTime");
            ValveNumberOfDaysWithoutCommsThreshold = new ValueInfo<ushort?>(null, "ValveNumberOfDaysWithoutCommsThreshold");
            ValveMustBeClosedWhenTamperingAttemptsAboveThreshold = new ValueInfo<bool?>(null, "ValveMustBeClosedWhenTamperingAttemptsAboveThreshold");
            ValveMustBeClosedWhenCriticalBatteryLevel = new ValueInfo<bool?>(null, "ValveMustBeClosedWhenCriticalBatteryLevel");
            ValveMustBeClosedWhenUnauthorizedBatteryChange = new ValueInfo<bool?>(null, "ValveMustBeClosedWhenUnauthorizedBatteryChange");
            ValveMustBeClosedWhenTooLongBatteryChange = new ValueInfo<bool?>(null, "ValveMustBeClosedWhenTooLongBatteryChange");
            ValveMustBeClosedWhenMeasuringSystemFault = new ValueInfo<bool?>(null, "ValveMustBeClosedWhenMeasuringSystemFault");
            ValveCannotBeClosedOnSpecialDays = new ValueInfo<bool?>(null, "ValveCannotBeClosedOnSpecialDays");
            ValvePINNeededForOpening = new ValueInfo<bool?>(null, "ValvePINNeededForOpening");
            ValveMandatoryTestOnLossInOpening = new ValueInfo<bool?>(null, "ValveMandatoryTestOnLossInOpening");

            LeakageTestDuration = new ValueInfo<ushort?>(null, "LeakageTestDuration");
            LeakageGasFlow = new ValueInfo<ushort?>(null, "LeakageGasFlow");

            FirmwareKDL = new ValueInfo<string>(null, "FirmwareKDL");
            FirmwareHashTag = new ValueInfo<string>(null, "FirmwareHashTag");
            KeyC = new ValueInfo<string>(null, "KeyC");

            PushFrequency1 = new ValueInfo<TimeSpan?>(null, "PushFrequency1");
            PushFrequency2 = new ValueInfo<TimeSpan?>(null, "PushFrequency2");
        }

        [IdentityColumn()]
        [Load(true)]
        public long IDT { set; get; }

        [Load(true)]
        public long KID { set; get; }

        [Load(true)]
        public string IDN { get; set; }

        public string CAUDescription { get { return BLResources.GetLocalizedDBDescription(CAU); } }

        [Load(true)]
        public DeviceActivityCauses CAU { set; get; }

        [Load(true)]
        protected string PMINSTMODE
        {
            get { return PMInstMode.Value; }
            set { PMInstMode.SetValue(value); }
        }

        public IValueInfo<string> PMInstMode { get; private set; }

        [Load(true)]
        [StringDate(12)]
        public DateTime? SDATE { set; get; }

        [Load(true)]
        [StringDate(12)]
        public DateTime? EDATE { set; get; }

        [Load(true)]
        public string CESI { set; get; }

        [Load(true)]
        public ActivityOutcome? EsitoID { get; set; }

        [Load(true)]
        [MaxLength(255)]
        public string Note { set; get; }

        [Load(true)]
        public string KPR { set; get; }

        [Load(true)]
        protected KnownTimeZoneValues? TZONE
        {
            get { return TimeZone.Value; }
            set { TimeZone.SetValue(value); }
        }

        public IValueInfo<KnownTimeZoneValues?> TimeZone { get; private set; }

        [Load(true)]
        protected AutoDSTValues? AUTODST
        {
            get { return AutoDst.Value; }
            set { AutoDst.SetValue(value); }
        }

        public IValueInfo<AutoDSTValues?> AutoDst { get; private set; }

        [Load(true)]
        protected string GHOD
        {
            get { return StartOfConventionalGasDay.Value.PackTimeHHmm(); }
            set { StartOfConventionalGasDay.SetValue(value.UnPackTimeHHmm()); }
        }

        [MaxLength(4)]
        public IValueInfo<TimeSpan?> StartOfConventionalGasDay { get; private set; }

        [Load(true)]
        [MaxLength(4)]
        protected string WUTT
        {
            get { return AwakeningTime1.Value.PackTimeHHmm(); }
            set { AwakeningTime1.SetValue(value.UnPackTimeHHmm()); }
        }

        public IValueInfo<TimeSpan?> AwakeningTime1 { get; private set; }

        [Load(true)]
        [MaxLength(4)]
        protected string WUTT2
        {
            get { return AwakeningTime2.Value.PackTimeHHmm(); }
            set { AwakeningTime2.SetValue(value.UnPackTimeHHmm()); }
        }

        public IValueInfo<TimeSpan?> AwakeningTime2 { get; private set; }

        [Load(true)]
        [MaxLength(4)]
        protected string WUTT3
        {
            get { return AwakeningTime3.Value.PackTimeHHmm(); }
            set { AwakeningTime3.SetValue(value.UnPackTimeHHmm()); }
        }

        public IValueInfo<TimeSpan?> AwakeningTime3 { get; private set; }

        [Load(true)]
        [MaxLength(4)]
        protected string WUTT4
        {
            get { return AwakeningTime4.Value.PackTimeHHmm(); }
            set { AwakeningTime4.SetValue(value.UnPackTimeHHmm()); }
        }

        public IValueInfo<TimeSpan?> AwakeningTime4 { get; private set; }

        public IValueInfo<int?> WakeUpDuration { get; private set; }

        [Load(true)]
        [MaxLength(4)]
        protected string WUTTRI
        {
            get { return WakeUpRandomInterval.Value.PackTimeHHmm(); }
            set { WakeUpRandomInterval.SetValue(value.UnPackTimeHHmm()); }
        }

        public IValueInfo<TimeSpan?> WakeUpRandomInterval { get; private set; }

        [Load(true)]
        protected string PIN
        {
            get { return SimPin.Value; }
            set { SimPin.SetValue(value); }
        }

        public IValueInfo<bool?> IsSimOnChip { get; private set; }

        [MaxLength(4)]
        public IValueInfo<string> SimPin { get; private set; }

        [MaxLength(20)]
        public IValueInfo<string> Iccid { get; private set; }

        public IValueInfo<string> SimTelephoneNumber { get; private set; }

        [MaxLength(6)]
        public IValueInfo<string> PLMN { get; private set; }

        [Load(true)]
        protected string APN
        {
            get { return Apn.Value; }
            set { Apn.SetValue(value); }
        }

        [MaxLength(100)]
        public IValueInfo<string> Apn { get; private set; }

        [Load(true)]
        protected string APNUSN
        {
            get { return ApnUsn.Value; }
            set { ApnUsn.SetValue(value); }
        }

        [MaxLength(100)]
        public IValueInfo<string> ApnUsn { get; private set; }

        [Load(true)]
        protected string APNPWD
        {
            get { return ApnPwd.Value; }
            set { ApnPwd.SetValue(value); }
        }

        [MaxLength(100)]
        public IValueInfo<string> ApnPwd { get; private set; }

        [Load(true)]
        protected string SACIP
        {
            get { return SacIp.Value; }
            set { SacIp.SetValue(value); }
        }

        [MaxLength(15)]
        public IValueInfo<string> SacIp { get; private set; }

        [Load(true)]
        protected string SACPORT
        {
            get { return SacPort.Value; }
            set { SacPort.SetValue(value); }
        }

        [MaxLength(10)]
        public IValueInfo<string> SacPort { get; private set; }

        public IValueInfo<RemoteClient> RemoteClient1 { get; set; }
        public IValueInfo<RemoteClient> RemoteClient2 { get; set; }
        public IValueInfo<RemoteClient> RemoteClient3 { get; set; }
        public IValueInfo<RemoteClient> RemoteClient4 { get; set; }

        public IValueInfo<PhysicalChannelInformationPlan> PhysicalChannelInformationPlan { get; private set; }

        public IValueInfo<bool?> PM1RFMode { get; private set; }

        [Column("FLN")]
        protected string FLN
        {
            get { return FileName.Value; }
            set { FileName.SetValue(value); }
        }

        public IValueInfo<string> FileName { get; private set; }

        [Load(true)]
        public string VF { get; set; }

        [Load(true)]
        public string PREPR { get; set; }

        public IValueInfo<bool?> SACCommunicationEnabled { get; private set; }

        public IValueInfo<bool?> ValveMustBeClosedWhenCommAbsenceForAConfigurableTime { get; set; }

        public IValueInfo<ushort?> ValveNumberOfDaysWithoutCommsThreshold { get; private set; }

        public IValueInfo<bool?> ValveMustBeClosedWhenTamperingAttemptsAboveThreshold { get; private set; }

        public IValueInfo<bool?> ValveMustBeClosedWhenCriticalBatteryLevel { get; private set; }

        public IValueInfo<bool?> ValveMustBeClosedWhenUnauthorizedBatteryChange { get; private set; }

        public IValueInfo<bool?> ValveMustBeClosedWhenTooLongBatteryChange { get; private set; }

        public IValueInfo<bool?> ValveMustBeClosedWhenMeasuringSystemFault { get; private set; }

        public IValueInfo<bool?> ValveCannotBeClosedOnSpecialDays { get; private set; }

        public IValueInfo<bool?> ValvePINNeededForOpening { get; private set; }

        public IValueInfo<string> ValveEnablePin { get; private set; }

        public IValueInfo<bool?> ValveMandatoryTestOnLossInOpening { get; private set; }

        public bool? ValveOutputState { get; set; }

        public IValueInfo<ushort?> LeakageTestDuration { get; private set; }

        public IValueInfo<ushort?> LeakageGasFlow { get; private set; }

        public IValueInfo<string> FirmwareKDL { get; private set; }

        public IValueInfo<string> FirmwareHashTag { get; private set; }

        public IValueInfo<string> KeyC { get; private set; }

        public IValueInfo<TimeSpan?> PushFrequency1 { get; private set; }
        public IValueInfo<TimeSpan?> PushFrequency2 { get; private set; }

        public enum DSTValues
        {
            [DBValue("0")]
            OraSolare,
            [DBValue("1")]
            OraLegale
        }

        public IOrganizerRows GetValuesFrom(IOrganizerRows other)
        {
            if (other != null)
            {
                IDT = other.IDT;
                KID = other.KID;
                IDN = other.IDN;
                CAU = other.CAU;
                PMInstMode.GetValuesFrom(other.PMInstMode);
                SDATE = other.SDATE;
                EDATE = other.EDATE;
                CESI = other.CESI;
                EsitoID = other.EsitoID;
                Note = other.Note;
                KPR = other.KPR;
                TimeZone.GetValuesFrom(other.TimeZone);
                AutoDst.GetValuesFrom(other.AutoDst);
                StartOfConventionalGasDay.GetValuesFrom(other.StartOfConventionalGasDay);
                AwakeningTime1.GetValuesFrom(other.AwakeningTime1);
                AwakeningTime2.GetValuesFrom(other.AwakeningTime2);
                AwakeningTime3.GetValuesFrom(other.AwakeningTime3);
                AwakeningTime4.GetValuesFrom(other.AwakeningTime4);
                WakeUpDuration.GetValuesFrom(other.WakeUpDuration);
                WakeUpRandomInterval.GetValuesFrom(other.WakeUpRandomInterval);
                SimPin.GetValuesFrom(other.SimPin);
                Iccid.GetValuesFrom(other.Iccid);
                SimTelephoneNumber.GetValuesFrom(other.SimTelephoneNumber);
                Apn.GetValuesFrom(other.Apn);
                ApnUsn.GetValuesFrom(other.ApnUsn);
                ApnPwd.GetValuesFrom(other.ApnPwd);
                SacIp.GetValuesFrom(other.SacIp);
                SacPort.GetValuesFrom(other.SacPort);
                RemoteClient1.GetValuesFrom(other.RemoteClient1);
                RemoteClient2.GetValuesFrom(other.RemoteClient2);
                RemoteClient3.GetValuesFrom(other.RemoteClient3);
                RemoteClient4.GetValuesFrom(other.RemoteClient4);
                PhysicalChannelInformationPlan.GetValuesFrom(other.PhysicalChannelInformationPlan);
                PM1RFMode = other.PM1RFMode;
                FileName.GetValuesFrom(other.FileName);
                VF = other.VF;
                PREPR = other.PREPR;
                SACCommunicationEnabled.GetValuesFrom(other.SACCommunicationEnabled);
                ValveMustBeClosedWhenCommAbsenceForAConfigurableTime.GetValuesFrom(other.ValveMustBeClosedWhenCommAbsenceForAConfigurableTime);
                ValveNumberOfDaysWithoutCommsThreshold.GetValuesFrom(other.ValveNumberOfDaysWithoutCommsThreshold);
                ValveMustBeClosedWhenTamperingAttemptsAboveThreshold.GetValuesFrom(other.ValveMustBeClosedWhenTamperingAttemptsAboveThreshold);
                ValveMustBeClosedWhenCriticalBatteryLevel.GetValuesFrom(other.ValveMustBeClosedWhenCriticalBatteryLevel);
                ValveMustBeClosedWhenUnauthorizedBatteryChange.GetValuesFrom(other.ValveMustBeClosedWhenUnauthorizedBatteryChange);
                ValveMustBeClosedWhenTooLongBatteryChange.GetValuesFrom(other.ValveMustBeClosedWhenTooLongBatteryChange);
                ValveMustBeClosedWhenMeasuringSystemFault.GetValuesFrom(other.ValveMustBeClosedWhenMeasuringSystemFault);
                ValveCannotBeClosedOnSpecialDays.GetValuesFrom(other.ValveCannotBeClosedOnSpecialDays);
                ValvePINNeededForOpening.GetValuesFrom(other.ValvePINNeededForOpening);
                ValveEnablePin.GetValuesFrom(other.ValveEnablePin);
                ValveMandatoryTestOnLossInOpening.GetValuesFrom(other.ValveMandatoryTestOnLossInOpening);
                ValveOutputState = other.ValveOutputState;
                LeakageTestDuration.GetValuesFrom(other.LeakageTestDuration);
                LeakageGasFlow.GetValuesFrom(other.LeakageGasFlow);
                FirmwareKDL.GetValuesFrom(other.FirmwareKDL);
                FirmwareHashTag.GetValuesFrom(other.FirmwareHashTag);
                KeyC.GetValuesFrom(other.KeyC);
                PushFrequency1.GetValuesFrom(other.PushFrequency1);
                PushFrequency2.GetValuesFrom(other.PushFrequency2);
            }

            return this;
        }

        public OrganizerRows ShallowCopy()
        {
            OrganizerRows shallowCopy = (OrganizerRows)this.MemberwiseClone();
            return shallowCopy;
        }

        IOrganizerRows IOrganizerRows.ShallowCopy()
        {
            return this.ShallowCopy();
        }
    }
}