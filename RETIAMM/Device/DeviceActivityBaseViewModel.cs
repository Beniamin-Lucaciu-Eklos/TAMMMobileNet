using RETIAMM.Extensions;
using RETIAMM.BL.Import;
using RETIAMM.BL.WorkOrder;
using RETIAMM.Commands;
using RETIAMM.Common;
using RETIAMM.Common.Extensions;
using RETIAMM.Common.Observable;
using RETIAMM.Contracts.Devices;
using RETIAMM.CustomUI;
using RETIAMM.Helpers;
using RETIAMM.MVVM.Commands;
using RETIAMM.MVVM.Menu;
using RETIAMM.Common.Events;
using System;
using System.Linq;
using System.Windows;
using RETIAMM.Contracts.Apm;
using RETIAMM.Contracts.WorkOrder;
using RETIAMM.WorkOrder;
using RETIAMM.MVVM.Helpers;

namespace RETIAMM.Device.ViewModels
{
    public abstract class DeviceActivityBaseViewModel : DeviceBaseViewModel
    {
        public DeviceActivityBaseViewModel(WorkOrderPerformViewModel parent, DeviceActivityCauses? activityCause, bool validateAfterUILoaded)
            : base(parent, parent.WorkOrder, validateAfterUILoaded)
        {
            Parent = parent;
            LoadActivity(activityCause);
        }

        private void LoadActivity(DeviceActivityCauses? activityCause)
        {
            Parent.HideActivityWarning();

            if (activityCause != null)
            {
                if (!WorkOrder.ExistsActivity(activityCause.Value))
                {
                    Activity = WorkOrder.CreateTemporaryActivity(activityCause.Value);
                }
                else
                {
                    Activity = WorkOrder[activityCause.Value];
                }

                if (Activity.DB.SDATE == null)
                    Activity.DB.SDATE = DateTime.Now;
            }
        }

        protected override void Bind()
        {
            Bind(WorkOrder.Organizer, Activity.With(x => x.DB));
        }

        protected virtual void Bind(Organizer organizer, IOrganizerRows activityDB)
        {
            base.Bind();

            ManageRefreshNeed();
        }

        public new WorkOrderPerformViewModel Parent { get; protected set; }

        public IDeviceActivity Activity { get; set; }

        public bool MustRefreshContent { get; protected set; }

        public virtual SequenceModelParam SequenceModelParamForReading()
        {
            return SequenceModelParam.SEQUENCE_DEFAULT;
        }

        protected virtual void ManageRefreshNeed()
        {
            //nothing to do here
        }

        public RelayCommand RefreshDeviceContentCommand { get; private set; }

        protected override void CreateCommands()
        {
            base.CreateCommands();

            RefreshDeviceContentCommand = new RelayCommand(() => Mediator.Instance.NotifyColleagues(App.MessageDeviceRefreshContent, true), () => true);
        }

        protected override ObservableCollectionEx<MenuItemViewModel> SetupChildMenuItems()
        {
            ObservableCollectionEx<MenuItemViewModel> childMenuItems = new ObservableCollectionEx<MenuItemViewModel>();

            RefreshContentMenuItem miRefreshContent = new RefreshContentMenuItem(RefreshDeviceContentCommand);
            childMenuItems.Add(miRefreshContent);

            return childMenuItems;
        }
    }
}