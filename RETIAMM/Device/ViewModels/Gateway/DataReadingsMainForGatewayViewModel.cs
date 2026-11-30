using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using RETIAMM.BL.Import;
using RETIAMM.BL.WorkOrder;
using RETIAMM.Commands;
using RETIAMM.Common;
using RETIAMM.Common.Extensions;
using RETIAMM.Common.IValue;
using RETIAMM.Common.Observable;
using RETIAMM.Contracts.Comm;
using RETIAMM.Contracts.Devices;
using RETIAMM.Contracts.WorkOrder;
using RETIAMM.CustomUI;
using RETIAMM.Device.Communication;
using RETIAMM.Extensions;
using RETIAMM.MVVM.Helpers;
using RETIAMM.MVVM.Commands;
using RETIAMM.MVVM.Menu;
using DBEnum;
using RETIAMM.MVVM.Views;
using RETIAMM.Common.Events;
using System.IO;
using RETIAMM.BL.Devices;
using RETIAMM.BL.Services;
using RETIAMM.BL.Synchronization;
using RETIAMM.Device.DataReadings.Enrolling;
using RETIAMM.Device.DataReadings;
using RETIAMM.WorkOrder;
using RETIAMM.Device.ViewModels.Meter;

namespace RETIAMM.Device.ViewModels.Gateway
{
    public class DataReadingsMainForGatewayViewModel : DataReadingsMainBaseViewModel
    {
        public DataReadingsMainForGatewayViewModel(WorkOrderPerformViewModel parent)
            : base(parent, DeviceActivityCauses.DataReadings, validateAfterUILoaded: false)
        {
        }

        protected override void Initialize()
        {
            base.Initialize();

            IsMetrologicalEventLogToBeRead = new RETIAMMValueInfo<bool>(this, "IsMetrologicalEventLogToBeRead");
            MetrologicalEventLogBookEntriesCount = new RETIAMMValueInfo<string>(this, "MetrologicalEventLogBookEntriesCount");
            MetrologicalEventLastDateTime = new RETIAMMValueInfo<string>(this, "MetrologicalEventLastDateTime");
            HasMetrologicalEventLogResults = new RETIAMMValueInfo<bool>(this, "HasMetrologicalEventLogResults");

            IsEventLogToBeRead = new RETIAMMValueInfo<bool>(this, "IsEventLogToBeRead");
            EventLogBookEntriesCount = new RETIAMMValueInfo<string>(this, "EventLogBookEntriesCount");
            EventLogLastDateTime = new RETIAMMValueInfo<string>(this, "EventLogLastDateTime");
            HasEventLogBookResults = new RETIAMMValueInfo<bool>(this, "HasEventLogBookResults");

            IsDailyLoadProfileToBeRead = new RETIAMMValueInfo<bool>(this, "IsDailyLoadProfileToBeRead");
            DailyLoadProfileEntriesCount = new RETIAMMValueInfo<string>(this, "DailyLoadProfileEntriesCount");
            DailyLoadProfileLastDateTime = new RETIAMMValueInfo<string>(this, "DailyLoadProfileLastDateTime");
            HasDailyLoadProfileResults = new RETIAMMValueInfo<bool>(this, "HasDailyLoadProfileResults");

            IsNotEnrolledListToBeRead = new RETIAMMValueInfo<bool>(this, "IsNotEnrolledListToBeRead");
            NotEnrolledListEntriesCount = new RETIAMMValueInfo<string>(this, "NotEnrolledListEntriesCount");
            NotEnrolledListLastDateTime = new RETIAMMValueInfo<string>(this, "NotEnrolledListLastDateTime");
            HasNotEnrolledListResults = new RETIAMMValueInfo<bool>(this, "HasNotEnrolledListResults");

            IsEnrolledListToBeRead = new RETIAMMValueInfo<bool>(this, "IsEnrolledListToBeRead");
            EnrolledListEntriesCount = new RETIAMMValueInfo<string>(this, "EnrolledListEntriesCount");
            EnrolledListLastDateTime = new RETIAMMValueInfo<string>(this, "EnrolledListLastDateTime");
            HasEnrolledListResults = new RETIAMMValueInfo<bool>(this, "HasEnrolledListResults");

            IsWhiteListToBeRead = new RETIAMMValueInfo<bool>(this, "IsWhiteListToBeRead");
            WhiteListEntriesCount = new RETIAMMValueInfo<string>(this, "WhiteListEntriesCount");
            WhiteListLastDateTime = new RETIAMMValueInfo<string>(this, "WhiteListLastDateTime");
            HasWhiteListResults = new RETIAMMValueInfo<bool>(this, "HasWhiteListResults");

            LoadDemographicsData();

            this.HeaderIcon = ResourcesHelper.ImageHeaderDataReadings;
            this.HeaderTitle = ResourcesHelper.FindResourceString("MenuItemReadings");
        }

