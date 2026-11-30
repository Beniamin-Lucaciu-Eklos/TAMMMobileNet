using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Linq;
using System.Net;
using System.Windows;
using DBEnum;
using RETIAMM.BL.WorkOrder;
using RETIAMM.Common;
using RETIAMM.Common.Extensions;
using RETIAMM.Common.Observable;
using RETIAMM.CustomUI;
using RETIAMM.MVVM.Helpers;
using RETIAMM.MVVM.Commands;
using RETIAMM.Contracts.Devices;
using RETIAMM.Extensions;
using RETIAMM.Common.Events;
using RETIAMM.Common.IValue;
using RETIAMM.Contracts.WorkOrder;
using RETIAMM.Contracts;
using ContractsResources = RETIAMM.Resources.Contracts.ResourcesHelper;
using RETIAMM.Device.Controls.Communication;
using RETIAMM.Device.Controls.WakeUp;
using RETIAMM.MVVM.ModernUI.Behaviors;
using RETIAMM.Common.WorkOrder;
using RETIAMM.WorkOrder;
using RETIAMM.Device.Controls.Communication.Sim;
using RETIAMM.Common.Devices;
using RETIAMM.Device.ActivityPerformers;
using System.Globalization;

namespace RETIAMM.Device.ViewModels.Meter
{
    public class CommunicationManagementForMeterViewModel : DeviceActivityWriteBaseViewModel
    {
        public CommunicationManagementForMeterViewModel(WorkOrderPerformViewModel parent)
            : base(parent, DeviceActivityCauses.CommunicationManagement, validateAfterUILoaded: false)
        {
        }

        protected override void Initialize()
        {
            base.Initialize();

            HostAddress = new HostAddressViewModel(this, HostAddressArgs.PropertyName, null, null, WorkOrder);

            IsSimOnChip = new RETIAMMValueInfo<bool>(this, "IsSimOnChip");

            SimICCID = new RETIAMMValueInfo<string>(this, "SimICCID");

            SimTelephoneNumber = new RETIAMMValueInfo<string>(this, "SimTelephoneNumber");

            SimPin = new SimPinViewModel(this, PinArgs.PropertyName, WorkOrder, null, false);

            PM1RFMode = new RETIAMMValueInfo<bool>(this, "PM1RFMode");
            PM1RFMode.UpdateToolTipErrorPlacementMode(System.Windows.Controls.Primitives.PlacementMode.Right);

            ModemStatus = new RETIAMMValueInfo<bool>(this, "ModemStatus");
            ModemStatus.UpdateToolTipErrorPlacementMode(System.Windows.Controls.Primitives.PlacementMode.Right);

            WakeUps = new WakeUpsViewModel(this, WakeUpsArgs.PropertyName, WorkOrder);

            WakeUpDurationMinutes = new RETIAMMValueInfo<int?>(this, "WakeUpDurationMinutes");
            WakeUpDurationMinutes.UpdateToolTipErrorPlacementMode(System.Windows.Controls.Primitives.PlacementMode.Right);

            WakeUpDurationMinutesValidator = new IntRangeValidator();

            RandomisationStartInterval = new RETIAMMValueInfo<TimeSpan?>(this, "RandomisationStartInterval");
            RandomisationStartInterval.UpdateToolTipErrorPlacementMode(System.Windows.Controls.Primitives.PlacementMode.Right);

            SACCommunicationEnabled = new RETIAMMValueInfo<bool>(this, "SACCommunicationEnabled");
            SACCommunicationEnabled.UpdateToolTipErrorPlacementMode(System.Windows.Controls.Primitives.PlacementMode.Right);
            SACCommunicationEnabled.ValueChanged += (new EventHandler<EventArgs>(Sac_ValueChanged)).MakeWeak(eh => SACCommunicationEnabled.ValueChanged -= eh);

            APN = new RETIAMMValueInfo<string>(this, "APN");
            Username = new RETIAMMValueInfo<string>(this, "Username");
            Username.ValueChanged += new EventHandler<EventArgs>(Username_ValueChanged).MakeWeak(eh => Username.ValueChanged -= eh);
            PLMN = new RETIAMMValueInfo<string>(this, "PLMN");

            Password = new RETIAMMValueInfo<string>(this, "Password");
            Password.ValueChanged += new EventHandler<EventArgs>(Password_ValueChanged).MakeWeak(eh => Password.ValueChanged -= eh);

            ClientItem1 = new ClientItemViewModel(this, "ClientItem1");
            ClientItem2 = new ClientItemViewModel(this, "ClientItem2");

            PushFrequency1 = new RETIAMMValueInfo<TimeSpan?>(this, "PushFrequency1");
            PushFrequency1.UpdateToolTipErrorPlacementMode(System.Windows.Controls.Primitives.PlacementMode.Right);

            PushFrequency2 = new RETIAMMValueInfo<TimeSpan?>(this, "PushFrequency2");
            PushFrequency2.UpdateToolTipErrorPlacementMode(System.Windows.Controls.Primitives.PlacementMode.Right);

            Channel_1aEntries = BuildChannelDataSource(PhysicalChannels.Channel_1a);
            Channel_1a = new RETIAMMValueInfo<KVChannelPair>(this, "Channel_1a");

            Channel_1bEntries = BuildChannelDataSource(PhysicalChannels.Channel_1b);
            Channel_1b = new RETIAMMValueInfo<KVChannelPair>(this, "Channel_1b");

            Channel_2aEntries = BuildChannelDataSource(PhysicalChannels.Channel_2a);
            Channel_2a = new RETIAMMValueInfo<KVChannelPair>(this, "Channel_2a");

            Channel_2bEntries = BuildChannelDataSource(PhysicalChannels.Channel_2b);
            Channel_2b = new RETIAMMValueInfo<KVChannelPair>(this, "Channel_2b");

            Channel_3aEntries = BuildChannelDataSource(PhysicalChannels.Channel_3a);
            Channel_3a = new RETIAMMValueInfo<KVChannelPair>(this, "Channel_3a");

            Channel_3bEntries = BuildChannelDataSource(PhysicalChannels.Channel_3b);
            Channel_3b = new RETIAMMValueInfo<KVChannelPair>(this, "Channel_3b");

            InternalAddressAndPort = new JanzInternalIpPortReferenceViewModel(this, "InternalAddressAndPort", null, null, WorkOrder);

            SettingsOnClosedValveSchedulerStrategies = new UnitsPushSchedulerStrategiesViewModel(this, "SettingsOnClosedValveSchedulerStrategies", WorkOrder);
            SettingsOnOpenedValveSchedulerStrategies = new UnitsPushSchedulerStrategiesViewModel(this, "SettingsOnOpenedValveSchedulerStrategies", WorkOrder);
            SettingsOnOrphanStateSchedulerStrategies = new UnitsPushSchedulerStrategiesViewModel(this, "SettingsOnOrphanStateSchedulerStrategies", WorkOrder);

            HeaderTitle = ResourcesHelper.FindResourceString("MenuItemCommunicationManagement");
            HeaderIcon = ResourcesHelper.ImageHeaderCommunication;
        }

