using RETIAMM.Common;
using RETIAMM.Common.Events;
using RETIAMM.Common.IValue;
using RETIAMM.CustomUI;
using RETIAMM.MVVM.Helpers;
using ClientResources = RETIAMM.Resources.ResourcesHelper;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Windows.Threading;
using RETIAMM.MVVM.Commands;
using RETIAMM.Device.ViewModels;
using RETIAMM.MVVM.ViewModels;
using RETIAMM.Contracts.WorkOrder;

namespace RETIAMM.Device
{
    public class PendingActivityInProgressInfoViewModel : RETIAMMViewModelBase
    {
        private DispatcherTimer _tmrCountDown;
        private TimeSpan _tsRemaining;
        private bool _isActivityEndingCommandAllowed;

        public PendingActivityInProgressInfoViewModel()
            : base(null, null, validateAfterUILoaded: false)
        {
            Initialize();
        }

        protected override void Initialize()
        {
            _tmrCountDown = new DispatcherTimer();
            _tmrCountDown.Tick += Remaining_Tick;
            _tmrCountDown.Interval = TimeSpan.FromSeconds(1);

            IsActive = new ObservableValue<bool>("IsActive");
            Title = new ObservableValue<string>("Title");
            RemainingTimeFormatted = new ObservableValue<string>("RemainingTimeFormatted");
            EndingCommandDescription = new ObservableValue<string>("EndingCommandDescription");

            CreateCommands();
        }

        public void StartCountdown(PendingActivityProgressParams @params)
        {
            AppDispatcher.BeginInvoke(new Action(() =>
            {
                try
                {
                    Title.Value = @params.Title;
                    _tsRemaining = @params.RemainingTime;

                    _isActivityEndingCommandAllowed = @params.IsActivityEndingCommandAllowed;
                    EndingCommandDescription.Value = _isActivityEndingCommandAllowed
                                                        ? ClientResources.GetResourceString("PendingActivityInProgressEndNow")
                                                        : ClientResources.GetResourceString("Close");

                    ActivityViewModel = @params.ActivityViewModel;

                    _tmrCountDown.Start();
                    IsActive.Value = true;
                }
                catch (Exception ex)
                {
                    TULogger.WriteError(ex);
                    MessageBoxEx.ShowError(ex);
                }
            }));
        }

        public void StopCountdown()
        {
            AppDispatcher.BeginInvoke(new Action(() =>
            {
                try
                {
                    ActivityViewModel = null;

                    _tmrCountDown.Stop();
                    IsActive.Value = false;
                }
                catch (Exception ex)
                {
                    TULogger.WriteError(ex);
                    MessageBoxEx.ShowError(ex);
                }
            }));
        }

        private void Finish()
        {
            try
            {
                StopCountdown();

                if (_isActivityEndingCommandAllowed)
                    Mediator.Instance.NotifyColleagues(App.MessagePendingActivityEnd, false);
            }
            catch (Exception ex)
            {
                TULogger.WriteError(ex);
                MessageBoxEx.ShowError(ex);
            }
        }

        private void Remaining_Tick(object sender, EventArgs e)
        {
            try
            {
                TimeSpan nextTime = _tsRemaining.Subtract(TimeSpan.FromSeconds(1));
                if (nextTime.TotalSeconds >= 0)
                {
                    _tsRemaining = nextTime;
                    RemainingTimeFormatted.Value = FormatRemainingTime(_tsRemaining);
                }
                else
                    StopCountdown();
            }
            catch (Exception ex)
            {
                TULogger.WriteError(ex);
                //intentionally not rethrown nor notified
            }
        }

        private string FormatRemainingTime(TimeSpan tsRemaining)
        {
            string remainingTimeText = string.Format(ResourcesHelper.FindResourceString("PendingActivityInProgressRemainingTimeMask"),
                                                        tsRemaining.Hours, tsRemaining.Minutes, tsRemaining.Seconds);
            return remainingTimeText;
        }

        public IPendingCapable ActivityViewModel { get; set; }

        public ObservableValue<bool> IsActive { get; protected set; }

        public ObservableValue<string> Title { get; protected set; }

        public ObservableValue<string> RemainingTimeFormatted { get; protected set; }

        public ObservableValue<string> EndingCommandDescription { get; protected set; }

        public RelayCommand EndingCommand { get; protected set; }

        protected override void CreateCommands()
        {
            base.CreateCommands();

            EndingCommand = new RelayCommand(() => Finish());
        }

        public override void Dispose()
        {
            try
            {
                StopCountdown();
                base.Dispose();
            }
            catch (Exception ex)
            {
                TULogger.WriteError(ex);
                MessageBoxEx.ShowError(ex);
            }
        }
    }

    public class PendingActivityProgressParams
    {
        public PendingActivityProgressParams(string title, TimeSpan tsRemaining, bool isActivityEndingCommandAllowed, IPendingCapable vmActivity)
        {
            Title = title;
            RemainingTime = tsRemaining;
            IsActivityEndingCommandAllowed = isActivityEndingCommandAllowed;
            ActivityViewModel = vmActivity;
        }

        public IPendingCapable ActivityViewModel { get; set; }

        public string Title { get; private set; }

        public TimeSpan RemainingTime { get; private set; }

        public bool IsActivityEndingCommandAllowed { get; private set; }
    }
}