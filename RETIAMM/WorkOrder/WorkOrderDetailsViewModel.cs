using RETIAMM.BL.WorkOrder;
using RETIAMM.Common;
using RETIAMM.Common.Events;
using RETIAMM.Common.Observable;
using RETIAMM.Contracts.Devices;
using RETIAMM.Contracts.WorkOrder;
using RETIAMM.CustomUI;
using RETIAMM.Device;
using RETIAMM.MVVM.Commands;
using RETIAMM.MVVM.Helpers;
using RETIAMM.MVVM.Menu;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace RETIAMM.WorkOrder
{
    public class WorkOrderDetailsViewModel : RETIAMMViewModelBase
    {
        private BLWorkOrder _workOrder;

        public WorkOrderDetailsViewModel(RETIAMMViewModelBase parent, string propertyName, BLWorkOrder workOrder)
            : base(parent, propertyName, validateAfterUILoaded: false)
        {
            _workOrder = workOrder;
            Initialize();
            Bind();
            AcceptChanges();
        }

        protected override void Initialize()
        {
            Activities = new ObservableCollectionEx<IDeviceActivity>();
            CreateCommands();

            HeaderTitle = ResourcesHelper.FindResourceString("WorkOrderDetails");
            HeaderIcon = ResourcesHelper.ImageHeaderWorkOrderDetails;
        }

        public ObservableCollectionEx<IDeviceActivity> Activities { get; private set; }

        public RelayCommand CompleteCommand { get; private set; }

        protected override void Bind()
        {
            base.Bind();

            HeaderSubTitle = string.Format("{0}", _workOrder.Organizer.IDTLL);

            Activities.ClearAndAddRange(_workOrder.Activities);

            Validate();
        }

        protected override void CreateCommands()
        {
            base.CreateCommands();

            CompleteCommand = new RelayCommand(() => CompleteWorkOrder(), () => true);
        }

        private void CompleteWorkOrder()
        {
            try
            {
                if (!_workOrder.CanComplete())
                    throw new InvalidOperationException(ResourcesHelper.FindResourceString("CannotCompleteWorkOrder"));

                _workOrder.MoveToComplete(false);

                RaiseCloseRequest(MVVM.Views.CloseViewResult.ExitApplication);
            }
            catch (Exception ex)
            {
                TULogger.WriteError(ex);
                MessageBoxEx.ShowError(ex);
            }
        }
    }
}