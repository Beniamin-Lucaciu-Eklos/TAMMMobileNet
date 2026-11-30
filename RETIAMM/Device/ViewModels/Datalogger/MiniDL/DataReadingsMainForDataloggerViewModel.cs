using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using RETIAMM.BL.WorkOrder;
using RETIAMM.Commands;
using RETIAMM.Common;
using RETIAMM.Common.Extensions;
using RETIAMM.Common.Observable;
using RETIAMM.Contracts.Devices;
using RETIAMM.Contracts.WorkOrder;
using RETIAMM.CustomUI;
using RETIAMM.MVVM.Commands;
using RETIAMM.MVVM.Menu;
using RETIAMM.MVVM.Helpers;
using RETIAMM.Device.Views.Datalogger;
using RETIAMM.WorkOrder;

namespace RETIAMM.Device.ViewModels.Datalogger
{
    public class DataReadingsMainForDataloggerViewModel : DataReadingsMainBaseViewModel
    {
        public DataReadingsMainForDataloggerViewModel(WorkOrderPerformViewModel parent)
            : base(parent, DeviceActivityCauses.DataReadings, validateAfterUILoaded: false)
        {
        }

        protected override void Initialize()
        {
            base.Initialize();

            IsLogSlave3Supported = new RETIAMMValueInfo<bool>(this, "IsLogSlave3Supported");
            IsLogSlave3ToBeRead = new RETIAMMValueInfo<bool>(this, "IsLogSlave3ToBeRead");
            LogSlave3EntriesCount = new RETIAMMValueInfo<string>(this, "LogSlave3EntriesCount");
            LogSlave3LastDateTime = new RETIAMMValueInfo<string>(this, "LogSlave3LastDateTime");
            HasLogSlave3Results = new RETIAMMValueInfo<bool>(this, "HasLogSlave3Results");

            IsLogSlave4Supported = new RETIAMMValueInfo<bool>(this, "IsLogSlave4Supported");
            IsLogSlave4ToBeRead = new RETIAMMValueInfo<bool>(this, "IsLogSlave4ToBeRead");
            LogSlave4EntriesCount = new RETIAMMValueInfo<string>(this, "LogSlave4EntriesCount");
            LogSlave4LastDateTime = new RETIAMMValueInfo<string>(this, "LogSlave4LastDateTime");
            HasLogSlave4Results = new RETIAMMValueInfo<bool>(this, "HasLogSlave4Results");

            IsLogSlave5Supported = new RETIAMMValueInfo<bool>(this, "IsLogSlave5Supported");
            IsLogSlave5ToBeRead = new RETIAMMValueInfo<bool>(this, "IsLogSlave5ToBeRead");
            LogSlave5EntriesCount = new RETIAMMValueInfo<string>(this, "LogSlave5EntriesCount");
            LogSlave5LastDateTime = new RETIAMMValueInfo<string>(this, "LogSlave5LastDateTime");
            HasLogSlave5Results = new RETIAMMValueInfo<bool>(this, "HasLogSlave5Results");

            IsAlarmsDatabaseToBeDownloaded = new RETIAMMValueInfo<bool>(this, "IsAlarmsDatabaseToBeDownloaded");
            AlarmsDatabaseEntriesCount = new RETIAMMValueInfo<string>(this, "AlarmsDatabaseEntriesCount");
            AlarmsDatabaseLastDateTime = new RETIAMMValueInfo<string>(this, "AlarmsDatabaseLastDateTime");
            HasAlarmsDatabaseResults = new RETIAMMValueInfo<bool>(this, "HasAlarmsDatabaseResults");

            IsEventsDatabaseToBeDownloaded = new RETIAMMValueInfo<bool>(this, "IsEventsDatabaseToBeDownloaded");
            EventsDatabaseEntriesCount = new RETIAMMValueInfo<string>(this, "EventsDatabaseEntriesCount");
            EventsDatabaseLastDateTime = new RETIAMMValueInfo<string>(this, "EventsDatabaseLastDateTime");
            HasEventsDatabaseResults = new RETIAMMValueInfo<bool>(this, "HasEventsDatabaseResults");

            HeaderIcon = ResourcesHelper.ImageHeaderDataReadings;
            HeaderTitle = ResourcesHelper.FindResourceString("MenuItemReadings");
        }

