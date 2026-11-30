using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Windows.Controls;
using System.Windows;
using System.Windows.Data;
using RETIAMM.MVVM.IValue;
using RETIAMM.Contracts.IValue;
using RETIAMM.Common.IValue;

namespace RETIAMM.Device
{
    public class DeviceBindingExtension : ValueInfoBindingExtension
    {
        public DeviceBindingExtension() { }

        protected override ValueInfoValidationStatusProxy GetValidationProxy(FrameworkElement uiElement, IValueInfo valueInfo)
        {
            DeviceValidationStatusProxy proxy = new DeviceValidationStatusProxy(uiElement, valueInfo, ValidationStatusProperty);
            return proxy;
        }

        private class DeviceValidationStatusProxy : ValueInfoValidationStatusProxy
        {
            public DeviceValidationStatusProxy(FrameworkElement uiElement, IValueInfo valueInfo, DependencyProperty validationStatusProperty)
                : base(uiElement, valueInfo, validationStatusProperty)
            {
            }

            protected override void Validated(IValueInfoValidationStatus results)
            {
                base.Validated(results);
            }
        }
    }
}
