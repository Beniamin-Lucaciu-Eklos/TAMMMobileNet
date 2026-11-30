using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Windows.Media;
using RETIAMM.Common;
using RETIAMM.Common.Events;
using RETIAMM.CustomUI;
using RETIAMM.MVVM.Commands;
using RETIAMM.Contracts.Devices;
using System.Windows.Threading;
using RETIAMM.MVVM.Helpers;

namespace RETIAMM.Device.Controls.General
{
    public class CrossCallDialogViewModel : RETIAMMViewModelBase
    {
        private DispatcherTimer _tmrDateNow;
        public CrossCallDialogViewModel()
            : this(null, null)
        {

        }
        public CrossCallDialogViewModel(RETIAMMViewModelBase parent, string propertyName)
            : base(parent, propertyName, validateAfterUILoaded: false)
        {
            try
            {
                Initialize();

                Bind();
                CreateCommands();
                EnsureMenuItems();
                AcceptChanges();
            }
            catch (Exception ex)
            {
                TULogger.WriteError(ex);
                MessageBoxEx.ShowError(ex);
            }
        }

        protected override void Initialize()
        {
            crossCallReceived = new CrossCallReceived();
            _tmrDateNow = new DispatcherTimer();
            _tmrDateNow.Interval = TimeSpan.FromSeconds(1);
            _tmrDateNow.Tick += new EventHandler(TmrDateNow_Tick);

            ServerAddress = new RETIAMMValueInfo<string>(this, "ServerAddress");
            Statistics = new RETIAMMValueInfo<string>(this, "Statistics");
            CircleServerBackgroundColor = new RETIAMMValueInfo<SolidColorBrush>(this, "CircleServerBackgroundColor");
            CircleRXBackgroundColor = new RETIAMMValueInfo<SolidColorBrush>(this, "CircleRXBackgroundColor");
            CircleTXBackgroundColor = new RETIAMMValueInfo<SolidColorBrush>(this, "CircleTXBackgroundColor");
        }

        private CrossCallReceived crossCallReceived;
        private bool _toogleRxTx;
        private Random random = new Random();
        private void TmrDateNow_Tick(object sender, EventArgs e)
        {
            int nextRandomNumber = random.Next(1, 4);

            if (nextRandomNumber == 1)
                crossCallReceived.NetStatus = NetStatus.Connecting;
            else if (nextRandomNumber == 2)
                crossCallReceived.NetStatus = NetStatus.Disconnected;
            else if (nextRandomNumber == 3)
                crossCallReceived.NetStatus = NetStatus.Connected;
            else
                crossCallReceived.NetStatus = NetStatus.Disconnected;

            _toogleRxTx = !_toogleRxTx;
            crossCallReceived.IsLedRxOn = _toogleRxTx;
            crossCallReceived.IsLedTxOn = !_toogleRxTx;

            crossCallReceived.ServerAddress = string.Format("ServerAddress miliseconds elapsed {0}", DateTime.Now.Millisecond);
            crossCallReceived.Statistics = string.Format("Statistics miliseconds elapsed  {0}", DateTime.Now.Millisecond);

            AppDispatcher.Invoke(new Action(() =>
            {
                Bind(crossCallReceived);
            }));
        }

        private void LoadDemographicsData()
        {
        }

        protected override void Bind()
        {
            base.Bind();

            _tmrDateNow.Start();

            Validate();
        }

        private void Bind(CrossCallReceived crossCallReceived)
        {
            SetLedServerBackgroundBrush(crossCallReceived.NetStatus);
            SetLedBackground(CircleRXBackgroundColor, crossCallReceived.IsLedRxOn);
            SetLedBackground(CircleTXBackgroundColor, crossCallReceived.IsLedTxOn);

            ServerAddress.SetValue(crossCallReceived.ServerAddress);
            Statistics.SetValue(crossCallReceived.Statistics);
        }

        private void SetLedServerBackgroundBrush(NetStatus netStatus)
        {
            switch (netStatus)
            {
                case NetStatus.Connecting:
                    CircleServerBackgroundColor.SetValue(ResourcesHelper.FindResourceAs<SolidColorBrush>("AndroidYellow"));
                    break;
                case NetStatus.Connected:
                    CircleServerBackgroundColor.SetValue(ResourcesHelper.FindResourceAs<SolidColorBrush>("AndroidGreen"));
                    break;
                case NetStatus.Disconnected:
                    CircleServerBackgroundColor.SetValue(ResourcesHelper.FindResourceAs<SolidColorBrush>("DeviceErrorBrush"));
                    break;
                default:
                    CircleServerBackgroundColor.SetValue(ResourcesHelper.FindResourceAs<SolidColorBrush>("DeviceErrorBrush"));
                    break;
            }
        }

        private void SetLedBackground(RETIAMMValueInfo<SolidColorBrush> ledSolidColorBrush, bool isOn)
        {
            SolidColorBrush backgroundSolidColorBrush = isOn ? ResourcesHelper.FindResourceAs<SolidColorBrush>("AndroidOrange") : ResourcesHelper.FindResourceAs<SolidColorBrush>("AndroidGrey");

            ledSolidColorBrush.SetValue(backgroundSolidColorBrush);
        }

        private void PerformCancel()
        {
            try
            {
                _tmrDateNow.Stop();
                RaiseCloseRequest(RETIAMM.MVVM.Views.CloseViewResult.Cancel);
            }
            catch (Exception ex)
            {
                TULogger.WriteError(ex);
                MessageBoxEx.ShowError(ex);
            }
        }

        public RETIAMMValueInfo<string> ServerAddress { get; protected set; }
        public RETIAMMValueInfo<string> Statistics { get; protected set; }

        public RETIAMMValueInfo<SolidColorBrush> CircleServerBackgroundColor { get; protected set; }

        public RETIAMMValueInfo<SolidColorBrush> CircleRXBackgroundColor { get; protected set; }

        public RETIAMMValueInfo<SolidColorBrush> CircleTXBackgroundColor { get; protected set; }

        public RelayCommand CancelCommand { get; private set; }

        protected override void CreateCommands()
        {
            base.CreateCommands();

            CancelCommand = new RelayCommand(() => PerformCancel());
        }
    }
}