        private ObservableCollectionEx<KVChannelPair> BuildChannelDataSource(PhysicalChannels channel)
        {
            ObservableCollectionEx<KVChannelPair> dsChannel = new ObservableCollectionEx<KVChannelPair>();

            foreach (PhysicalChannelBaudRates channelBaudRate in DBEnum<PhysicalChannelBaudRates>.GetConstants())
            {
                if (PhysicalChannelInformationPlan.CanChannelHaveBaudRate(channel, channelBaudRate))
                {
                    string description = ContractsResources.GetLocalizedDBDescription(channelBaudRate);
                    dsChannel.Add(new KVChannelPair(channelBaudRate, description));
                }
            }

            return dsChannel;
        }

        protected void BaseSetupValidations()
        {
            base.SetupValidations();

            this.AddValidationForSACCommunicationEnabled(SACCommunicationEnabled, () => WorkOrder);

            this.AddValidationForPM1RFMode(PM1RFMode, () => WorkOrder);

            WakeUps.SetupValidations(this);

            this.AddValidationForWakeUpDurationMinutes(WakeUpDurationMinutes, () => WorkOrder, 1, 240, SACCommunicationEnabled);

            this.AddValidationForRandomisationStartInterval(RandomisationStartInterval, () => WorkOrder);

            this.AddValidationForSimTelephoneNumber(SimTelephoneNumber, () => WorkOrder);

            this.AddValidationForIsSimOnChip(IsSimOnChip, () => WorkOrder);

            this.SimPin.SetupValidations(this);

            this.AddValidationForPPPUsernameAndPassword(() => Username, () => Password, () => WorkOrder, false,
                                                        () => !UIDeviceRules.IsApnUserNameSupported(WorkOrder.Device.Model)
                                                                || !UIDeviceRules.IsApnPasswordSupported(WorkOrder.Device.Model));

            HostAddress.SetupValidations(this);

            this.AddValidationPhysicalChannelInformationPlanForChannel(Channel_1a, PhysicalChannels.Channel_1a,
               WorkOrder.Device.PhysicalChannelInformationPlan, () => UIDeviceRules.IsPhysicalChannelInformationPlanSupported(WorkOrder.Device.Model));

            this.AddValidationPhysicalChannelInformationPlanForChannel(Channel_1b, PhysicalChannels.Channel_1b,
               WorkOrder.Device.PhysicalChannelInformationPlan, () => UIDeviceRules.IsPhysicalChannelInformationPlanSupported(WorkOrder.Device.Model));

            this.AddValidationPhysicalChannelInformationPlanForChannel(Channel_2a, PhysicalChannels.Channel_2a,
               WorkOrder.Device.PhysicalChannelInformationPlan, () => UIDeviceRules.IsPhysicalChannelInformationPlanSupported(WorkOrder.Device.Model));
            this.AddValidationPhysicalChannelInformationPlanForChannel(Channel_2b, PhysicalChannels.Channel_2b,
                       WorkOrder.Device.PhysicalChannelInformationPlan, () => UIDeviceRules.IsPhysicalChannelInformationPlanSupported(WorkOrder.Device.Model));

            this.AddValidationPhysicalChannelInformationPlanForChannel(Channel_3a, PhysicalChannels.Channel_3a,
             WorkOrder.Device.PhysicalChannelInformationPlan, () => UIDeviceRules.IsPhysicalChannelInformationPlanSupported(WorkOrder.Device.Model));
            this.AddValidationPhysicalChannelInformationPlanForChannel(Channel_3b, PhysicalChannels.Channel_3b,
           WorkOrder.Device.PhysicalChannelInformationPlan, () => UIDeviceRules.IsPhysicalChannelInformationPlanSupported(WorkOrder.Device.Model));

            ClientItem1.SetupValidations(this, UIDeviceRules.IsClient1Supported(WorkOrder.Device.Model));
            ClientItem2.SetupValidations(this, UIDeviceRules.IsClient2Supported(WorkOrder.Device.Model));

            this.AddValidationForPushFrequency1(PushFrequency1, () => WorkOrder);
            this.AddValidationForPushFrequency2(PushFrequency2, () => WorkOrder);

            this.AddValidationForModemStatus(ModemStatus, () => WorkOrder);

            InternalAddressAndPort.SetupValidations(this);

            SettingsOnOpenedValveSchedulerStrategies.SetupValidations(this,
                WorkOrder.Device.PushSchedulerSettings1OnOpenedValve,
                WorkOrder.Device.PushSchedulerSettings2OnOpenedValve,
                WorkOrder.Device.PushSchedulerSettings3OnOpenedValve,
                WorkOrder.Device.PushSchedulerSettings4OnOpenedValve,
                WorkOrder.Device.PushSetupRandomisationStartIntervalOnOpenedValve,
                () => UIDeviceRules.IsPushSettingsOnOpenedValveSupported(WorkOrder.Device.Model));

            SettingsOnClosedValveSchedulerStrategies.SetupValidations(this,
                WorkOrder.Device.PushSchedulerSettings1OnClosedValve,
                WorkOrder.Device.PushSchedulerSettings2OnClosedValve,
                WorkOrder.Device.PushSchedulerSettings3OnClosedValve,
                WorkOrder.Device.PushSchedulerSettings4OnClosedValve,
                WorkOrder.Device.PushSetupRandomisationStartIntervalOnClosedValve,
                () => UIDeviceRules.IsPushSettingsOnClosedValveSupported(WorkOrder.Device.Model));           

            SettingsOnOrphanStateSchedulerStrategies.SetupValidations(this,
                WorkOrder.Device.PushSchedulerSettings1OnOrphanState,
                WorkOrder.Device.PushSchedulerSettings2OnOrphanState,
                WorkOrder.Device.PushSchedulerSettings3OnOrphanState,
                WorkOrder.Device.PushSchedulerSettings4OnOrphanState,
                WorkOrder.Device.PushSetupRandomisationStartIntervalOnOrphanState,
                () => UIDeviceRules.IsPushSettingsOnOrphanStateSupported(WorkOrder.Device.Model));
        }

