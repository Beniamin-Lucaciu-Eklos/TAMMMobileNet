using RETIAMM.Contracts.IValue;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Windows;
using System.Windows.Data;

namespace RETIAMM.MVVM.IValue
{
    public class ValueInfoValidationStatusProxy
    {
        protected readonly FrameworkElement _uiElement;
        protected readonly IValueInfo _valueInfo;
        protected DependencyProperty _validationStatusProperty;

        public ValueInfoValidationStatusProxy(FrameworkElement uiElement, IValueInfo valueInfo, DependencyProperty validationStatusProperty)
        {
            _uiElement = uiElement;
            _valueInfo = valueInfo;
            _validationStatusProperty = validationStatusProperty;
            Initialize();
        }

        private void Initialize()
        {
            try
            {
                _valueInfo.Validated += Validated;
                Validated(_valueInfo);
            }
            catch
            {
                throw;
            }
        }

        public void Detach()
        {
            _valueInfo.Validated -= Validated;
        }

        protected virtual void Validated(IValueInfoValidationStatus results)
        {
            _uiElement.SetValue(_validationStatusProperty, null);
            _uiElement.SetValue(_validationStatusProperty, results);
        }
    }
}