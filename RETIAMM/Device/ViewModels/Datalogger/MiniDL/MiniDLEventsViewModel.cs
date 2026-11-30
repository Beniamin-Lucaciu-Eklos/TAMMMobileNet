using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using RETIAMM.Common;
using RETIAMM.CustomUI;
using RETIAMM.Common.Observable;
using RETIAMM.MVVM.Commands;
using RETIAMM.Common.Extensions;
using RETIAMM.Contracts.Devices.Readings.Events;

namespace RETIAMM.Device.ViewModels.Datalogger
{
    public class MiniDLEventsViewModel : RETIAMMViewModelBase
    {
        private MiniDLEvents _events;

        public MiniDLEventsViewModel()
            : this(null, null, null)
        {
        }

        public MiniDLEventsViewModel(RETIAMMViewModelBase parent, string propertyName, MiniDLEvents events)
            : base(parent, propertyName, validateAfterUILoaded: false)
        {
            try
            {
                _events = events;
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
            Events = new ObservableCollectionEx<MiniDLEventModel>();
            this.SelectedEvent = new RETIAMMValueInfo<MiniDLEventModel>(this, "SelectedEvent");
        }

        protected override void Bind()
        {
            base.Bind();

            IEnumerable<MiniDLEventModel> events = _events.Records.Select(x => new MiniDLEventModel(x));
            Events.ClearAndAddRange(events.OrderByDescending(y=>y.DisplayDateTime));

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
            SelectedEvent.SetValue(null);
        }

        public ObservableCollectionEx<MiniDLEventModel> Events { get; protected set; }

        public RETIAMMValueInfo<MiniDLEventModel> SelectedEvent { get; protected set; }

        public RelayCommand CancelCommand { get; private set; }

        protected override void CreateCommands()
        {
            base.CreateCommands();

            CancelCommand = new RelayCommand(() => PerformCancel());
        }
    }
}