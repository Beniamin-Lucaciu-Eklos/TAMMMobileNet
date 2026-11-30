using RETIAMM.Common;
using RETIAMM.Common.Apm;
using RETIAMM.Common.Extensions;
using RETIAMM.Contracts.Devices;
using RETIAMM.Contracts.MDMServiceAMMReference;
using RETIAMM.Contracts.Services;
using RETIAMM.CustomUI;
using RETIAMM.MVVM.Commands;
using RETIAMM.MVVM.Helpers;
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Text;
using System.Threading;
using System.Windows.Media;
using System.Windows.Threading;

namespace RETIAMM.Device.ViewModels
{
    public class LastDeviceConnectionWithSACViewModel : RETIAMMViewModelBase
    {
        private const int DefaultPollWebServiceIntervalMsecs = 5000;
        private IDevice _device;
        private WebServicePoller _poller;

        public LastDeviceConnectionWithSACViewModel(RETIAMMViewModelBase parent, string propertyName, IDevice device)
            : base(parent, propertyName, false)
        {
            _device = device;
            Initialize();
            CreateCommands();
            Bind();
        }

        protected override void Initialize()
        {
            LastConnectionWithSACDateTime = new DeviceValueInfo<string>(this, "LastConnectionWithSACDateTime");
            _poller = new WebServicePoller(this, DefaultPollWebServiceIntervalMsecs);
        }

        protected override void Bind()
        {
            base.Bind();

            AppDispatcher.BeginInvoke(new Action(() =>
            {
                try
                {
                    _poller.Play();
                }
                catch (Exception ex)
                {
                    TULogger.WriteError(ex);
                    //intentionally not rethrown
                }
            }), DispatcherPriority.Loaded);
        }

        public DeviceValueInfo<string> LastConnectionWithSACDateTime { get; protected set; }

        public RelayCommand CloseCommand { get; protected set; }

        private void UpdateInfo(string description, bool inError)
        {
            AppDispatcher.Invoke(new Action(() =>
            {
                LastConnectionWithSACDateTime.Behavior.Description = description;
                if (!inError)
                {
                    LastConnectionWithSACDateTime.Behavior.Background = ResourcesHelper.ReadOnlyBrush;
                    LastConnectionWithSACDateTime.Behavior.Foreground = new SolidColorBrush(Colors.Black);
                }
                else
                {
                    LastConnectionWithSACDateTime.Behavior.Background = ResourcesHelper.DeviceErrorBrush;
                    LastConnectionWithSACDateTime.Behavior.Foreground = new SolidColorBrush(Colors.White);
                }
            }));
        }

        protected override void CreateCommands()
        {
            base.CreateCommands();

            CloseCommand = new RelayCommand(() => PerformClose());
        }

        private void PerformClose()
        {
            try
            {
                RaiseCloseRequest(MVVM.Views.CloseViewResult.OK);
            }
            catch (Exception ex)
            {
                TULogger.WriteError(ex);
                MessageBoxEx.ShowError(ex);
            }
        }

        public override void Dispose()
        {
            base.Dispose();
            _poller.Pause(2000);
            _poller.Dispose();
        }

        private class WebServicePoller : SchedulerBase
        {
            private LastDeviceConnectionWithSACViewModel _parent;
            private int _intervalMsecs;

            public WebServicePoller(LastDeviceConnectionWithSACViewModel parent, int intervalMsecs)
            {
                _parent = parent;
                _intervalMsecs = intervalMsecs;
            }

            protected override void DoScheduledWork()
            {
                try
                {
                    WebServiceOutcome<MDMCollegamento[]> outcome;

                    _parent.ShowLoadingIndicator();

                    using (IAMMServiceProxy svcAMM = App.CreateAMMService())
                    {
                        outcome = svcAMM.GetElencoCollegamentiOdierni(_parent._device, true);
                    }

                    if (outcome.Outcome == DataOutcomes.Success)
                    {
                        MDMCollegamento lastConnection = outcome.Result.With(x => x.FirstOrDefault());

                        if (lastConnection != null)
                        {
                            string format = "G";
                            _parent.UpdateInfo(lastConnection.Data.ToString(format), false);
                        }
                        else
                        {
                            _parent.UpdateInfo(ResourcesHelper.FindResourceString("NoDeviceConnectionToSACReceived"), false);
                        }
                    }
                    else
                    {
                        _parent.UpdateInfo(ResourcesHelper.FindResourceString("UnableToConnectToWebService"), true);
                    }

                    _parent.HideLoadingIndicator();
                }
                catch (Exception ex)
                {
                    TULogger.WriteError(ex);
                    try
                    {
                        _parent.UpdateInfo(ex.Message, true);
                    }
                    catch
                    {
                        //intentionally empty
                    }
                }
            }

            public override string Caller { get { return "WEB SERVICE POLLER"; } }

            protected override int GetIntervalMsecs()
            {
                return _intervalMsecs;
            }
        }
    }
}