        protected override void SetupValidations()
        {
            base.SetupValidations();
        }

        protected override bool CanProceed()
        {
            return IsLogSlave3ToBeRead.Value
                 || IsLogSlave4ToBeRead.Value
                 || IsLogSlave5ToBeRead.Value
                 || IsAlarmsDatabaseToBeDownloaded.Value
                 || IsEventsDatabaseToBeDownloaded.Value;
        }

        protected override void Bind(Organizer organizer, IOrganizerRows activityDB)
        {
            base.Bind(organizer, activityDB);

            HeaderSubTitle = string.Format("{0}", organizer.IDTLL);

            IDevice device = WorkOrder.Device;
            Func<bool, string, string> subTitleString = (hasResults, lastDateTimeString) =>
                                                        hasResults ? string.Format("{0} {1}", ResourcesHelper.FindResourceString("UpTo"), lastDateTimeString)
                                                        : ResourcesHelper.FindResourceString("NoResultsFound");

            IsLogSlave3Supported.SetValue(device.Model.Supports(UIModelParam.MINIDL));
            if (IsLogSlave3Supported.Value)
            {
                HasLogSlave3Results.SetValue(device.MiniDL.LogsSlave3.Value.With(x => x.Records.Count > 0));
                LogSlave3EntriesCount.SetValue(device.MiniDL.LogsSlave3.Value.With(x => x.Records.Count.ToStringNullIfZero()));
                string dtLogSlave3Last = HasLogSlave3Results.Value ? device.MiniDL.LogsSlave3.Value.DownloadTimeStamp.AsFormattedDateTimeString() : null;
                LogSlave3LastDateTime.SetValue(subTitleString(HasLogSlave3Results.Value, dtLogSlave3Last));
            }

            IsLogSlave4Supported.SetValue(device.Model.Supports(UIModelParam.MINIDL));
            if (IsLogSlave4Supported.Value)
            {
                HasLogSlave4Results.SetValue(device.MiniDL.LogsSlave4.Value.With(x => x.Records.Count > 0));
                LogSlave4EntriesCount.SetValue(device.MiniDL.LogsSlave4.Value.With(x => x.Records.Count.ToStringNullIfZero()));
                string dtLogSlave4Last = HasLogSlave4Results.Value ? device.MiniDL.LogsSlave4.Value.DownloadTimeStamp.AsFormattedDateTimeString() : null;
                LogSlave4LastDateTime.SetValue(subTitleString(HasLogSlave4Results.Value, dtLogSlave4Last));
            }

            IsLogSlave5Supported.SetValue(device.Model.Supports(UIModelParam.MINIDL));
            if (IsLogSlave5Supported.Value)
            {
                HasLogSlave5Results.SetValue(device.MiniDL.LogsSlave5.Value.With(x => x.Records.Count > 0));
                LogSlave5EntriesCount.SetValue(device.MiniDL.LogsSlave5.Value.With(x => x.Records.Count.ToStringNullIfZero()));
                string dtLogSlave5Last = HasLogSlave5Results.Value ? device.MiniDL.LogsSlave5.Value.DownloadTimeStamp.AsFormattedDateTimeString() : null;
                LogSlave5LastDateTime.SetValue(subTitleString(HasLogSlave5Results.Value, dtLogSlave5Last));
            }

            HasAlarmsDatabaseResults.SetValue(device.MiniDL.AlarmsDatabase.Value.With(x => x.Records.Count > 0));
            AlarmsDatabaseEntriesCount.SetValue(device.MiniDL.AlarmsDatabase.Value.With(x => x.Records.Count.ToStringNullIfZero()));
            string dtAlarmsDatabaseEntries = HasAlarmsDatabaseResults.Value ? device.MiniDL.AlarmsDatabase.Value.DownloadTimeStamp.AsFormattedDateTimeString() : null;
            AlarmsDatabaseLastDateTime.SetValue(subTitleString(HasAlarmsDatabaseResults.Value, dtAlarmsDatabaseEntries));

            HasEventsDatabaseResults.SetValue(device.MiniDL.EventsDatabase.Value.With(x => x.Records.Count > 0));
            EventsDatabaseEntriesCount.SetValue(device.MiniDL.EventsDatabase.Value.With(x => x.Records.Count.ToStringNullIfZero()));
            string dtEventsDatabaseEntries = HasEventsDatabaseResults.Value ? device.MiniDL.EventsDatabase.Value.DownloadTimeStamp.AsFormattedDateTimeString() : null;
            EventsDatabaseLastDateTime.SetValue(subTitleString(HasEventsDatabaseResults.Value, dtEventsDatabaseEntries));

            HasResults.SetValue(HasAtLeastOneResult());

            Validate();
        }

