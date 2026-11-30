using RETIAMM.BL.WorkOrder;
using RETIAMM.Common;
using RETIAMM.Common.Events;
using RETIAMM.Common.Extensions;
using RETIAMM.Common.Helpers;
using RETIAMM.Common.IValue;
using RETIAMM.Common.Observable;
using RETIAMM.Contracts.Devices;
using RETIAMM.Contracts.IValue;
using RETIAMM.CustomUI;
using RETIAMM.Extensions;
using RETIAMM.Resources;
using System;
using System.Collections.Generic;
using System.Linq;

namespace RETIAMM.Device.Controls.WakeUp
{
    public class PushSchedulerExecutionTimeViewModel : RETIAMMViewModelBase
    {
        private DeviceValueInfo<PushSchedulerExecutionTime> _originalValue;

        public PushSchedulerExecutionTimeViewModel()
            : this(null, null, null, null)
        {
        }

        public PushSchedulerExecutionTimeViewModel(RETIAMMViewModelBase parent, string propertyName, string scheduleEnabledHeader, BLWorkOrder workOrder)
            : base(parent, propertyName, validateAfterUILoaded: false)
        {
            ScheduleEnabledHeader = scheduleEnabledHeader;
            Initialize();
            Bind(workOrder);
            AcceptChanges();
        }

        protected override void Initialize()
        {
            _originalValue = new DeviceValueInfo<PushSchedulerExecutionTime>(this, "DevicePushSchedulerExecutionTime");
            _originalValue.Value = new PushSchedulerExecutionTime();

            IsScheduleEnabled = new RETIAMMValueInfo<bool>(this, "IsScheduleEnabled");
            IsScheduleEnabled.ValueChanged += (new EventHandler<EventArgs>(IsScheduleEnabled_ValueChanged)).MakeWeak(eh => IsScheduleEnabled.ValueChanged -= eh);
            IsScheduleEnabled.ValueChanged += (new EventHandler<EventArgs>(AwakeningTime_ValueChanged)).MakeWeak(eh => IsScheduleEnabled.ValueChanged -= eh);

            SelectedYear = new RETIAMMValueInfo<KVPair<uint?, string>>(this, "SelectedYear");
            SelectedYear.ValueChanged += (new EventHandler<EventArgs>(AwakeningTime_ValueChanged)).MakeWeak(eh => SelectedYear.ValueChanged -= eh);

            SelectedMonthName = new RETIAMMValueInfo<KVPair<uint?, string>>(this, "SelectedMonthName");
            SelectedMonthName.ValueChanged += (new EventHandler<EventArgs>(AwakeningTime_ValueChanged)).MakeWeak(eh => SelectedMonthName.ValueChanged -= eh);

            SelectedDayOfMonth = new RETIAMMValueInfo<KVPair<uint?, string>>(this, "SelectedDayOfMonth");
            SelectedDayOfMonth.ValueChanged += (new EventHandler<EventArgs>(AwakeningTime_ValueChanged)).MakeWeak(eh => SelectedDayOfMonth.ValueChanged -= eh);

            SelectedDayOfWeek = new RETIAMMValueInfo<KVPair<uint?, string>>(this, "SelectedDayOfWeek");
            SelectedDayOfWeek.ValueChanged += (new EventHandler<EventArgs>(AwakeningTime_ValueChanged)).MakeWeak(eh => SelectedDayOfWeek.ValueChanged -= eh);

            AwakeningTime1 = new RETIAMMValueInfo<TimeSpan?>(this, "AwakeningTime1");
            AwakeningTime1.ValueChanged += (new EventHandler<EventArgs>(AwakeningTime_ValueChanged)).MakeWeak(eh => AwakeningTime1.ValueChanged -= eh);

            AwakeningTimeChange = new RETIAMMValueInfo<bool>(this, FormatValidationPropertyWithParentPropertyName("AwakeningTimeChange"));
            AwakeningTimeChange.UpdateToolTipErrorPlacementMode(System.Windows.Controls.Primitives.PlacementMode.Right);

            LoadDemographicsData();
        }

        private void LoadDemographicsData()
        {
            YearEntries = ObservableCollectionsHelper.UIPushSchedulerSettingsYears();
            MonthNames = ObservableCollectionsHelper.UIPushSchedulerSettingsMonthNames();
            DaysInMonth = ObservableCollectionsHelper.UIPushSchedulerSettingsDaysInMonth();
            DayOfWeekNames = ObservableCollectionsHelper.UIPushSchedulerSettingsDayOfWeekNames();
        }