        protected override void SetupValidations()
        {
            BaseSetupValidations();

            this.AddValidationForSimICCID(SimICCID, () => WorkOrder, false);

            this.AddValidationForAPN(APN, () => WorkOrder, true);
        }

        protected override void Bind(Organizer organizer, IOrganizerRows activityDB)
        {
            base.Bind(organizer, activityDB);

            HeaderSubTitle = string.Format("{0}", organizer.IDTLL);

            WakeUps.WorkOrder = WorkOrder;
            WakeUps.AwakeningTime1.SetValue(activityDB.AwakeningTime1.Value);
            WakeUps.AwakeningTime2.SetValue(activityDB.AwakeningTime2.Value);
            WakeUps.AwakeningTime3.SetValue(activityDB.AwakeningTime3.Value);
            WakeUps.AwakeningTime4.SetValue(activityDB.AwakeningTime4.Value);
            WakeUpDurationMinutes.SetValue(WorkOrder.Device.WakeUpDurationMinutes.Value ?? WorkOrder.Device.Model.WakeUpDurationMinutesOrDefault);
            RandomisationStartInterval.SetValue(activityDB.WakeUpRandomInterval.Value);

            WakeUpDurationMinutesValidator.MaxChars = 3;
            WakeUpDurationMinutesValidator.MinValue = 1;
            WakeUpDurationMinutesValidator.MaxValue = 240;

            SACCommunicationEnabled.SetValue(WorkOrder.Device.SACCommunicationEnabled.Value);
            PM1RFMode.SetValue(WorkOrder.Device.PM1NetworkStatus.Value.With(x => x.GetFlag(DLMSPM1NetworkStatusMode.RFMode)));
            ModemStatus.SetValue(WorkOrder.Device.ModemStatus.Value == Contracts.Devices.ModemStatus.On);

            SimICCID.SetValue(activityDB.Iccid.Value);
            SimTelephoneNumber.SetValue(activityDB.SimTelephoneNumber.Value);

            SimPin.WorkOrder = WorkOrder;
            SimPin.SimPinValue.SetValue(activityDB.SimPin.Value.FormatAsUIPin());

            APN.SetValue(activityDB.Apn.Value);
            Username.SetValue(activityDB.ApnUsn.Value);
            Password.SetValue(activityDB.ApnPwd.Value);

            HostAddress.WorkOrder = WorkOrder;
            HostAddress.IPAddress.SetValue(activityDB.SacIp.Value);
            HostAddress.Port.SetValue(activityDB.SacPort.Value);

            PhysicalChannelInformationPlan channelPlan = WorkOrder.Device.PhysicalChannelInformationPlan.Value;
            if (channelPlan != null)
            {
                ValueExceptionBase exValue = WorkOrder.Device.PhysicalChannelInformationPlan.ValueException;

                Channel_1a.SetValue(Channel_1aEntries.FirstOrDefault(x => x.Key == channelPlan.GetChannelBaudRate(PhysicalChannels.Channel_1a)), exValue);
                Channel_1b.SetValue(Channel_1bEntries.FirstOrDefault(x => x.Key == channelPlan.GetChannelBaudRate(PhysicalChannels.Channel_1b)), exValue);
                Channel_2a.SetValue(Channel_2aEntries.FirstOrDefault(x => x.Key == channelPlan.GetChannelBaudRate(PhysicalChannels.Channel_2a)), exValue);
                Channel_2b.SetValue(Channel_2bEntries.FirstOrDefault(x => x.Key == channelPlan.GetChannelBaudRate(PhysicalChannels.Channel_2b)), exValue);
                Channel_3a.SetValue(Channel_3aEntries.FirstOrDefault(x => x.Key == channelPlan.GetChannelBaudRate(PhysicalChannels.Channel_3a)), exValue);
                Channel_3b.SetValue(Channel_3bEntries.FirstOrDefault(x => x.Key == channelPlan.GetChannelBaudRate(PhysicalChannels.Channel_3b)), exValue);
            }

            if (UIDeviceRules.IsWarningStatusNOMNDependentSequenceSupported(Device.Model)
                && Device.Status.Value != DeviceStatus.Normal
                && Device.Status.Value != DeviceStatus.Maintenance
                )
            {
                Parent.ShowActivityWarning(ResourcesHelper.FindResourceString("ActivityWarningOnDeviceStatusNOMN"));
            }

            FillMissingBOValuesWithDeviceValues();

            Validate();
        }

