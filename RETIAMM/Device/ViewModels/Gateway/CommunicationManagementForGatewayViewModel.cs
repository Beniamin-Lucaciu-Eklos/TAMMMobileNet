using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Linq;
using System.Net;
using System.Windows;
using System.Windows.Threading;
using DBEnum;
using RETIAMM.BL.Devices;
using RETIAMM.BL.Import;
using RETIAMM.BL.WorkOrder;
using RETIAMM.Commands;
using RETIAMM.Common;
using RETIAMM.Common.Extensions;
using RETIAMM.Common.Observable;
using RETIAMM.CustomUI;
using RETIAMM.MVVM.Helpers;
using RETIAMM.MVVM.Commands;
using RETIAMM.MVVM.Menu;
using RETIAMM.Contracts.Devices;
using RETIAMM.Contracts.Apm;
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

namespace RETIAMM.Device.ViewModels.Gateway
{
    public class CommunicationManagementForGatewayViewModel : DeviceActivityWriteBaseViewModel
    {
        public CommunicationManagementForGatewayViewModel(WorkOrderPerformViewModel parent)
            : base(parent, DeviceActivityCauses.CommunicationManagement, validateAfterUILoaded: false)
        {
        }

        protected override void Initialize()
        {
            base.Initialize();

            HostAddress = new HostAddressViewModel(this, HostAddressArgs.PropertyName, null, null, WorkOrder);
            SimPin = new SimPinViewModel(this, PinArgs.PropertyName, WorkOrder, null, false);

            SACCommunicationEnabled = new RETIAMMValueInfo<bool>(this, "SACCommunicationEnabled");
            SACCommunicationEnabled.UpdateToolTipErrorPlacementMode(System.Windows.Controls.Primitives.PlacementMode.Right);
            SACCommunicationEnabled.ValueChanged += (new EventHandler<EventArgs>(AwakeningTime_ValueChanged)).MakeWeak(eh => SACCommunicationEnabled.ValueChanged -= eh);

            WakeUps = new WakeUpsViewModel(this, WakeUpsArgs.PropertyName, WorkOrder);

            WakeUpDurationMinutes = new RETIAMMValueInfo<int?>(this, "WakeUpDurationMinutes");
            WakeUpDurationMinutes.UpdateToolTipErrorPlacementMode(System.Windows.Controls.Primitives.PlacementMode.Right);

            WakeUpDurationMinutesValidator = new IntRangeValidator();

            APN = new RETIAMMValueInfo<string>(this, "APN");
            Username = new RETIAMMValueInfo<string>(this, "Username");
            Username.ValueChanged += new EventHandler<EventArgs>(Username_ValueChanged).MakeWeak(eh => Username.ValueChanged -= eh);
            Password = new RETIAMMValueInfo<string>(this, "Password");
            Password.ValueChanged += new EventHandler<EventArgs>(Password_ValueChanged).MakeWeak(eh => Password.ValueChanged -= eh);

            Channel_1aEntries = BuildChannelDataSource(PhysicalChannels.Channel_1a);
            Channel_1a = new RETIAMMValueInfo<KVChannelPair>(this, "Channel_1a");
            Channel2_1a = new RETIAMMValueInfo<KVChannelPair>(this, "Channel2_1a");
            Channel3_1a = new RETIAMMValueInfo<KVChannelPair>(this, "Channel3_1a");
            Channel4_1a = new RETIAMMValueInfo<KVChannelPair>(this, "Channel4_1a");
            Channel5_1a = new RETIAMMValueInfo<KVChannelPair>(this, "Channel5_1a");
            Channel6_1a = new RETIAMMValueInfo<KVChannelPair>(this, "Channel6_1a");

            Channel_1bEntries = BuildChannelDataSource(PhysicalChannels.Channel_1b);
            Channel_1b = new RETIAMMValueInfo<KVChannelPair>(this, "Channel_1b");
            Channel2_1b = new RETIAMMValueInfo<KVChannelPair>(this, "Channel2_1b");
            Channel3_1b = new RETIAMMValueInfo<KVChannelPair>(this, "Channel3_1b");
            Channel4_1b = new RETIAMMValueInfo<KVChannelPair>(this, "Channel4_1b");
            Channel5_1b = new RETIAMMValueInfo<KVChannelPair>(this, "Channel5_1b");
            Channel6_1b = new RETIAMMValueInfo<KVChannelPair>(this, "Channel6_1b");

            Channel_2aEntries = BuildChannelDataSource(PhysicalChannels.Channel_2a);
            Channel_2a = new RETIAMMValueInfo<KVChannelPair>(this, "Channel_2a");
            Channel2_2a = new RETIAMMValueInfo<KVChannelPair>(this, "Channel2_2a");
            Channel3_2a = new RETIAMMValueInfo<KVChannelPair>(this, "Channel3_2a");
            Channel4_2a = new RETIAMMValueInfo<KVChannelPair>(this, "Channel4_2a");
            Channel5_2a = new RETIAMMValueInfo<KVChannelPair>(this, "Channel5_2a");
            Channel6_2a = new RETIAMMValueInfo<KVChannelPair>(this, "Channel6_2a");

            Channel_2bEntries = BuildChannelDataSource(PhysicalChannels.Channel_2b);
            Channel_2b = new RETIAMMValueInfo<KVChannelPair>(this, "Channel_2b");
            Channel2_2b = new RETIAMMValueInfo<KVChannelPair>(this, "Channel2_2b");
            Channel3_2b = new RETIAMMValueInfo<KVChannelPair>(this, "Channel3_2b");
            Channel4_2b = new RETIAMMValueInfo<KVChannelPair>(this, "Channel4_2b");
            Channel5_2b = new RETIAMMValueInfo<KVChannelPair>(this, "Channel5_2b");
            Channel6_2b = new RETIAMMValueInfo<KVChannelPair>(this, "Channel6_2b");

            Channel_3aEntries = BuildChannelDataSource(PhysicalChannels.Channel_3a);
            Channel_3a = new RETIAMMValueInfo<KVChannelPair>(this, "Channel_3a");
            Channel2_3a = new RETIAMMValueInfo<KVChannelPair>(this, "Channel2_3a");
            Channel3_3a = new RETIAMMValueInfo<KVChannelPair>(this, "Channel3_3a");
            Channel4_3a = new RETIAMMValueInfo<KVChannelPair>(this, "Channel4_3a");
            Channel5_3a = new RETIAMMValueInfo<KVChannelPair>(this, "Channel5_3a");
            Channel6_3a = new RETIAMMValueInfo<KVChannelPair>(this, "Channel6_3a");

            Channel_3bEntries = BuildChannelDataSource(PhysicalChannels.Channel_3b);
            Channel_3b = new RETIAMMValueInfo<KVChannelPair>(this, "Channel_3b");
            Channel2_3b = new RETIAMMValueInfo<KVChannelPair>(this, "Channel2_3b");
            Channel3_3b = new RETIAMMValueInfo<KVChannelPair>(this, "Channel3_3b");
            Channel4_3b = new RETIAMMValueInfo<KVChannelPair>(this, "Channel4_3b");
            Channel5_3b = new RETIAMMValueInfo<KVChannelPair>(this, "Channel5_3b");
            Channel6_3b = new RETIAMMValueInfo<KVChannelPair>(this, "Channel6_3b");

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

        protected override void SetupValidations()
        {
            base.SetupValidations();

            this.AddValidationForSACCommunicationEnabled(SACCommunicationEnabled, () => WorkOrder);

            WakeUps.SetupValidations(this);

            WakeUpDurationMinutesValidator.MaxChars = 3;
            WakeUpDurationMinutesValidator.MinValue = 1;
            WakeUpDurationMinutesValidator.MaxValue = 240;

            this.AddValidationForWakeUpDurationMinutes(WakeUpDurationMinutes, () => WorkOrder,
                WakeUpDurationMinutesValidator.MinValue, WakeUpDurationMinutesValidator.MaxValue, SACCommunicationEnabled);

            SimPin.SetupValidations(this);

            this.AddValidationForAPN(APN, () => WorkOrder, false);

            this.AddValidationForPPPUsernameAndPassword(() => Username, () => Password, () => WorkOrder, false,
                                                        () => !UIDeviceRules.IsApnUserNameSupported(WorkOrder.Device.Model)
                                                                || !UIDeviceRules.IsApnPasswordSupported(WorkOrder.Device.Model));

            HostAddress.SetupValidations(this);

            this.AddValidationPhysicalChannelInformationPlanForChannel(Channel_1a, PhysicalChannels.Channel_1a,
                WorkOrder.Device.PhysicalChannelInformationPlan, () => UIDeviceRules.IsPhysicalChannelInformationPlanSupported(WorkOrder.Device.Model));

            this.AddValidationPhysicalChannelInformationPlanForChannel(Channel2_1a, PhysicalChannels.Channel_1a,
                WorkOrder.Device.PhysicalChannelInformationPlan, () => UIDeviceRules.IsPhysicalChannelInformationPlan2Supported(WorkOrder.Device.Model));

            this.AddValidationPhysicalChannelInformationPlanForChannel(Channel3_1a, PhysicalChannels.Channel_1a,
                WorkOrder.Device.PhysicalChannelInformationPlan, () => UIDeviceRules.IsPhysicalChannelInformationPlan3Supported(WorkOrder.Device.Model));

            this.AddValidationPhysicalChannelInformationPlanForChannel(Channel4_1a, PhysicalChannels.Channel_1a,
                WorkOrder.Device.PhysicalChannelInformationPlan, () => UIDeviceRules.IsPhysicalChannelInformationPlan4Supported(WorkOrder.Device.Model));

            this.AddValidationPhysicalChannelInformationPlanForChannel(Channel5_1a, PhysicalChannels.Channel_1a,
                WorkOrder.Device.PhysicalChannelInformationPlan, () => UIDeviceRules.IsPhysicalChannelInformationPlan5Supported(WorkOrder.Device.Model));

            this.AddValidationPhysicalChannelInformationPlanForChannel(Channel6_1a, PhysicalChannels.Channel_1a,
                WorkOrder.Device.PhysicalChannelInformationPlan, () => UIDeviceRules.IsPhysicalChannelInformationPlan6Supported(WorkOrder.Device.Model));

            this.AddValidationPhysicalChannelInformationPlanForChannel(Channel_1b, PhysicalChannels.Channel_1b,
                WorkOrder.Device.PhysicalChannelInformationPlan, () => UIDeviceRules.IsPhysicalChannelInformationPlanSupported(WorkOrder.Device.Model));

            this.AddValidationPhysicalChannelInformationPlanForChannel(Channel2_1b, PhysicalChannels.Channel_1b,
                WorkOrder.Device.PhysicalChannelInformationPlan, () => UIDeviceRules.IsPhysicalChannelInformationPlan2Supported(WorkOrder.Device.Model));

            this.AddValidationPhysicalChannelInformationPlanForChannel(Channel3_1b, PhysicalChannels.Channel_1b,
               WorkOrder.Device.PhysicalChannelInformationPlan, () => UIDeviceRules.IsPhysicalChannelInformationPlan3Supported(WorkOrder.Device.Model));

            this.AddValidationPhysicalChannelInformationPlanForChannel(Channel4_1b, PhysicalChannels.Channel_1b,
                WorkOrder.Device.PhysicalChannelInformationPlan, () => UIDeviceRules.IsPhysicalChannelInformationPlan4Supported(WorkOrder.Device.Model));

            this.AddValidationPhysicalChannelInformationPlanForChannel(Channel5_1b, PhysicalChannels.Channel_1b,
                WorkOrder.Device.PhysicalChannelInformationPlan, () => UIDeviceRules.IsPhysicalChannelInformationPlan5Supported(WorkOrder.Device.Model));

            this.AddValidationPhysicalChannelInformationPlanForChannel(Channel6_1b, PhysicalChannels.Channel_1b,
                WorkOrder.Device.PhysicalChannelInformationPlan, () => UIDeviceRules.IsPhysicalChannelInformationPlan6Supported(WorkOrder.Device.Model));
                        
            this.AddValidationPhysicalChannelInformationPlanForChannel(Channel_2a, PhysicalChannels.Channel_2a,
                WorkOrder.Device.PhysicalChannelInformationPlan, () => UIDeviceRules.IsPhysicalChannelInformationPlanSupported(WorkOrder.Device.Model));

            this.AddValidationPhysicalChannelInformationPlanForChannel(Channel2_2a, PhysicalChannels.Channel_2a,
                WorkOrder.Device.PhysicalChannelInformationPlan, () => UIDeviceRules.IsPhysicalChannelInformationPlan2Supported(WorkOrder.Device.Model));

            this.AddValidationPhysicalChannelInformationPlanForChannel(Channel3_2a, PhysicalChannels.Channel_2a,
                WorkOrder.Device.PhysicalChannelInformationPlan, () => UIDeviceRules.IsPhysicalChannelInformationPlan3Supported(WorkOrder.Device.Model));

            this.AddValidationPhysicalChannelInformationPlanForChannel(Channel4_2a, PhysicalChannels.Channel_2a,
                WorkOrder.Device.PhysicalChannelInformationPlan, () => UIDeviceRules.IsPhysicalChannelInformationPlan4Supported(WorkOrder.Device.Model));

            this.AddValidationPhysicalChannelInformationPlanForChannel(Channel5_2a, PhysicalChannels.Channel_2a,
                WorkOrder.Device.PhysicalChannelInformationPlan, () => UIDeviceRules.IsPhysicalChannelInformationPlan5Supported(WorkOrder.Device.Model));

            this.AddValidationPhysicalChannelInformationPlanForChannel(Channel6_2a, PhysicalChannels.Channel_2a,
                WorkOrder.Device.PhysicalChannelInformationPlan, () => UIDeviceRules.IsPhysicalChannelInformationPlan6Supported(WorkOrder.Device.Model));

            this.AddValidationPhysicalChannelInformationPlanForChannel(Channel_2b, PhysicalChannels.Channel_2b,
                WorkOrder.Device.PhysicalChannelInformationPlan, () => UIDeviceRules.IsPhysicalChannelInformationPlanSupported(WorkOrder.Device.Model));

            this.AddValidationPhysicalChannelInformationPlanForChannel(Channel2_2b, PhysicalChannels.Channel_2b,
                WorkOrder.Device.PhysicalChannelInformationPlan, () => UIDeviceRules.IsPhysicalChannelInformationPlan2Supported(WorkOrder.Device.Model));

            this.AddValidationPhysicalChannelInformationPlanForChannel(Channel3_2b, PhysicalChannels.Channel_2b,
               WorkOrder.Device.PhysicalChannelInformationPlan, () => UIDeviceRules.IsPhysicalChannelInformationPlan3Supported(WorkOrder.Device.Model));

            this.AddValidationPhysicalChannelInformationPlanForChannel(Channel4_2b, PhysicalChannels.Channel_2b,
                WorkOrder.Device.PhysicalChannelInformationPlan, () => UIDeviceRules.IsPhysicalChannelInformationPlan4Supported(WorkOrder.Device.Model));

            this.AddValidationPhysicalChannelInformationPlanForChannel(Channel5_2b, PhysicalChannels.Channel_2b,
                WorkOrder.Device.PhysicalChannelInformationPlan, () => UIDeviceRules.IsPhysicalChannelInformationPlan5Supported(WorkOrder.Device.Model));

            this.AddValidationPhysicalChannelInformationPlanForChannel(Channel6_2b, PhysicalChannels.Channel_2b,
                WorkOrder.Device.PhysicalChannelInformationPlan, () => UIDeviceRules.IsPhysicalChannelInformationPlan6Supported(WorkOrder.Device.Model));
            
            this.AddValidationPhysicalChannelInformationPlanForChannel(Channel_3a, PhysicalChannels.Channel_3a,
                WorkOrder.Device.PhysicalChannelInformationPlan, () => UIDeviceRules.IsPhysicalChannelInformationPlanSupported(WorkOrder.Device.Model));

            this.AddValidationPhysicalChannelInformationPlanForChannel(Channel2_3a, PhysicalChannels.Channel_3a,
                WorkOrder.Device.PhysicalChannelInformationPlan, () => UIDeviceRules.IsPhysicalChannelInformationPlan2Supported(WorkOrder.Device.Model));

            this.AddValidationPhysicalChannelInformationPlanForChannel(Channel3_3a, PhysicalChannels.Channel_3a,
                WorkOrder.Device.PhysicalChannelInformationPlan, () => UIDeviceRules.IsPhysicalChannelInformationPlan3Supported(WorkOrder.Device.Model));

            this.AddValidationPhysicalChannelInformationPlanForChannel(Channel4_3a, PhysicalChannels.Channel_3a,
                WorkOrder.Device.PhysicalChannelInformationPlan, () => UIDeviceRules.IsPhysicalChannelInformationPlan4Supported(WorkOrder.Device.Model));

            this.AddValidationPhysicalChannelInformationPlanForChannel(Channel5_3a, PhysicalChannels.Channel_3a,
                WorkOrder.Device.PhysicalChannelInformationPlan, () => UIDeviceRules.IsPhysicalChannelInformationPlan5Supported(WorkOrder.Device.Model));

            this.AddValidationPhysicalChannelInformationPlanForChannel(Channel6_3a, PhysicalChannels.Channel_3a,
                WorkOrder.Device.PhysicalChannelInformationPlan, () => UIDeviceRules.IsPhysicalChannelInformationPlan6Supported(WorkOrder.Device.Model));

            this.AddValidationPhysicalChannelInformationPlanForChannel(Channel_3b, PhysicalChannels.Channel_3b,
                WorkOrder.Device.PhysicalChannelInformationPlan, () => UIDeviceRules.IsPhysicalChannelInformationPlanSupported(WorkOrder.Device.Model));

            this.AddValidationPhysicalChannelInformationPlanForChannel(Channel2_3b, PhysicalChannels.Channel_3b,
                WorkOrder.Device.PhysicalChannelInformationPlan, () => UIDeviceRules.IsPhysicalChannelInformationPlan2Supported(WorkOrder.Device.Model));

            this.AddValidationPhysicalChannelInformationPlanForChannel(Channel3_3b, PhysicalChannels.Channel_3b,
               WorkOrder.Device.PhysicalChannelInformationPlan, () => UIDeviceRules.IsPhysicalChannelInformationPlan3Supported(WorkOrder.Device.Model));

            this.AddValidationPhysicalChannelInformationPlanForChannel(Channel4_3b, PhysicalChannels.Channel_3b,
                WorkOrder.Device.PhysicalChannelInformationPlan, () => UIDeviceRules.IsPhysicalChannelInformationPlan4Supported(WorkOrder.Device.Model));

            this.AddValidationPhysicalChannelInformationPlanForChannel(Channel5_3b, PhysicalChannels.Channel_3b,
                WorkOrder.Device.PhysicalChannelInformationPlan, () => UIDeviceRules.IsPhysicalChannelInformationPlan5Supported(WorkOrder.Device.Model));

            this.AddValidationPhysicalChannelInformationPlanForChannel(Channel6_3b, PhysicalChannels.Channel_3b,
                WorkOrder.Device.PhysicalChannelInformationPlan, () => UIDeviceRules.IsPhysicalChannelInformationPlan6Supported(WorkOrder.Device.Model));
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

            SACCommunicationEnabled.SetValue(WorkOrder.Device.SACCommunicationEnabled.Value);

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

            PhysicalChannelInformationPlan channelPlan2 = WorkOrder.Device.PhysicalChannelInformationPlan2.Value;
            if (channelPlan2 != null)
            {
                ValueExceptionBase exValue = WorkOrder.Device.PhysicalChannelInformationPlan2.ValueException;

                Channel2_1a.SetValue(Channel_1aEntries.FirstOrDefault(x => x.Key == channelPlan2.GetChannelBaudRate(PhysicalChannels.Channel_1a)), exValue);
                Channel2_1b.SetValue(Channel_1bEntries.FirstOrDefault(x => x.Key == channelPlan2.GetChannelBaudRate(PhysicalChannels.Channel_1b)), exValue);
                Channel2_2a.SetValue(Channel_2aEntries.FirstOrDefault(x => x.Key == channelPlan2.GetChannelBaudRate(PhysicalChannels.Channel_2a)), exValue);
                Channel2_2b.SetValue(Channel_2bEntries.FirstOrDefault(x => x.Key == channelPlan2.GetChannelBaudRate(PhysicalChannels.Channel_2b)), exValue);
                Channel2_3a.SetValue(Channel_3aEntries.FirstOrDefault(x => x.Key == channelPlan2.GetChannelBaudRate(PhysicalChannels.Channel_3a)), exValue);
                Channel2_3b.SetValue(Channel_3bEntries.FirstOrDefault(x => x.Key == channelPlan2.GetChannelBaudRate(PhysicalChannels.Channel_3b)), exValue);
            }

            PhysicalChannelInformationPlan channelPlan3 = WorkOrder.Device.PhysicalChannelInformationPlan3.Value;
            if (channelPlan3 != null)
            {
                ValueExceptionBase exValue = WorkOrder.Device.PhysicalChannelInformationPlan3.ValueException;

                Channel3_1a.SetValue(Channel_1aEntries.FirstOrDefault(x => x.Key == channelPlan3.GetChannelBaudRate(PhysicalChannels.Channel_1a)), exValue);
                Channel3_1b.SetValue(Channel_1bEntries.FirstOrDefault(x => x.Key == channelPlan3.GetChannelBaudRate(PhysicalChannels.Channel_1b)), exValue);
                Channel3_2a.SetValue(Channel_2aEntries.FirstOrDefault(x => x.Key == channelPlan3.GetChannelBaudRate(PhysicalChannels.Channel_2a)), exValue);
                Channel3_2b.SetValue(Channel_2bEntries.FirstOrDefault(x => x.Key == channelPlan3.GetChannelBaudRate(PhysicalChannels.Channel_2b)), exValue);
                Channel3_3a.SetValue(Channel_3aEntries.FirstOrDefault(x => x.Key == channelPlan3.GetChannelBaudRate(PhysicalChannels.Channel_3a)), exValue);
                Channel3_3b.SetValue(Channel_3bEntries.FirstOrDefault(x => x.Key == channelPlan3.GetChannelBaudRate(PhysicalChannels.Channel_3b)), exValue);
            }

            PhysicalChannelInformationPlan channelPlan4 = WorkOrder.Device.PhysicalChannelInformationPlan4.Value;
            if (channelPlan4 != null)
            {
                ValueExceptionBase exValue = WorkOrder.Device.PhysicalChannelInformationPlan4.ValueException;

                Channel4_1a.SetValue(Channel_1aEntries.FirstOrDefault(x => x.Key == channelPlan4.GetChannelBaudRate(PhysicalChannels.Channel_1a)), exValue);
                Channel4_1b.SetValue(Channel_1bEntries.FirstOrDefault(x => x.Key == channelPlan4.GetChannelBaudRate(PhysicalChannels.Channel_1b)), exValue);
                Channel4_2a.SetValue(Channel_2aEntries.FirstOrDefault(x => x.Key == channelPlan4.GetChannelBaudRate(PhysicalChannels.Channel_2a)), exValue);
                Channel4_2b.SetValue(Channel_2bEntries.FirstOrDefault(x => x.Key == channelPlan4.GetChannelBaudRate(PhysicalChannels.Channel_2b)), exValue);
                Channel4_3a.SetValue(Channel_3aEntries.FirstOrDefault(x => x.Key == channelPlan4.GetChannelBaudRate(PhysicalChannels.Channel_3a)), exValue);
                Channel4_3b.SetValue(Channel_3bEntries.FirstOrDefault(x => x.Key == channelPlan4.GetChannelBaudRate(PhysicalChannels.Channel_3b)), exValue);
            }

            PhysicalChannelInformationPlan channelPlan5 = WorkOrder.Device.PhysicalChannelInformationPlan5.Value;
            if (channelPlan5 != null)
            {
                ValueExceptionBase exValue = WorkOrder.Device.PhysicalChannelInformationPlan5.ValueException;

                Channel5_1a.SetValue(Channel_1aEntries.FirstOrDefault(x => x.Key == channelPlan5.GetChannelBaudRate(PhysicalChannels.Channel_1a)), exValue);
                Channel5_1b.SetValue(Channel_1bEntries.FirstOrDefault(x => x.Key == channelPlan5.GetChannelBaudRate(PhysicalChannels.Channel_1b)), exValue);
                Channel5_2a.SetValue(Channel_2aEntries.FirstOrDefault(x => x.Key == channelPlan5.GetChannelBaudRate(PhysicalChannels.Channel_2a)), exValue);
                Channel5_2b.SetValue(Channel_2bEntries.FirstOrDefault(x => x.Key == channelPlan5.GetChannelBaudRate(PhysicalChannels.Channel_2b)), exValue);
                Channel5_3a.SetValue(Channel_3aEntries.FirstOrDefault(x => x.Key == channelPlan5.GetChannelBaudRate(PhysicalChannels.Channel_3a)), exValue);
                Channel5_3b.SetValue(Channel_3bEntries.FirstOrDefault(x => x.Key == channelPlan5.GetChannelBaudRate(PhysicalChannels.Channel_3b)), exValue);
            }

            PhysicalChannelInformationPlan channelPlan6 = WorkOrder.Device.PhysicalChannelInformationPlan6.Value;
            if (channelPlan6 != null)
            {
                ValueExceptionBase exValue = WorkOrder.Device.PhysicalChannelInformationPlan6.ValueException;

                Channel6_1a.SetValue(Channel_1aEntries.FirstOrDefault(x => x.Key == channelPlan6.GetChannelBaudRate(PhysicalChannels.Channel_1a)), exValue);
                Channel6_1b.SetValue(Channel_1bEntries.FirstOrDefault(x => x.Key == channelPlan6.GetChannelBaudRate(PhysicalChannels.Channel_1b)), exValue);
                Channel6_2a.SetValue(Channel_2aEntries.FirstOrDefault(x => x.Key == channelPlan6.GetChannelBaudRate(PhysicalChannels.Channel_2a)), exValue);
                Channel6_2b.SetValue(Channel_2bEntries.FirstOrDefault(x => x.Key == channelPlan6.GetChannelBaudRate(PhysicalChannels.Channel_2b)), exValue);
                Channel6_3a.SetValue(Channel_3aEntries.FirstOrDefault(x => x.Key == channelPlan6.GetChannelBaudRate(PhysicalChannels.Channel_3a)), exValue);
                Channel6_3b.SetValue(Channel_3bEntries.FirstOrDefault(x => x.Key == channelPlan6.GetChannelBaudRate(PhysicalChannels.Channel_3b)), exValue);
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

            SACCommunicationEnabled.SetValue(device.SACCommunicationEnabled.Value);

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

            //TODO
            //EX999
            //Gestire i Channel Plan 1-6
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

            if (activityDB.SACCommunicationEnabled.IsValid)
                SACCommunicationEnabled.SetValue(activityDB.SACCommunicationEnabled.Value ?? false);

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

            if (activityDB.PhysicalChannelInformationPlan.IsValid)
            {
                Channel_1a.SetValue(Channel_1aEntries.FirstOrDefault(x => x.Key == activityDB.PhysicalChannelInformationPlan.Value.GetChannelBaudRate(PhysicalChannels.Channel_1a)));
                Channel_1b.SetValue(Channel_1bEntries.FirstOrDefault(x => x.Key == activityDB.PhysicalChannelInformationPlan.Value.GetChannelBaudRate(PhysicalChannels.Channel_1b)));
                Channel_2a.SetValue(Channel_2aEntries.FirstOrDefault(x => x.Key == activityDB.PhysicalChannelInformationPlan.Value.GetChannelBaudRate(PhysicalChannels.Channel_2a)));
                Channel_2b.SetValue(Channel_2bEntries.FirstOrDefault(x => x.Key == activityDB.PhysicalChannelInformationPlan.Value.GetChannelBaudRate(PhysicalChannels.Channel_2b)));
                Channel_3a.SetValue(Channel_3aEntries.FirstOrDefault(x => x.Key == activityDB.PhysicalChannelInformationPlan.Value.GetChannelBaudRate(PhysicalChannels.Channel_3a)));
                Channel_3b.SetValue(Channel_3bEntries.FirstOrDefault(x => x.Key == activityDB.PhysicalChannelInformationPlan.Value.GetChannelBaudRate(PhysicalChannels.Channel_3b)));
            }
        }

        private static readonly ValueInfoPropertyChangedEventArgs WakeUpsArgs = ValueInfoPropertyChangedEventArgs.Create<CommunicationManagementForGatewayViewModel>(x => x.WakeUps);
        public WakeUpsViewModel WakeUps { get; protected set; }

        public IntRangeValidator WakeUpDurationMinutesValidator { get; protected set; }
        public RETIAMMValueInfo<int?> WakeUpDurationMinutes { get; protected set; }

        public ObservableCollectionEx<KVChannelPair> Channel_1aEntries { get; protected set; }
        public RETIAMMValueInfo<KVChannelPair> Channel_1a { get; protected set; }
        public RETIAMMValueInfo<KVChannelPair> Channel2_1a { get; protected set; }
        public RETIAMMValueInfo<KVChannelPair> Channel3_1a { get; protected set; }
        public RETIAMMValueInfo<KVChannelPair> Channel4_1a { get; protected set; }
        public RETIAMMValueInfo<KVChannelPair> Channel5_1a { get; protected set; }
        public RETIAMMValueInfo<KVChannelPair> Channel6_1a { get; protected set; }

        public ObservableCollectionEx<KVChannelPair> Channel_1bEntries { get; protected set; }
        public RETIAMMValueInfo<KVChannelPair> Channel_1b { get; protected set; }
        public RETIAMMValueInfo<KVChannelPair> Channel2_1b { get; protected set; }
        public RETIAMMValueInfo<KVChannelPair> Channel3_1b { get; protected set; }
        public RETIAMMValueInfo<KVChannelPair> Channel4_1b { get; protected set; }
        public RETIAMMValueInfo<KVChannelPair> Channel5_1b { get; protected set; }
        public RETIAMMValueInfo<KVChannelPair> Channel6_1b { get; protected set; }

        public ObservableCollectionEx<KVChannelPair> Channel_2aEntries { get; protected set; }
        public RETIAMMValueInfo<KVChannelPair> Channel_2a { get; protected set; }
        public RETIAMMValueInfo<KVChannelPair> Channel2_2a { get; protected set; }
        public RETIAMMValueInfo<KVChannelPair> Channel3_2a { get; protected set; }
        public RETIAMMValueInfo<KVChannelPair> Channel4_2a { get; protected set; }
        public RETIAMMValueInfo<KVChannelPair> Channel5_2a { get; protected set; }
        public RETIAMMValueInfo<KVChannelPair> Channel6_2a { get; protected set; }

        public ObservableCollectionEx<KVChannelPair> Channel_2bEntries { get; protected set; }
        public RETIAMMValueInfo<KVChannelPair> Channel_2b { get; protected set; }
        public RETIAMMValueInfo<KVChannelPair> Channel2_2b { get; protected set; }
        public RETIAMMValueInfo<KVChannelPair> Channel3_2b { get; protected set; }
        public RETIAMMValueInfo<KVChannelPair> Channel4_2b { get; protected set; }
        public RETIAMMValueInfo<KVChannelPair> Channel5_2b { get; protected set; }
        public RETIAMMValueInfo<KVChannelPair> Channel6_2b { get; protected set; }

        public ObservableCollectionEx<KVChannelPair> Channel_3aEntries { get; protected set; }
        public RETIAMMValueInfo<KVChannelPair> Channel_3a { get; protected set; }
        public RETIAMMValueInfo<KVChannelPair> Channel2_3a { get; protected set; }
        public RETIAMMValueInfo<KVChannelPair> Channel3_3a { get; protected set; }
        public RETIAMMValueInfo<KVChannelPair> Channel4_3a { get; protected set; }
        public RETIAMMValueInfo<KVChannelPair> Channel5_3a { get; protected set; }
        public RETIAMMValueInfo<KVChannelPair> Channel6_3a { get; protected set; }

        public ObservableCollectionEx<KVChannelPair> Channel_3bEntries { get; protected set; }
        public RETIAMMValueInfo<KVChannelPair> Channel_3b { get; protected set; }
        public RETIAMMValueInfo<KVChannelPair> Channel2_3b { get; protected set; }
        public RETIAMMValueInfo<KVChannelPair> Channel3_3b { get; protected set; }
        public RETIAMMValueInfo<KVChannelPair> Channel4_3b { get; protected set; }
        public RETIAMMValueInfo<KVChannelPair> Channel5_3b { get; protected set; }
        public RETIAMMValueInfo<KVChannelPair> Channel6_3b { get; protected set; }

        private PhysicalChannelBaudRates SelectedChannelBaudRate(RETIAMMValueInfo<KVChannelPair> viChannel)
        {
            PhysicalChannelBaudRates baudRate = viChannel.Value != null ? viChannel.Value.Key : PhysicalChannelBaudRates.Disabled;
            return baudRate;
        }

        private static readonly ValueInfoPropertyChangedEventArgs PinArgs = ValueInfoPropertyChangedEventArgs.Create<CommunicationManagementForGatewayViewModel>(x => x.SimPin);
        public SimPinViewModel SimPin { get; set; }

        public RETIAMMValueInfo<string> APN { get; protected set; }

        public RETIAMMValueInfo<string> Username { get; protected set; }

        public RETIAMMValueInfo<string> Password { get; protected set; }

        public RETIAMMValueInfo<bool> SACCommunicationEnabled { get; protected set; }

        private static readonly ValueInfoPropertyChangedEventArgs HostAddressArgs = ValueInfoPropertyChangedEventArgs.Create<CommunicationManagementForGatewayViewModel>(x => x.HostAddress);
        public HostAddressViewModel HostAddress { get; protected set; }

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

            values.SimPin.Value = SimPin.SimPinValue.Value;
            values.Apn.Value = APN.Value;

            OnPhysicalChannelInformationPlanSetupActivityForWriting(1, values, WorkOrder.Device);
            OnPhysicalChannelInformationPlanSetupActivityForWriting(2, values, WorkOrder.Device);
            OnPhysicalChannelInformationPlanSetupActivityForWriting(3, values, WorkOrder.Device);
            OnPhysicalChannelInformationPlanSetupActivityForWriting(4, values, WorkOrder.Device);
            OnPhysicalChannelInformationPlanSetupActivityForWriting(5, values, WorkOrder.Device);
            OnPhysicalChannelInformationPlanSetupActivityForWriting(6, values, WorkOrder.Device);

            values.Username.Value = Username.Value;
            values.Password.Value = Password.Value;
            values.IPAddress.Value = HostAddress.IPAddress.Value;
            values.Port.Value = HostAddress.Port.Value;
        }

        private void OnPhysicalChannelInformationPlanSetupActivityForWriting(int radio, IDeviceValues valuesForWriting, IDevice device)
        {
            IDeviceValue<PhysicalChannelInformationPlan> valuesForWritingPhysicalChannelInformationPlan;
            PhysicalChannelInformationPlan devicePlan;

            KVChannelPair ch1a;
            KVChannelPair ch1b;
            KVChannelPair ch2a;
            KVChannelPair ch2b;
            KVChannelPair ch3a;
            KVChannelPair ch3b;

            switch (radio)
            {
                case 1:
                    valuesForWritingPhysicalChannelInformationPlan = valuesForWriting.PhysicalChannelInformationPlan;
                    devicePlan = device.PhysicalChannelInformationPlan.Value;
                    ch1a = Channel_1a.Value;
                    ch2a = Channel_2a.Value;
                    ch3a = Channel_3a.Value;
                    ch1b = Channel_1b.Value;
                    ch2b = Channel_2b.Value;
                    ch3b = Channel_3b.Value;
                    break;

                case 2:
                    valuesForWritingPhysicalChannelInformationPlan = valuesForWriting.PhysicalChannelInformationPlan2;
                    devicePlan = device.PhysicalChannelInformationPlan2.Value;
                    ch1a = Channel2_1a.Value;
                    ch2a = Channel2_2a.Value;
                    ch3a = Channel2_3a.Value;
                    ch1b = Channel2_1b.Value;
                    ch2b = Channel2_2b.Value;
                    ch3b = Channel2_3b.Value;
                    break;

                case 3:
                    valuesForWritingPhysicalChannelInformationPlan = valuesForWriting.PhysicalChannelInformationPlan3;
                    devicePlan = device.PhysicalChannelInformationPlan3.Value;
                    ch1a = Channel3_1a.Value;
                    ch2a = Channel3_2a.Value;
                    ch3a = Channel3_3a.Value;
                    ch1b = Channel3_1b.Value;
                    ch2b = Channel3_2b.Value;
                    ch3b = Channel3_3b.Value;
                    break;

                case 4:
                    valuesForWritingPhysicalChannelInformationPlan = valuesForWriting.PhysicalChannelInformationPlan4;
                    devicePlan = device.PhysicalChannelInformationPlan4.Value;
                    ch1a = Channel4_1a.Value;
                    ch2a = Channel4_2a.Value;
                    ch3a = Channel4_3a.Value;
                    ch1b = Channel4_1b.Value;
                    ch2b = Channel4_2b.Value;
                    ch3b = Channel4_3b.Value;
                    break;

                case 5:
                    valuesForWritingPhysicalChannelInformationPlan = valuesForWriting.PhysicalChannelInformationPlan5;
                    devicePlan = device.PhysicalChannelInformationPlan5.Value;
                    ch1a = Channel5_1a.Value;
                    ch2a = Channel5_2a.Value;
                    ch3a = Channel5_3a.Value;
                    ch1b = Channel5_1b.Value;
                    ch2b = Channel5_2b.Value;
                    ch3b = Channel5_3b.Value;
                    break;

                case 6:
                    valuesForWritingPhysicalChannelInformationPlan = valuesForWriting.PhysicalChannelInformationPlan6;
                    devicePlan = device.PhysicalChannelInformationPlan6.Value;
                    ch1a = Channel6_1a.Value;
                    ch2a = Channel6_2a.Value;
                    ch3a = Channel6_3a.Value;
                    ch1b = Channel6_1b.Value;
                    ch2b = Channel6_2b.Value;
                    ch3b = Channel6_3b.Value;
                    break;


                default:
                    return;
            }

            valuesForWritingPhysicalChannelInformationPlan.SetValue(new PhysicalChannelInformationPlan());
            valuesForWritingPhysicalChannelInformationPlan.Value.Content = devicePlan != null ? devicePlan.Content : PhysicalChannelInformationPlanFlags.None;

            Action<IDeviceValue<PhysicalChannelInformationPlan>, PhysicalChannels, KVChannelPair> checkChannel = new Action<IDeviceValue<PhysicalChannelInformationPlan>, PhysicalChannels, KVChannelPair>((physicalChannelInformationPlan, channel, kvpChannel) =>
            {
                PhysicalChannelBaudRates baudRate = kvpChannel != null ? kvpChannel.Key : PhysicalChannelBaudRates.Disabled;
                physicalChannelInformationPlan.Value.SetChannelBaudRate(channel, baudRate);
            });


            checkChannel(valuesForWritingPhysicalChannelInformationPlan, PhysicalChannels.Channel_1a, ch1a);
            checkChannel(valuesForWritingPhysicalChannelInformationPlan, PhysicalChannels.Channel_1b, ch1b);
            checkChannel(valuesForWritingPhysicalChannelInformationPlan, PhysicalChannels.Channel_2a, ch2a);
            checkChannel(valuesForWritingPhysicalChannelInformationPlan, PhysicalChannels.Channel_2b, ch2b);
            checkChannel(valuesForWritingPhysicalChannelInformationPlan, PhysicalChannels.Channel_3a, ch3a);
            checkChannel(valuesForWritingPhysicalChannelInformationPlan, PhysicalChannels.Channel_3b, ch3b);
        }

        private void AwakeningTime_ValueChanged(object sender, EventArgs e)
        {
            if (!MaskedChanges)
            {
                WakeUps.AwakeningTimeChange.SetValue(!WakeUps.AwakeningTimeChange.Value);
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
            activityDB.SimPin.SetValue(SimPin.SimPinValue.Value);
            activityDB.Apn.SetValue(APN.Value);
            activityDB.ApnUsn.SetValue(Username.Value);
            activityDB.ApnPwd.SetValue(Password.Value);
            activityDB.SacIp.SetValue(HostAddress.IPAddress.Value);
            activityDB.SacPort.SetValue(HostAddress.Port.Value);

            //TODO
            //EX999
            //Gestire i Channel Plan 1-6
        }

        protected override void CreateCommands()
        {
            base.CreateCommands();

            CommunicationTestCommand = new RelayCommand(() => ExecuteCommunicationTest(), CanExecuteCommunicationTest);
        }
    }
}
