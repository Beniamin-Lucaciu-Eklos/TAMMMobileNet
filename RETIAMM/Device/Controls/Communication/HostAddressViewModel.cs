using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Text;
using RETIAMM.BL.WorkOrder;
using RETIAMM.Common.Events;
using RETIAMM.Common.Extensions;
using RETIAMM.Extensions;
using RETIAMM.MVVM.Helpers;

namespace RETIAMM.Device.Controls.Communication
{
    public class HostAddressViewModel : RETIAMMViewModelBase
    {
        public HostAddressViewModel()
            : this(null, null, null, null, null)
        {
        }

        public HostAddressViewModel(RETIAMMViewModelBase parent, string propertyName, string hostAddress, string port, BLWorkOrder workOrder)
            : base(parent, propertyName, validateAfterUILoaded: false)
        {
            Initialize();
            Bind(hostAddress, port, workOrder);
            AcceptChanges();
        }

        protected override void Initialize()
        {
            IPAddress = new RETIAMMValueInfo<string>(this, FormatValidationPropertyWithParentPropertyName("IPAddress"));
            Port = new RETIAMMValueInfo<string>(this, "Port");
            Port.ValueChanged += new EventHandler<EventArgs>(Port_ValueChanged).MakeWeak(eh => Port.ValueChanged -= eh);
        }

        private void Port_ValueChanged(object sender, EventArgs e)
        {
            if (!MaskedChanges)
            {
                using (MaskChanges())
                {
                    IPAddress.ValidationContext.Validate(IPAddress.PropertyName, IPAddress);
                }
            }
        }

        public virtual void SetupValidations(RETIAMMViewModelBase context)
        {
            this.AddValidationForHostAddress(context);
        }

        private void Bind(string hostAddress, string port, BLWorkOrder workOrder)
        {
            base.Bind();

            WorkOrder = workOrder;
            IPAddress.SetValue(hostAddress);
            Port.SetValue(port);

            Validate();
        }

        public BLWorkOrder WorkOrder { get; set; }
        public RETIAMMValueInfo<string> IPAddress { get; private set; }

        public RETIAMMValueInfo<string> Port { get; private set; }
    }
}