        protected override void FillMissingBOValuesWithDeviceValues()
        {
            base.FillMissingBOValuesWithDeviceValues();

            IDevice device = WorkOrder.Device;

            if (WakeUps.AwakeningTime1.Value == null)
                device.AwakeningTime1.Value.ToggleAssignTo(ts => WakeUps.AwakeningTime1.SetValue(ts));

            if (WakeUps.AwakeningTime2.Value == null)
                device.AwakeningTime2.Value.ToggleAssignTo(ts => WakeUps.AwakeningTime2.SetValue(ts));

            if (WakeUps.AwakeningTime3.Value == null)
                device.AwakeningTime3.Value.ToggleAssignTo(ts => WakeUps.AwakeningTime3.SetValue(ts));

            if (WakeUps.AwakeningTime4.Value == null)
                device.AwakeningTime4.Value.ToggleAssignTo(ts => WakeUps.AwakeningTime4.SetValue(ts));

            if (WakeUpDurationMinutes.Value == null)
                WakeUpDurationMinutes.SetValue(device.WakeUpDurationMinutes.Value);

            if (RandomisationStartInterval.Value == null)
                device.PM1RandomAwakeningTime.Value.ToggleAssignTo(ts => RandomisationStartInterval.SetValue(ts));

            SACCommunicationEnabled.SetValue(device.SACCommunicationEnabled.Value);
            PM1RFMode.SetValue(device.PM1NetworkStatus.Value.With(x => x.GetFlag(DLMSPM1NetworkStatusMode.RFMode)));
            PM1RFMode.SetValue(device.ModemStatus.Value == Contracts.Devices.ModemStatus.On);

            if (PLMN.Value.IsNullOrEmpty())
                PLMN.SetValue(device.PLMN.Value);

            IsSimOnChip.SetValue(WorkOrder.Device.IsSimOnChip.Value);

            if (SimICCID.Value.IsNullOrEmpty())
                SimICCID.SetValue(device.ICCID.Value);

            if (SimTelephoneNumber.Value.IsNullOrEmpty())
                SimTelephoneNumber.SetValue(device.SimTelephoneNumber.Value);

            if (SimPin.SimPinValue.Value.IsNullOrEmpty())
                SimPin.SimPinValue.SetValue(device.SimPin.Value.FormatAsUIPin());

            if (APN.Value.IsNullOrEmpty())
                APN.SetValue(device.Apn.Value);

            if (Username.Value.IsNullOrEmpty())
                Username.SetValue(device.Username.Value);

            if (Password.Value.IsNullOrEmpty())
                Password.SetValue(device.Password.Value);

            if (HostAddress.IPAddress.Value.IsNullOrEmpty())
                HostAddress.IPAddress.SetValue(device.IPAddress.Value);

            if (HostAddress.Port.Value.IsNullOrEmpty())
                HostAddress.Port.SetValue(device.Port.Value);

            ClientItem1.Bind(device.Client1.Value, device.Client1.Value);
            ClientItem2.Bind(device.Client2.Value, device.Client2.Value);

            PushFrequency1.SetValue(device.PushFrequency1.Value.With(x => TimeSpan.FromSeconds(x.Value)));
            PushFrequency2.SetValue(device.PushFrequency2.Value.With(x => TimeSpan.FromSeconds(x.Value)));

            InternalAddressAndPort.WorkOrder = WorkOrder;
            InternalAddressAndPort.IPAddress.SetValue(device.InternalIPAddress.Value);
            InternalAddressAndPort.Port.SetValue(device.InternalPort.Value);

            if (UIDeviceRules.IsPushSettingsOnClosedValveSupported(device.Model))
                SettingsOnClosedValveSchedulerStrategies.Bind(device.PushSchedulerSettings1OnClosedValve,
                    device.PushSchedulerSettings2OnClosedValve,
                    device.PushSchedulerSettings3OnClosedValve,
                    device.PushSchedulerSettings4OnClosedValve,
                    device.PushSetupRandomisationStartIntervalOnClosedValve);

            if (UIDeviceRules.IsPushSettingsOnOpenedValveSupported(device.Model))
                SettingsOnOpenedValveSchedulerStrategies.Bind(device.PushSchedulerSettings1OnOpenedValve,
                    device.PushSchedulerSettings2OnOpenedValve,
                    device.PushSchedulerSettings3OnOpenedValve,
                    device.PushSchedulerSettings4OnOpenedValve,
                    device.PushSetupRandomisationStartIntervalOnOpenedValve);

            if (UIDeviceRules.IsPushSettingsOnOrphanStateSupported(device.Model))
                SettingsOnOrphanStateSchedulerStrategies.Bind(device.PushSchedulerSettings1OnOrphanState,
                    device.PushSchedulerSettings2OnOrphanState,
                    device.PushSchedulerSettings3OnOrphanState,
                    device.PushSchedulerSettings4OnOrphanState,
                    device.PushSetupRandomisationStartIntervalOnOrphanState);
        }