        private void LoadDemographicsData()
        {
        }

        protected override void SetupValidations()
        {
            base.SetupValidations();
        }

        protected override bool CanProceed()
        {
            return IsMetrologicalEventLogToBeRead.Value
                 || IsEventLogToBeRead.Value
                 || IsDailyLoadProfileToBeRead.Value
                 || IsNotEnrolledListToBeRead.Value
                 || IsEnrolledListToBeRead.Value
                 || IsWhiteListToBeRead.Value;
        }

        protected override void Bind(Organizer organizer, IOrganizerRows activityDB)
        {
            base.Bind(organizer, activityDB);

            HeaderSubTitle = string.Format("{0}", organizer.IDTLL);

            IDevice device = WorkOrder.Device;
            Func<bool, string, string> buildSubTitle = (hasResults, lastDateTimeString) =>
                                                        hasResults ? string.Format("{0} {1}", ResourcesHelper.FindResourceString("UpTo"), lastDateTimeString)
                                                        : ResourcesHelper.FindResourceString("NoResultsFound");
            string dtLast;

            HasMetrologicalEventLogResults.SetValue(device.MetrologicalEventLogBookCaptureObjects.Value.With(x => x.Count > 0));
            MetrologicalEventLogBookEntriesCount.SetValue(device.MetrologicalEventLogBookCaptureObjects.Value.With(x => x.Count.ToStringNullIfZero()));
            dtLast = device.MetrologicalEventLogBookCaptureObjects.Value.With(y => y.LastOrDefault().With(x => x.UnixTime.ToLocalTime().AsFormattedDateTimeString()));
            MetrologicalEventLastDateTime.SetValue(buildSubTitle(HasMetrologicalEventLogResults.Value, dtLast));

            HasEventLogBookResults.SetValue(device.EventLogBookCaptureObjects.Value.With(x => x.Count > 0));
            EventLogBookEntriesCount.SetValue(device.EventLogBookCaptureObjects.Value.With(x => x.Count.ToStringNullIfZero()));
            dtLast = device.EventLogBookCaptureObjects.Value.With(y => y.LastOrDefault().With(x => x.UnixTime.ToLocalTime().AsFormattedDateTimeString()));
            EventLogLastDateTime.SetValue(buildSubTitle(HasEventLogBookResults.Value, dtLast));

            HasDailyLoadProfileResults.SetValue(device.DailyLoadProfileCaptureObjects.Value.With(x => x.Count > 0));
            DailyLoadProfileEntriesCount.SetValue(device.DailyLoadProfileCaptureObjects.Value.With(x => x.Count.ToStringNullIfZero()));
            dtLast = device.DailyLoadProfileCaptureObjects.Value.With(y => y.LastOrDefault().With(x => x.UnixTime.ToLocalTime().AsFormattedDateTimeString()));
            DailyLoadProfileLastDateTime.SetValue(buildSubTitle(HasDailyLoadProfileResults.Value, dtLast));

            HasNotEnrolledListResults.SetValue(device.NotEnrolledDetectedListCaptureObjects.Value.With(x => x.Count > 0));
            NotEnrolledListEntriesCount.SetValue(device.NotEnrolledDetectedListCaptureObjects.Value.With(x => x.Count.ToStringNullIfZero()));
            dtLast = device.NotEnrolledDetectedListCaptureObjects.Value.With(y => y.LastOrDefault().With(x => x.FirstDetectedUnixTime.ToLocalTime().AsFormattedDateTimeString()));
            NotEnrolledListLastDateTime.SetValue(buildSubTitle(HasNotEnrolledListResults.Value, dtLast));

            HasEnrolledListResults.SetValue(device.EnrolledDetectedListCaptureObjects.Value.With(x => x.Count > 0));
            EnrolledListEntriesCount.SetValue(device.EnrolledDetectedListCaptureObjects.Value.With(x => x.Count.ToStringNullIfZero()));
            dtLast = device.EnrolledDetectedListCaptureObjects.Value.With(y => y.LastOrDefault().With(x => x.FirstDetectedUnixTime.ToLocalTime().AsFormattedDateTimeString()));
            EnrolledListLastDateTime.SetValue(buildSubTitle(HasEnrolledListResults.Value, dtLast));

            HasWhiteListResults.SetValue(device.WhiteListCaptureObjects.Value.With(x => x.Count > 0));
            WhiteListEntriesCount.SetValue(device.WhiteListCaptureObjects.Value.With(x => x.Count.ToStringNullIfZero()));
            dtLast = device.WhiteListCaptureObjects.Value.With(y => y.LastOrDefault().With(x => x.FirstDetectedUnixTime.ToLocalTime().AsFormattedDateTimeString()));
            WhiteListLastDateTime.SetValue(buildSubTitle(HasWhiteListResults.Value, dtLast));

            HasResults.SetValue(HasAtLeastOneResult());

            FillMissingBOValuesWithDeviceValues();

            Validate();
        }

