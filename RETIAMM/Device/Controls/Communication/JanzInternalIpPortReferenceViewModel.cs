using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using RETIAMM.BL.WorkOrder;
using RETIAMM.Extensions;

namespace RETIAMM.Device.Controls.Communication
{
    public class JanzInternalIpPortReferenceViewModel : HostAddressViewModel
    {
        public JanzInternalIpPortReferenceViewModel()
            : base()
        {
        }

        public JanzInternalIpPortReferenceViewModel(RETIAMMViewModelBase parent, string propertyName, string hostAddress, string port, BLWorkOrder workOrder) : base(parent, propertyName, hostAddress, port, workOrder)
        {
        }

        public override void SetupValidations(RETIAMMViewModelBase context)
        {
            this.AddValidationForJanzInternalIpPortReference(context);
        }
    }
}