        private void Sac_ValueChanged(object sender, EventArgs e)
        {
            if (!MaskedChanges)
            {
                WakeUps.AwakeningTimeChange.SetValue(!WakeUps.AwakeningTimeChange.Value);
            }
        }

        private void Password_ValueChanged(object sender, EventArgs e)
        {
            if (!MaskedChanges)
            {
                using (MaskChanges())
                {
                    Validate(Username.PropertyName, Username);
                }
            }
        }

        private void Username_ValueChanged(object sender, EventArgs e)
        {
            if (!MaskedChanges)
            {
                using (MaskChanges())
                {
                    Validate(Password.PropertyName, Password);
                }
            }
        }

        protected override void OnImportConfiguration(Organizer organizer, IOrganizerRows activityDB)
        {
            base.OnImportConfiguration(organizer, activityDB);

            if (activityDB.PM1RFMode.IsValid)
                PM1RFMode.SetValue(activityDB.PM1RFMode.Value ?? false);

            WakeUps.WorkOrder = WorkOrder;

            if (activityDB.AwakeningTime1.IsValid)
                WakeUps.AwakeningTime1.SetValue(activityDB.AwakeningTime1.Value);

            if (activityDB.AwakeningTime2.IsValid)
                WakeUps.AwakeningTime2.SetValue(activityDB.AwakeningTime2.Value);

            if (activityDB.AwakeningTime3.IsValid)
                WakeUps.AwakeningTime3.SetValue(activityDB.AwakeningTime3.Value);

            if (activityDB.AwakeningTime4.IsValid)
                WakeUps.AwakeningTime4.SetValue(activityDB.AwakeningTime4.Value);

            if (activityDB.WakeUpDuration.IsValid)
                WakeUpDurationMinutes.SetValue(activityDB.WakeUpDuration.Value);

            if (activityDB.WakeUpRandomInterval.IsValid)
                RandomisationStartInterval.SetValue(activityDB.WakeUpRandomInterval.Value);

            if (activityDB.PLMN.IsValid)
                PLMN.SetValue(activityDB.PLMN.Value);

            if (activityDB.SACCommunicationEnabled.IsValid)
                SACCommunicationEnabled.SetValue(activityDB.SACCommunicationEnabled.Value ?? false);

            if (activityDB.Iccid.IsValid)
                SimICCID.SetValue(activityDB.Iccid.Value);

            if (activityDB.SimTelephoneNumber.IsValid)
                SimTelephoneNumber.SetValue(activityDB.SimTelephoneNumber.Value);

            if (activityDB.IsSimOnChip.IsValid && activityDB.IsSimOnChip.Value.HasValue)
                IsSimOnChip.SetValue(activityDB.IsSimOnChip.Value.Value);

            SimPin.WorkOrder = WorkOrder;
            if (activityDB.SimPin.IsValid)
                SimPin.SimPinValue.SetValue(activityDB.SimPin.Value.FormatAsUIPin());

            if (activityDB.Apn.IsValid)
                APN.SetValue(activityDB.Apn.Value);

            if (activityDB.ApnUsn.IsValid)
                Username.SetValue(activityDB.ApnUsn.Value);

            if (activityDB.ApnPwd.IsValid)
                Password.SetValue(activityDB.ApnPwd.Value);

            HostAddress.WorkOrder = WorkOrder;

            if (activityDB.SacIp.IsValid)
                HostAddress.IPAddress.SetValue(activityDB.SacIp.Value);

            if (activityDB.SacPort.IsValid)
                HostAddress.Port.SetValue(activityDB.SacPort.Value);

            if (activityDB.RemoteClient1.IsValid)
                ClientItem1.Bind(activityDB.RemoteClient1.Value, Device.Client1.Value);

            if (activityDB.RemoteClient2.IsValid)
                ClientItem2.Bind(activityDB.RemoteClient2.Value, Device.Client2.Value);

            if (activityDB.PhysicalChannelInformationPlan.IsValid)
            {
                Channel_1a.SetValue(Channel_1aEntries.FirstOrDefault(x => x.Key == activityDB.PhysicalChannelInformationPlan.Value.GetChannelBaudRate(PhysicalChannels.Channel_1a)));
                Channel_1b.SetValue(Channel_1bEntries.FirstOrDefault(x => x.Key == activityDB.PhysicalChannelInformationPlan.Value.GetChannelBaudRate(PhysicalChannels.Channel_1b)));
                Channel_2a.SetValue(Channel_2aEntries.FirstOrDefault(x => x.Key == activityDB.PhysicalChannelInformationPlan.Value.GetChannelBaudRate(PhysicalChannels.Channel_2a)));
                Channel_2b.SetValue(Channel_2bEntries.FirstOrDefault(x => x.Key == activityDB.PhysicalChannelInformationPlan.Value.GetChannelBaudRate(PhysicalChannels.Channel_2b)));
                Channel_3a.SetValue(Channel_3aEntries.FirstOrDefault(x => x.Key == activityDB.PhysicalChannelInformationPlan.Value.GetChannelBaudRate(PhysicalChannels.Channel_3a)));
                Channel_3b.SetValue(Channel_3bEntries.FirstOrDefault(x => x.Key == activityDB.PhysicalChannelInformationPlan.Value.GetChannelBaudRate(PhysicalChannels.Channel_3b)));
            }

            if (activityDB.PushFrequency1.IsValid)
                PushFrequency1.SetValue(activityDB.PushFrequency1.Value);
            if (activityDB.PushFrequency2.IsValid)
                PushFrequency2.SetValue(activityDB.PushFrequency2.Value);
        }

