using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using RETIAMM.Common;
using RETIAMM.CustomUI;
using RETIAMM.Common.Observable;
using RETIAMM.MVVM.Commands;
using RETIAMM.Common.Extensions;
using RETIAMM.Contracts.Devices.Readings.Alarms;

namespace RETIAMM.Device.ViewModels.Datalogger
{
    public class MiniDLAlarmsViewModel : RETIAMMViewModelBase
    {
        private MiniDLAlarms _alarms;

        public MiniDLAlarmsViewModel()
            : this(null, null, null)
        {
        }

        public MiniDLAlarmsViewModel(RETIAMMViewModelBase parent, string propertyName, MiniDLAlarms alarms)
            : base(parent, propertyName, validateAfterUILoaded: false)
        {
            try
            {
                _alarms = alarms;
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
            Alarms = new ObservableCollectionEx<MiniDLAlarmModel>();
            this.SelectedAlarm = new RETIAMMValueInfo<MiniDLAlarmModel>(this, "SelectedAlarm");
        }

        protected override void Bind()
        {
            base.Bind();

            IEnumerable<MiniDLAlarmModel> alarms = _alarms.Records.Select(x => new MiniDLAlarmModel(x));
            Alarms.ClearAndAddRange(alarms.OrderByDescending(x => x.DisplayDateTime));

            Validate();
        }

        private void PerformCancel()
        {
            try
            {
                ClearContent();
                RaiseCloseRequest(RETIAMM.MVVM.Views.CloseViewResult.Cancel);
            }
            catch (Exception ex)
            {
                TULogger.WriteError(ex);
                MessageBoxEx.ShowError(ex);
            }
        }

        private void ClearContent()
        {
            SelectedAlarm.SetValue(null);
        }

        public ObservableCollectionEx<MiniDLAlarmModel> Alarms { get; protected set; }

        public RETIAMMValueInfo<MiniDLAlarmModel> SelectedAlarm { get; protected set; }

        public RelayCommand CancelCommand { get; private set; }

        protected override void CreateCommands()
        {
            base.CreateCommands();

            CancelCommand = new RelayCommand(() => PerformCancel());
        }
    }
}