        public void SetupValidations(RETIAMMViewModelBase context, IDeviceValue<PushSchedulerExecutionTime> deviceValue, Func<bool> isSupported)
        {
            this.AddValidationForSchedulePushSettings(context, deviceValue, isSupported);
        }

        private void Bind(BLWorkOrder workOrder)
        {
            base.Bind();

            WorkOrder = workOrder;

            Validate();
        }

        private void IsScheduleEnabled_ValueChanged(object sender, EventArgs e)
        {
            if (!MaskedChanges && !IsScheduleEnabled.Value)
            {
                _originalValue.Value = new PushSchedulerExecutionTime();
                Bind(_originalValue);
            }
        }

        public void Bind(IValueInfo<PushSchedulerExecutionTime> deviceValue)
        {
            _originalValue.GetValuesFrom(deviceValue);

            BindSelectedYear(_originalValue.Value.With(x => x.Year));
            SelectedMonthName.SetValue(MonthNames.FirstOrDefault(x => x.Key == _originalValue.Value.With(z => z.Month)));
            SelectedDayOfMonth.SetValue(DaysInMonth.FirstOrDefault(x => x.Key == _originalValue.Value.With(z => z.DayOfMonth)));
            SelectedDayOfWeek.SetValue(DayOfWeekNames.FirstOrDefault(x => x.Key == _originalValue.Value.With(z => z.DayOfWeek)));
            AwakeningTime1.SetValue(_originalValue.Value.With(x => x.AwakeningTime));

            using (MaskChanges())
            {
                var isPushChedulerExecutionTimeValid = _originalValue.Value.With(x => x.IsValid());
                IsScheduleEnabled.SetValue(isPushChedulerExecutionTimeValid);
            }

            Validate();
        }

        private void BindSelectedYear(uint? selectedYear)
        {
            SelectedYear.SetValue(YearEntries.FirstOrDefault(x => x.Key == selectedYear));

            if (SelectedYear.Value == null && selectedYear != null)
            {
                string otherYear = string.Format(ResourcesHelper.FindResourceString("OtherYearFormat"), selectedYear);

                YearEntries.Add(new KVPair<uint?, string>(selectedYear, otherYear));

                SelectedYear.SetValue(YearEntries.LastOrDefault());
            }
        }

        private void AwakeningTime_ValueChanged(object sender, EventArgs e)
        {
            if (!MaskedChanges)
            {
                try
                {
                    using (MaskChanges())
                        AwakeningTimeChange.SetValue(!AwakeningTimeChange.Value);
                }
                catch (Exception ex)
                {
                    TULogger.WriteError(ex);
                    MessageBoxEx.ShowError(ex);
                }
            }
        }

        public PushSchedulerExecutionTime GetValueIfEnabled()
        {
            if (IsScheduleEnabled.Value)
            {
                PushSchedulerExecutionTime value = new PushSchedulerExecutionTime();
                //value.Year = SelectedYear.With(x => x.Value).With(x => x.Key);
                //value.Month = SelectedMonthName.With(x => x.Value).With(x => x.Key);
                value.Year = 0;
                value.Month = 0;
                value.DayOfMonth = SelectedDayOfMonth.With(x => x.Value).With(x => x.Key);
                value.DayOfWeek = SelectedDayOfWeek.With(x => x.Value).With(x => x.Key);
                value.AwakeningTime = AwakeningTime1.Value;

                return value;
            }
            else
                return null;
        }

        public string ScheduleEnabledHeader { get; protected set; }

        public BLWorkOrder WorkOrder { get; set; }

        public RETIAMMValueInfo<bool> IsScheduleEnabled { get; protected set; }

        public ObservableCollectionEx<KVPair<uint?, string>> YearEntries { get; protected set; }

        public RETIAMMValueInfo<KVPair<uint?, string>> SelectedYear { get; protected set; }

        public ObservableCollectionEx<KVPair<uint?, string>> MonthNames { get; protected set; }

        public RETIAMMValueInfo<KVPair<uint?, string>> SelectedMonthName { get; protected set; }

        public ObservableCollectionEx<KVPair<uint?, string>> DaysInMonth { get; protected set; }

        public RETIAMMValueInfo<KVPair<uint?, string>> SelectedDayOfMonth { get; protected set; }

        public ObservableCollectionEx<KVPair<uint?, string>> DayOfWeekNames { get; protected set; }

        public RETIAMMValueInfo<KVPair<uint?, string>> SelectedDayOfWeek { get; protected set; }

        public RETIAMMValueInfo<TimeSpan?> AwakeningTime1 { get; protected set; }

        public List<RETIAMMValueInfo<TimeSpan?>> AwakeningTimes { get; set; }

        public RETIAMMValueInfo<bool> AwakeningTimeChange { get; protected set; }
    }
}