        private static readonly ValueInfoPropertyChangedEventArgs WakeUpsArgs = ValueInfoPropertyChangedEventArgs.Create<CommunicationManagementForMeterViewModel>(x => x.WakeUps);
        public WakeUpsViewModel WakeUps { get; set; }

        public IntRangeValidator WakeUpDurationMinutesValidator { get; protected set; }

        public RETIAMMValueInfo<int?> WakeUpDurationMinutes { get; protected set; }

        public RETIAMMValueInfo<TimeSpan?> RandomisationStartInterval { get; protected set; }

        public ObservableCollectionEx<KVChannelPair> Channel_1aEntries { get; protected set; }
        public RETIAMMValueInfo<KVChannelPair> Channel_1a { get; protected set; }

        public ObservableCollectionEx<KVChannelPair> Channel_1bEntries { get; protected set; }
        public RETIAMMValueInfo<KVChannelPair> Channel_1b { get; protected set; }

        public ObservableCollectionEx<KVChannelPair> Channel_2aEntries { get; protected set; }
        public RETIAMMValueInfo<KVChannelPair> Channel_2a { get; protected set; }
        public RETIAMMValueInfo<string> PLMN { get; protected set; }

        public ObservableCollectionEx<KVChannelPair> Channel_2bEntries { get; protected set; }
        public RETIAMMValueInfo<KVChannelPair> Channel_2b { get; protected set; }

        public ObservableCollectionEx<KVChannelPair> Channel_3aEntries { get; protected set; }
        public RETIAMMValueInfo<KVChannelPair> Channel_3a { get; protected set; }

        public ObservableCollectionEx<KVChannelPair> Channel_3bEntries { get; protected set; }
        public RETIAMMValueInfo<KVChannelPair> Channel_3b { get; protected set; }

        private PhysicalChannelBaudRates SelectedChannelBaudRate(RETIAMMValueInfo<KVChannelPair> viChannel)
        {
            PhysicalChannelBaudRates baudRate = viChannel.Value != null ? viChannel.Value.Key : PhysicalChannelBaudRates.Disabled;
            return baudRate;
        }

        private static readonly ValueInfoPropertyChangedEventArgs PinArgs = ValueInfoPropertyChangedEventArgs.Create<CommunicationManagementForMeterViewModel>(x => x.SimPin);
        public SimPinViewModel SimPin { get; set; }

        public RETIAMMValueInfo<bool> IsSimOnChip { get; protected set; }

        public RETIAMMValueInfo<string> SimTelephoneNumber { get; protected set; }

        public RETIAMMValueInfo<string> SimICCID { get; protected set; }

        public RETIAMMValueInfo<string> APN { get; protected set; }

        public RETIAMMValueInfo<string> Username { get; protected set; }

        public RETIAMMValueInfo<string> Password { get; protected set; }

        public RETIAMMValueInfo<bool> SACCommunicationEnabled { get; protected set; }

        public RETIAMMValueInfo<bool> PM1RFMode { get; protected set; }

        public RETIAMMValueInfo<bool> ModemStatus { get; protected set; }

        private static readonly ValueInfoPropertyChangedEventArgs HostAddressArgs = ValueInfoPropertyChangedEventArgs.Create<CommunicationManagementForMeterViewModel>(x => x.HostAddress);
        public HostAddressViewModel HostAddress { get; protected set; }

        public ClientItemViewModel ClientItem1 { get; protected set; }
        public ClientItemViewModel ClientItem2 { get; protected set; }

        public RETIAMMValueInfo<TimeSpan?> PushFrequency1 { get; protected set; }
        public RETIAMMValueInfo<TimeSpan?> PushFrequency2 { get; protected set; }

        public JanzInternalIpPortReferenceViewModel InternalAddressAndPort { get; protected set; }

        public UnitsPushSchedulerStrategiesViewModel SettingsOnClosedValveSchedulerStrategies { get; protected set; }
        public UnitsPushSchedulerStrategiesViewModel SettingsOnOpenedValveSchedulerStrategies { get; protected set; }
        public UnitsPushSchedulerStrategiesViewModel SettingsOnOrphanStateSchedulerStrategies { get; protected set; }

        public RelayCommand CommunicationTestCommand { get; protected set; }

        private bool CanExecuteCommunicationTest()
        {
            return true;
        }

        private void ExecuteCommunicationTest()
        {
            try
            {
                var performer = new CommunicationTestActivityPerformer(WorkOrder);
                Proceed(performer);
            }
            catch (Exception ex)
            {
                TULogger.WriteError(ex);
                MessageBoxEx.ShowError(ex);
            }
        }

