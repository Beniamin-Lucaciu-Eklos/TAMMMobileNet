using RETIAMM.BL.WorkOrder;
using RETIAMM.Common;
using RETIAMM.Common.Events;
using RETIAMM.Contracts.Comm.Layers;
using RETIAMM.Contracts.Devices;
using RETIAMM.CustomUI;
using RETIAMM.MVVM.Views;
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Text;
using RETIAMM.Common.Extensions;
using System.Windows.Threading;

namespace RETIAMM.Device
{
    public abstract class DeviceBaseViewModel : RETIAMMViewModelBase, IDeviceAttachService
    {
        public event EventHandler<DeviceAttachEventArgs> DeviceAttached;

        public DeviceBaseViewModel(RETIAMMViewModelBase parent, BLWorkOrder workOrder, bool validateAfterUILoaded)
            : base(parent, null, validateAfterUILoaded)
        {
            WorkOrder = workOrder;
            AppDispatcher.BeginInvoke(DispatcherPriority.Normal, new Action(() =>
            {
                OnDeviceAttached();
            }));
        }

        protected override void Bind()
        {
            base.Bind();

            CommProfile = WorkOrder.Organizer.Model.CommProfile.Value;
            //MustRefreshContent = WorkOrder.Device.MustBeRefreshedFor(ActivityForReading().Sequence);
        }

        private BLWorkOrder _workOrder;
        public BLWorkOrder WorkOrder
        {
            get { return _workOrder; }
            set { _workOrder = value; OnPropertyChanged(() => WorkOrder); }
        }
        
        [MediatorMessageSink(App.MessageDeviceContentChanged)]
        public void OnNotifyDeviceContentChanged(bool isCommand)
        {
            AppDispatcher.BeginInvoke(new Action(() =>
            {
                try
                {
                    RaiseDeviceContentChanged();
                }
                catch (Exception ex)
                {
                    TULogger.WriteError(ex);
                    MessageBoxEx.ShowError(ex);
                }
            }));
        }

        protected void RaiseDeviceContentChanged()
        {
            OnDeviceContentChanged();
        }

        protected abstract void OnDeviceContentChanged();

        CommunicationProfile _commProfile;
        public CommunicationProfile CommProfile { get { return _commProfile; } set { _commProfile = value; OnPropertyChanged(() => CommProfile); } }

        public IDevice Device
        {
            get
            {
                return WorkOrder.With(x => x.Device);
            }
        }

        private void OnDeviceAttached()
        {
            EventHandler<DeviceAttachEventArgs> handler = DeviceAttached;
            if (handler != null)
            {
                try
                {
                    handler(this, new DeviceAttachEventArgs(WorkOrder.Device));
                }
                catch
                {
                    //intentionally empty
                }
            }
        }

        public override void OnViewCloseRequest(CloseViewRequestEventArgs e)
        {
            try
            {
                //nothing to do here
            }
            catch (Exception ex)
            {
                TULogger.WriteError(ex);
                MessageBoxEx.ShowError(ex);
            }
        }
    }
}