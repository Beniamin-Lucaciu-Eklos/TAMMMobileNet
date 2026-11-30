using RETIAMM.Common;
using RETIAMM.Common.Events;
using RETIAMM.Contracts.WorkOrder;
using RETIAMM.CustomUI;
using RETIAMM.WorkOrder;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace RETIAMM.Device.ViewModels.Datalogger.AdvancedSettings
{
    public abstract class AdvancedSettingsSectionBaseForDataloggerViewModel : DeviceActivityWriteBaseViewModel
    {
        public AdvancedSettingsSectionBaseForDataloggerViewModel(WorkOrderPerformViewModel parent, DeviceActivityCauses? activityCause)
            : base(parent, activityCause, validateAfterUILoaded: false)
        {
        }

        protected override void Initialize()
        {
            base.Initialize();

            IsActive = new RETIAMMValueInfo<bool>(this, "IsActive");
            IsActive.ValueChanged += new EventHandler<EventArgs>(IsActive_ValueChanged).MakeWeak(eh => IsActive.ValueChanged -= eh);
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

        private void IsActive_ValueChanged(object sender, EventArgs e)
        {
        }

        public string SectionHeader { get; protected set; }

        public RETIAMMValueInfo<bool> IsActive { get; private set; }
    }
}