        public RelayCommand StartAffiliationCommand { get; protected set; }

        private bool CanExecuteAffiliation()
        {
            return WorkOrder.Device.PM1NetworkStatus.Value.With(x => x.GetFlag(DLMSPM1NetworkStatusMode.RFMode));
        }

        private void ExecuteStartAffiliation()
        {
            try
            {
                IDeviceActivity activity = WorkOrder.CreateActivityIfNeeded(DeviceActivityCauses.PM1Affiliation);
                SmartDeviceActivityPerformer performer = new SmartDeviceActivityPerformer(WorkOrder, activity);
                Proceed(performer);
            }
            catch (Exception ex)
            {
                TULogger.WriteError(ex);
                MessageBoxEx.ShowError(ex);
            }
        }

        public RelayCommand PM1PushDataCommand { get; protected set; }

        private bool CanExecutePM1PushData()
        {
            return WorkOrder.Device.PM1NetworkStatus.Value.With(x => x.GetFlag(DLMSPM1NetworkStatusMode.RFMode));
        }

        private void ExecutePM1PushData()
        {
            try
            {
                IDeviceActivity activity = WorkOrder.CreateActivityIfNeeded(DeviceActivityCauses.PushData);
                SmartDeviceActivityPerformer performer = new SmartDeviceActivityPerformer(WorkOrder, activity);
                Proceed(performer);
            }
            catch (Exception ex)
            {
                TULogger.WriteError(ex);
                MessageBoxEx.ShowError(ex);
            }
        }

        protected override void OnDeviceContentChanged()
        {
            try
            {
                Bind();
            }
            catch (Exception ex)
            {
                TULogger.WriteError(ex);
                MessageBoxEx.ShowError(ex);
            }
        }

        public override IDeviceSequence PrepareActivitySequenceForWriting()
        {
            IDeviceSequence sequence = Activity.CreateSequenceIfNeededAndMakeCurrent(SequenceModelParam.SEQUENCE_DEFAULT);
            Activity.ClearSequence(sequence.ID, true);
            return sequence;
        }