        protected override bool HasAtLeastOneResult()
        {
            return HasMetrologicalEventLogResults.Value
                    || HasEventLogBookResults.Value
                    || HasDailyLoadProfileResults.Value
                    || HasNotEnrolledListResults.Value
                     || HasEnrolledListResults.Value
                     || HasWhiteListResults.Value;
        }

        protected override void FillMissingBOValuesWithDeviceValues()
        {
            base.FillMissingBOValuesWithDeviceValues();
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

            IDeviceValues values = this.Activity.ValuesForWriting;
            IDevice device = WorkOrder.Device;

            values.IsMetrologicalLogToBeDownloaded.SetValue(IsMetrologicalEventLogToBeRead.Value);
            values.IsEventLogToBeDownloaded.SetValue(IsEventLogToBeRead.Value);
            values.IsDailyLoadProfileToBeDownloaded.SetValue(IsDailyLoadProfileToBeRead.Value);
            values.IsNotEnrolledListToBeDownloaded.SetValue(IsNotEnrolledListToBeRead.Value);
            values.IsEnrolledListToBeDownloaded.SetValue(IsEnrolledListToBeRead.Value);
            values.IsWhiteListToBeDownloaded.SetValue(IsWhiteListToBeRead.Value);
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

        public RETIAMMValueInfo<bool> IsMetrologicalEventLogToBeRead { get; protected set; }
        public RETIAMMValueInfo<string> MetrologicalEventLogBookEntriesCount { get; protected set; }
        public RETIAMMValueInfo<string> MetrologicalEventLastDateTime { get; protected set; }
        public RETIAMMValueInfo<bool> HasMetrologicalEventLogResults { get; protected set; }

        public RETIAMMValueInfo<bool> IsEventLogToBeRead { get; protected set; }
        public RETIAMMValueInfo<string> EventLogBookEntriesCount { get; protected set; }
        public RETIAMMValueInfo<string> EventLogLastDateTime { get; protected set; }
        public RETIAMMValueInfo<bool> HasEventLogBookResults { get; protected set; }

        public RETIAMMValueInfo<bool> IsDailyLoadProfileToBeRead { get; protected set; }
        public RETIAMMValueInfo<string> DailyLoadProfileEntriesCount { get; protected set; }
        public RETIAMMValueInfo<string> DailyLoadProfileLastDateTime { get; protected set; }
        public RETIAMMValueInfo<bool> HasDailyLoadProfileResults { get; protected set; }

        public RETIAMMValueInfo<bool> IsNotEnrolledListToBeRead { get; protected set; }
        public RETIAMMValueInfo<string> NotEnrolledListEntriesCount { get; protected set; }
        public RETIAMMValueInfo<string> NotEnrolledListLastDateTime { get; protected set; }
        public RETIAMMValueInfo<bool> HasNotEnrolledListResults { get; protected set; }

        public RETIAMMValueInfo<bool> IsEnrolledListToBeRead { get; protected set; }
        public RETIAMMValueInfo<string> EnrolledListEntriesCount { get; protected set; }
        public RETIAMMValueInfo<string> EnrolledListLastDateTime { get; protected set; }
        public RETIAMMValueInfo<bool> HasEnrolledListResults { get; protected set; }

        public RETIAMMValueInfo<bool> IsWhiteListToBeRead { get; protected set; }
        public RETIAMMValueInfo<string> WhiteListEntriesCount { get; protected set; }
        public RETIAMMValueInfo<string> WhiteListLastDateTime { get; protected set; }
        public RETIAMMValueInfo<bool> HasWhiteListResults { get; protected set; }

        public RelayCommand ShowMetrologicalEventLogCommand { get; protected set; }

        public RelayCommand ShowEventLogViewCommand { get; protected set; }

        public RelayCommand ShowDailyLoadProfileViewCommand { get; protected set; }

        public RelayCommand ShowNotEnrolledViewCommand { get; protected set; }

        public RelayCommand ShowEnrolledViewCommand { get; protected set; }

        public RelayCommand ShowWhiteListViewCommand { get; protected set; }

        public void ShowMetrologicalEventLogView()
        {
            try
            {
                using (MetrologicalEventLogViewModel vmMetrologicalEventLog = new MetrologicalEventLogViewModel(null, null, this.WorkOrder))
                {
                    WindowHelper.ShowDialog<MetrologicalEventLogView, MetrologicalEventLogViewModel>(vmMetrologicalEventLog);
                }
            }
            catch (Exception ex)
            {
                TULogger.WriteError(ex);
                MessageBoxEx.ShowError(ex);
            }
        }

        public void ShowEventLogView()
        {
            try
            {
                using (EventLogViewModel vmEventLog = new EventLogViewModel(null, null, this.WorkOrder))
                {
                    WindowHelper.ShowDialog<EventLogView, EventLogViewModel>(vmEventLog);
                }
            }
            catch (Exception ex)
            {
                TULogger.WriteError(ex);
                MessageBoxEx.ShowError(ex);
            }
        }

        public void ShowDailyLoadProfileView()
        {
            try
            {
                using (DailyLoadProfileViewModel vmDailyLoadProfile = new DailyLoadProfileViewModel(null, null, this.WorkOrder))
                {
                    WindowHelper.ShowDialog<DailyLoadProfileReadingsView, DailyLoadProfileViewModel>(vmDailyLoadProfile);
                }
            }
            catch (Exception ex)
            {
                TULogger.WriteError(ex);
                MessageBoxEx.ShowError(ex);
            }
        }

        public void ShowNotEnrolledDetectedListView()
        {
            try
            {
                using (EnrollingDetectedListViewModel vmEnrollingDetectedList = new EnrollingDetectedListViewModel(null, null, this.WorkOrder, this.WorkOrder.Device.NotEnrolledDetectedListCaptureObjects.Value))
                {
                    string enrollingTitle = ResourcesHelper.FindResourceString("NotEnrolledDetectedList");
                    vmEnrollingDetectedList.HeaderTitle = enrollingTitle;
                    vmEnrollingDetectedList.ContentTitle.SetValue(enrollingTitle);
                    WindowHelper.ShowDialog<EnrollingDetectedListView, EnrollingDetectedListViewModel>(vmEnrollingDetectedList);
                }
            }
            catch (Exception ex)
            {
                TULogger.WriteError(ex);
                MessageBoxEx.ShowError(ex);
            }
        }

        public void ShowEnrolledDetectedListView()
        {
            try
            {
                using (EnrollingDetectedListViewModel vmEnrollingDetectedList = new EnrollingDetectedListViewModel(null, null, this.WorkOrder, this.WorkOrder.Device.EnrolledDetectedListCaptureObjects.Value))
                {
                    string enrollingTitle = ResourcesHelper.FindResourceString("EnrolledDetectedList");
                    vmEnrollingDetectedList.HeaderTitle = enrollingTitle;
                    vmEnrollingDetectedList.ContentTitle.SetValue(enrollingTitle);
                    WindowHelper.ShowDialog<EnrollingDetectedListView, EnrollingDetectedListViewModel>(vmEnrollingDetectedList);
                }
            }
            catch (Exception ex)
            {
                TULogger.WriteError(ex);
                MessageBoxEx.ShowError(ex);
            }
        }

        public void ShowWhiteListView()
        {
            try
            {
                using (EnrollingDetectedListViewModel vmEnrollingDetectedList = new EnrollingDetectedListViewModel(null, null, this.WorkOrder, this.WorkOrder.Device.WhiteListCaptureObjects.Value))
                {
                    string enrollingTitle = ResourcesHelper.FindResourceString("WhiteList");
                    vmEnrollingDetectedList.HeaderTitle = enrollingTitle;
                    vmEnrollingDetectedList.ContentTitle.SetValue(enrollingTitle);
                    WindowHelper.ShowDialog<EnrollingDetectedListView, EnrollingDetectedListViewModel>(vmEnrollingDetectedList);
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

            ShowMetrologicalEventLogCommand = new RelayCommand(() => ShowMetrologicalEventLogView(), () => WorkOrder.Device.MetrologicalEventLogBookCaptureObjects.Value.With(x => x.Count > 0));
            ShowEventLogViewCommand = new RelayCommand(() => ShowEventLogView(), () => WorkOrder.Device.EventLogBookCaptureObjects.Value.With(x => x.Count > 0));
            ShowDailyLoadProfileViewCommand = new RelayCommand(() => ShowDailyLoadProfileView(), () => WorkOrder.Device.DailyLoadProfileCaptureObjects.Value.With(x => x.Count > 0));
            ShowNotEnrolledViewCommand = new RelayCommand(() => ShowNotEnrolledDetectedListView(), () => WorkOrder.Device.NotEnrolledDetectedListCaptureObjects.Value.With(x => x.Count > 0));
            ShowEnrolledViewCommand = new RelayCommand(() => ShowEnrolledDetectedListView(), () => WorkOrder.Device.EnrolledDetectedListCaptureObjects.Value.With(x => x.Count > 0));
            ShowWhiteListViewCommand = new RelayCommand(() => ShowWhiteListView(), () => WorkOrder.Device.WhiteListCaptureObjects.Value.With(x => x.Count > 0));
        }
    }
}