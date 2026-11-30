using RETIAMM.BL.WorkOrder;
using BLResources = RETIAMM.Resources.BL.Resources;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using RETIAMM.Contracts.Devices;
using RETIAMM.Contracts.WorkOrder;
using RETIAMM.Common.Extensions;

namespace RETIAMM.BL.App2App
{
    public class App2AppWorkOrder : BLWorkOrder
    {
        public App2AppInfo Parent { get; set; }

        public override void UpdateIdentity(IDeviceIdentity identity)
        {
            base.UpdateIdentity(identity);

            if (Parent.HasSpecifiedSerialNumber)
            {
                Organizer.IDTLL = Parent.SpecifiedSerialNumber;
            }

            if (Parent.HasSpecifiedMeteringPointID)
            {
                Organizer.MeteringPointID.SetValue(Parent.SpecifiedMeteringPointID);
            }
        }

        public override void MoveToComplete(bool saveAlso)
        {
            base.MoveToComplete(saveAlso);

            if (AreAllMandatoryActivitiesCompleted)
                Parent.Status.SetValues(App2AppStatusValues.Complete, null);
            else
                Parent.Status.SetValues(App2AppStatusValues.Uncomplete, BLResources.MessageIntegrationIncompleteWorkOrder);
        }
    }
}