        public override void OnSetupActivityForWriting()
        {
            base.OnSetupActivityForWriting();

            IDeviceValues values = Activity.ValuesForWriting;
            IDevice device = WorkOrder.Device;

            values.SACCommunicationEnabled.Value = SACCommunicationEnabled.Value;
            WakeUps.OnSetupActivityForWriting(values);
            values.WakeUpDurationMinutes.Value = WakeUpDurationMinutes.Value;
            values.PM1RandomAwakeningTime.Value = RandomisationStartInterval.Value;

            values.IsSimOnChip.Value = IsSimOnChip.Value;
            values.ICCID.Value = SimICCID.Value;
            values.SimTelephoneNumber.SetValue(SimTelephoneNumber.Value);
            values.SimPin.Value = SimPin.SimPinValue.Value;
            values.Apn.Value = APN.Value;

            values.PLMN.Value = PLMN.Value;

            PhysicalChannelInformationPlan devicePlan = WorkOrder.Device.PhysicalChannelInformationPlan.Value;
            values.PhysicalChannelInformationPlan.SetValue(new PhysicalChannelInformationPlan());
            values.PhysicalChannelInformationPlan.Value.Content = devicePlan != null ? devicePlan.Content : new PhysicalChannelInformationPlanFlags();

            if (values.PhysicalChannelInformationPlan.Value != null)
            {
                Action<PhysicalChannels, KVChannelPair> checkChannel = new Action<PhysicalChannels, KVChannelPair>((channel, kvpChannel) =>
                {
                    PhysicalChannelBaudRates baudRate = kvpChannel != null ? kvpChannel.Key : PhysicalChannelBaudRates.Disabled;
                    values.PhysicalChannelInformationPlan.Value.SetChannelBaudRate(channel, baudRate);
                });

                checkChannel(PhysicalChannels.Channel_1a, Channel_1a.Value);
                checkChannel(PhysicalChannels.Channel_1b, Channel_1b.Value);
                checkChannel(PhysicalChannels.Channel_2a, Channel_2a.Value);
                checkChannel(PhysicalChannels.Channel_2b, Channel_2b.Value);
                checkChannel(PhysicalChannels.Channel_3a, Channel_3a.Value);
                checkChannel(PhysicalChannels.Channel_3b, Channel_3b.Value);
            }

            values.Username.Value = Username.Value;
            values.Password.Value = Password.Value;
            values.IPAddress.Value = HostAddress.IPAddress.Value;
            values.Port.Value = HostAddress.Port.Value;


            var client1 = ClientItem1.GetRemoteClient();
            values.Client1.SetValue(client1);

            var client2 = ClientItem2.GetRemoteClient();
            values.Client2.SetValue(client2);

            values.PushFrequency1.Value = Convert.ToUInt32(PushFrequency1.Value.With(x => x.Value.TotalSeconds), CultureInfo.InvariantCulture);
            values.PushFrequency2.Value = Convert.ToUInt32(PushFrequency2.Value.With(x => x.Value.TotalSeconds), CultureInfo.InvariantCulture);

            UniTSPM1NetworkStatusModeFlags rfMode = new UniTSPM1NetworkStatusModeFlags(DLMSPM1NetworkStatusMode.RFMode, PM1RFMode.Value);
            values.PM1NetworkStatus.SetValue(rfMode);

            ModemStatus modemStatus = ModemStatus.Value ? Contracts.Devices.ModemStatus.On : Contracts.Devices.ModemStatus.Off;
            values.ModemStatus.SetValue(modemStatus);

            values.InternalIPAddress.Value = InternalAddressAndPort.IPAddress.Value;
            values.InternalPort.Value = InternalAddressAndPort.Port.Value;

            if (UIDeviceRules.IsPushSettingsOnOpenedValveSupported(WorkOrder.Device.Model))
            {
                values.PushSchedulerSettings1OnOpenedValve.SetValue(SettingsOnOpenedValveSchedulerStrategies.PushScheduler1ExecutionTime.GetValueIfEnabled());
                values.PushSchedulerSettings2OnOpenedValve.SetValue(SettingsOnOpenedValveSchedulerStrategies.PushScheduler2ExecutionTime.GetValueIfEnabled());
                values.PushSchedulerSettings3OnOpenedValve.SetValue(SettingsOnOpenedValveSchedulerStrategies.PushScheduler3ExecutionTime.GetValueIfEnabled());
                values.PushSchedulerSettings4OnOpenedValve.SetValue(SettingsOnOpenedValveSchedulerStrategies.PushScheduler4ExecutionTime.GetValueIfEnabled());

                values.PushSetupRandomisationStartIntervalOnOpenedValve.Value = SettingsOnOpenedValveSchedulerStrategies.RandomisationStartInterval.Value;
            }

            if (UIDeviceRules.IsPushSettingsOnClosedValveSupported(WorkOrder.Device.Model))
            {
                values.PushSchedulerSettings1OnClosedValve.SetValue(SettingsOnClosedValveSchedulerStrategies.PushScheduler1ExecutionTime.GetValueIfEnabled());
                values.PushSchedulerSettings2OnClosedValve.SetValue(SettingsOnClosedValveSchedulerStrategies.PushScheduler2ExecutionTime.GetValueIfEnabled());
                values.PushSchedulerSettings3OnClosedValve.SetValue(SettingsOnClosedValveSchedulerStrategies.PushScheduler3ExecutionTime.GetValueIfEnabled());
                values.PushSchedulerSettings4OnClosedValve.SetValue(SettingsOnClosedValveSchedulerStrategies.PushScheduler4ExecutionTime.GetValueIfEnabled());

                values.PushSetupRandomisationStartIntervalOnClosedValve.Value = SettingsOnClosedValveSchedulerStrategies.RandomisationStartInterval.Value;
            }

            if (UIDeviceRules.IsPushSettingsOnOrphanStateSupported(WorkOrder.Device.Model))
            {
                values.PushSchedulerSettings1OnOrphanState.SetValue(SettingsOnOrphanStateSchedulerStrategies.PushScheduler1ExecutionTime.GetValueIfEnabled());
                values.PushSchedulerSettings2OnOrphanState.SetValue(SettingsOnOrphanStateSchedulerStrategies.PushScheduler2ExecutionTime.GetValueIfEnabled());
                values.PushSchedulerSettings3OnOrphanState.SetValue(SettingsOnOrphanStateSchedulerStrategies.PushScheduler3ExecutionTime.GetValueIfEnabled());
                values.PushSchedulerSettings4OnOrphanState.SetValue(SettingsOnOrphanStateSchedulerStrategies.PushScheduler4ExecutionTime.GetValueIfEnabled());

                values.PushSetupRandomisationStartIntervalOnOrphanState.Value = SettingsOnOrphanStateSchedulerStrategies.RandomisationStartInterval.Value;
            }
        }

        public override void ReconciliateOrganizer()
        {
            base.ReconciliateOrganizer();

            IOrganizerRows activityDB = Activity.DB;

            activityDB.AwakeningTime1.SetValue(WakeUps.AwakeningTime1.Value);
            activityDB.AwakeningTime2.SetValue(WakeUps.AwakeningTime2.Value);
            activityDB.AwakeningTime3.SetValue(WakeUps.AwakeningTime3.Value);
            activityDB.AwakeningTime4.SetValue(WakeUps.AwakeningTime4.Value);
            activityDB.WakeUpDuration.SetValue(WakeUpDurationMinutes.Value);
            activityDB.WakeUpRandomInterval.SetValue(RandomisationStartInterval.Value);
            activityDB.IsSimOnChip.SetValue(IsSimOnChip.Value);
            activityDB.Iccid.SetValue(SimICCID.Value);
            activityDB.SimTelephoneNumber.SetValue(SimTelephoneNumber.Value);
            activityDB.SimPin.SetValue(SimPin.SimPinValue.Value);
            activityDB.Apn.SetValue(APN.Value);
            activityDB.ApnUsn.SetValue(Username.Value);
            activityDB.ApnPwd.SetValue(Password.Value);
            activityDB.SacIp.SetValue(HostAddress.IPAddress.Value);
            activityDB.SacPort.SetValue(HostAddress.Port.Value);
            activityDB.PushFrequency1.SetValue(PushFrequency1.Value);
            activityDB.PushFrequency2.SetValue(PushFrequency2.Value);
        }

        protected override void CreateCommands()
        {
            base.CreateCommands();

            CommunicationTestCommand = new RelayCommand(() => ExecuteCommunicationTest(), CanExecuteCommunicationTest);
            PM1PushDataCommand = new RelayCommand(() => ExecutePM1PushData(), CanExecutePM1PushData);
            StartAffiliationCommand = new RelayCommand(() => ExecuteStartAffiliation(), CanExecuteAffiliation);
        }
    }
}