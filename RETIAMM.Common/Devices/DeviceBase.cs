using RETIAMM.Contracts.Devices;
using RETIAMM.Contracts.IValue;
using RETIAMM.Contracts.WorkOrder;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace RETIAMM.Common.Devices
{
    public abstract class DeviceBase : DeviceValues, IDevice
    {
        public const int LdnLength = 16;

        private DeviceValues _innerValues;

        public DeviceBase(IWorkOrder parent, IDeviceModel model)
            : base(model)
        {
            Initialize();
            AttachParent(parent, model);
        }

        protected virtual void Initialize()
        {
            _innerValues = new DeviceValues(this.Model);
        }

        public virtual IWorkOrder Parent { get; protected set; }

        private void AttachParent(IWorkOrder parent, IDeviceModel model)
        {
            Parent = parent;
            if (Parent != null)
                _innerValues.GetValuesFrom(new DeviceIdentity(parent.Idn, model));
        }

        public virtual bool MustBeRefreshedFor(IDeviceSequence sequence)
        {
            foreach (IDeviceOperation ope in sequence)
            {
                var voi = _innerValues.FirstOrDefault(x => x.ValueException == IValueConstants.DefaultException);
                if (voi != null)
                {
                    return true;
                }
            }

            return false;
        }
    }
}