        protected override bool HasAtLeastOneResult()
        {
            return HasLogSlave3Results.Value
                    || HasLogSlave4Results.Value
                    || HasLogSlave5Results.Value
                    || HasAlarmsDatabaseResults.Value
                     || HasEventsDatabaseResults.Value;
        }

        public override bool InterestedToPartialResults()
        {
            return true;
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

            values.IsLogSlave3ToBeDownloaded.SetValue(IsLogSlave3ToBeRead.Value);
            values.IsLogSlave4ToBeDownloaded.SetValue(IsLogSlave4ToBeRead.Value);
            values.IsLogSlave5ToBeDownloaded.SetValue(IsLogSlave5ToBeRead.Value);
            values.IsAlarmsDatabaseToBeDownloaded.SetValue(IsAlarmsDatabaseToBeDownloaded.Value);
            values.IsEventsDatabaseToBeDownloaded.SetValue(IsEventsDatabaseToBeDownloaded.Value);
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

        public RETIAMMValueInfo<bool> IsLogSlave3Supported { get; protected set; }
        public RETIAMMValueInfo<bool> IsLogSlave3ToBeRead { get; protected set; }
        public RETIAMMValueInfo<string> LogSlave3EntriesCount { get; protected set; }
        public RETIAMMValueInfo<string> LogSlave3LastDateTime { get; protected set; }
        public RETIAMMValueInfo<bool> HasLogSlave3Results { get; protected set; }

        public RETIAMMValueInfo<bool> IsLogSlave4Supported { get; protected set; }
        public RETIAMMValueInfo<bool> IsLogSlave4ToBeRead { get; protected set; }
        public RETIAMMValueInfo<string> LogSlave4EntriesCount { get; protected set; }
        public RETIAMMValueInfo<string> LogSlave4LastDateTime { get; protected set; }
        public RETIAMMValueInfo<bool> HasLogSlave4Results { get; protected set; }

        public RETIAMMValueInfo<bool> IsLogSlave5Supported { get; protected set; }
        public RETIAMMValueInfo<bool> IsLogSlave5ToBeRead { get; protected set; }
        public RETIAMMValueInfo<string> LogSlave5EntriesCount { get; protected set; }
        public RETIAMMValueInfo<string> LogSlave5LastDateTime { get; protected set; }
        public RETIAMMValueInfo<bool> HasLogSlave5Results { get; protected set; }

        public RETIAMMValueInfo<bool> IsAlarmsDatabaseToBeDownloaded { get; protected set; }
        public RETIAMMValueInfo<string> AlarmsDatabaseEntriesCount { get; protected set; }
        public RETIAMMValueInfo<string> AlarmsDatabaseLastDateTime { get; protected set; }
        public RETIAMMValueInfo<bool> HasAlarmsDatabaseResults { get; protected set; }

        public RETIAMMValueInfo<bool> IsEventsDatabaseToBeDownloaded { get; protected set; }
        public RETIAMMValueInfo<string> EventsDatabaseEntriesCount { get; protected set; }
        public RETIAMMValueInfo<string> EventsDatabaseLastDateTime { get; protected set; }
        public RETIAMMValueInfo<bool> HasEventsDatabaseResults { get; protected set; }

        public RelayCommand ShowLogSlave3ViewCommand { get; protected set; }

        public RelayCommand ShowLogSlave4ViewCommand { get; protected set; }

        public RelayCommand ShowLogSlave5ViewCommand { get; protected set; }

        public RelayCommand ShowDownloadAlarmsDatabaseViewCommand { get; protected set; }
        public RelayCommand ShowDownloadEventsDatabaseViewCommand { get; protected set; }


        public void ShowLogSlave3View()
        {
            try
            {
                using (MiniDLSlaveLogsViewModel vmLog = new MiniDLSlaveLogsViewModel(null, null, WorkOrder.Device.MiniDL.LogsSlave3.Value))
                {
                    vmLog.HeaderTitle = ResourcesHelper.FindResourceString("LogSlave3");
                    WindowHelper.ShowDialog<MiniDLSlaveLogView, MiniDLSlaveLogsViewModel>(vmLog);
                }
            }
            catch (Exception ex)
            {
                TULogger.WriteError(ex);
                MessageBoxEx.ShowError(ex);
            }
        }

        public void ShowLogSlave4View()
        {
            try
            {
                using (MiniDLSlaveLogsViewModel vmLog = new MiniDLSlaveLogsViewModel(null, null, WorkOrder.Device.MiniDL.LogsSlave4.Value))
                {
                    vmLog.HeaderTitle = ResourcesHelper.FindResourceString("LogSlave4");
                    WindowHelper.ShowDialog<MiniDLSlaveLogView, MiniDLSlaveLogsViewModel>(vmLog);
                }
            }
            catch (Exception ex)
            {
                TULogger.WriteError(ex);
                MessageBoxEx.ShowError(ex);
            }
        }

        public void ShowLogSlave5View()
        {
            try
            {
                using (MiniDLSlaveLogsViewModel vmLog = new MiniDLSlaveLogsViewModel(null, null, WorkOrder.Device.MiniDL.LogsSlave5.Value))
                {
                    vmLog.HeaderTitle = ResourcesHelper.FindResourceString("LogSlave5");
                    WindowHelper.ShowDialog<MiniDLSlaveLogView, MiniDLSlaveLogsViewModel>(vmLog);
                }
            }
            catch (Exception ex)
            {
                TULogger.WriteError(ex);
                MessageBoxEx.ShowError(ex);
            }
        }

        private void ShowDownloadAlarmsDatabaseView()
        {
            try
            {
                using (MiniDLAlarmsViewModel vmAlarm = new MiniDLAlarmsViewModel(null, null, WorkOrder.Device.MiniDL.AlarmsDatabase.Value))
                {
                    vmAlarm.HeaderTitle = ResourcesHelper.FindResourceString("AlarmsDatabase");
                    WindowHelper.ShowDialog<MiniDLAlarmsView, MiniDLAlarmsViewModel>(vmAlarm);
                }
            }
            catch (Exception ex)
            {
                TULogger.WriteError(ex);
                MessageBoxEx.ShowError(ex);
            }
        }

        private void ShowDownloadEventsDatabaseView()
        {
            try
            {
                using (MiniDLEventsViewModel vmEvent = new MiniDLEventsViewModel(null, null, WorkOrder.Device.MiniDL.EventsDatabase.Value))
                {
                    vmEvent.HeaderTitle = ResourcesHelper.FindResourceString("EventsDatabaseDownload");
                    WindowHelper.ShowDialog<MiniDLEventsView, MiniDLEventsViewModel>(vmEvent);
                }
            }
            catch (Exception ex)
            {
                TULogger.WriteError(ex);
                MessageBoxEx.ShowError(ex);
            }
        }

        protected override void CreateCommands()
        {
            base.CreateCommands();

            ShowLogSlave3ViewCommand = new RelayCommand(() => ShowLogSlave3View(), () => WorkOrder.Device.MiniDL.LogsSlave3.Value.With(x => x.Records.Count > 0));

            ShowLogSlave4ViewCommand = new RelayCommand(() => ShowLogSlave4View(), () => WorkOrder.Device.MiniDL.LogsSlave4.Value.With(x => x.Records.Count > 0));

            ShowLogSlave5ViewCommand = new RelayCommand(() => ShowLogSlave5View(), () => WorkOrder.Device.MiniDL.LogsSlave5.Value.With(x => x.Records.Count > 0));

            ShowDownloadAlarmsDatabaseViewCommand = new RelayCommand(() => ShowDownloadAlarmsDatabaseView(), () => WorkOrder.Device.MiniDL.AlarmsDatabase.Value.With(x => x.Records.Count > 0));

            ShowDownloadEventsDatabaseViewCommand = new RelayCommand(() => ShowDownloadEventsDatabaseView(), () => WorkOrder.Device.MiniDL.EventsDatabase.Value.With(x => x.Records.Count > 0));
        }
    }
}