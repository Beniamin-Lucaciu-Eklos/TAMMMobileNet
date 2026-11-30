using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Globalization;
using System.Linq;
using System.Text;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Markup;

namespace RETIAMM.MVVM.Bindings
{
    [MarkupExtensionReturnType(typeof(object))]
    public abstract class BindingDecoratorBase : MarkupExtension
    {
        private Binding _innerBinding = new Binding();

        [Browsable(false)]
        public virtual Binding Binding
        {
            get { return _innerBinding; }
            set { _innerBinding = value; }
        }

        [DefaultValue(null)]
        public virtual object AsyncState
        {
            get { return _innerBinding.AsyncState; }
            set { _innerBinding.AsyncState = value; }
        }

        [DefaultValue(false)]
        public virtual bool BindsDirectlyToSource
        {
            get { return _innerBinding.BindsDirectlyToSource; }
            set { _innerBinding.BindsDirectlyToSource = value; }
        }

        [DefaultValue(null)]
        public virtual IValueConverter Converter
        {
            get { return _innerBinding.Converter; }
            set { _innerBinding.Converter = value; }
        }

        [TypeConverter(typeof(CultureInfoIetfLanguageTagConverter)), DefaultValue(null)]
        public virtual CultureInfo ConverterCulture
        {
            get { return _innerBinding.ConverterCulture; }
            set { _innerBinding.ConverterCulture = value; }
        }

        [DefaultValue(null)]
        public virtual object ConverterParameter
        {
            get { return _innerBinding.ConverterParameter; }
            set { _innerBinding.ConverterParameter = value; }
        }

        [DefaultValue(null)]
        public virtual string ElementName
        {
            get { return _innerBinding.ElementName; }
            set { _innerBinding.ElementName = value; }
        }

        [DefaultValue(null)]
        public virtual object FallbackValue
        {
            get { return _innerBinding.FallbackValue; }
            set { _innerBinding.FallbackValue = value; }
        }

        [DefaultValue(false)]
        public virtual bool IsAsync
        {
            get { return _innerBinding.IsAsync; }
            set { _innerBinding.IsAsync = value; }
        }

        [DefaultValue(BindingMode.Default)]
        public virtual BindingMode Mode
        {
            get { return _innerBinding.Mode; }
            set { _innerBinding.Mode = value; }
        }

        [DefaultValue(false)]
        public virtual bool NotifyOnSourceUpdated
        {
            get { return _innerBinding.NotifyOnSourceUpdated; }
            set { _innerBinding.NotifyOnSourceUpdated = value; }
        }

        [DefaultValue(false)]
        public virtual bool NotifyOnTargetUpdated
        {
            get { return _innerBinding.NotifyOnTargetUpdated; }
            set { _innerBinding.NotifyOnTargetUpdated = value; }
        }

        [DefaultValue(false)]
        public virtual bool NotifyOnValidationError
        {
            get { return _innerBinding.NotifyOnValidationError; }
            set { _innerBinding.NotifyOnValidationError = value; }
        }

        [DefaultValue(null)]
        public virtual PropertyPath Path
        {
            get { return _innerBinding.Path; }
            set { _innerBinding.Path = value; }
        }

        [DefaultValue(null)]
        public virtual RelativeSource RelativeSource
        {
            get { return _innerBinding.RelativeSource; }
            set { _innerBinding.RelativeSource = value; }
        }

        [DefaultValue(null)]
        public virtual object Source
        {
            get { return _innerBinding.Source; }
            set { _innerBinding.Source = value; }
        }

        [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public virtual UpdateSourceExceptionFilterCallback UpdateSourceExceptionFilter
        {
            get { return _innerBinding.UpdateSourceExceptionFilter; }
            set { _innerBinding.UpdateSourceExceptionFilter = value; }
        }

        [DefaultValue(UpdateSourceTrigger.Default)]
        public virtual UpdateSourceTrigger UpdateSourceTrigger
        {
            get { return _innerBinding.UpdateSourceTrigger; }
            set { _innerBinding.UpdateSourceTrigger = value; }
        }

        [DefaultValue(false)]
        public virtual bool ValidatesOnDataErrors
        {
            get { return _innerBinding.ValidatesOnDataErrors; }
            set { _innerBinding.ValidatesOnDataErrors = value; }
        }

        [DefaultValue(false)]
        public virtual bool ValidatesOnExceptions
        {
            get { return _innerBinding.ValidatesOnExceptions; }
            set { _innerBinding.ValidatesOnExceptions = value; }
        }

        [DefaultValue(null)]
        public virtual string XPath
        {
            get { return _innerBinding.XPath; }
            set { _innerBinding.XPath = value; }
        }

        [DefaultValue(null)]
        public virtual Collection<ValidationRule> ValidationRules { get { return _innerBinding.ValidationRules; } }

        public override object ProvideValue(IServiceProvider provider)
        {
            return _innerBinding.ProvideValue(provider);
        }

        protected class DependencyTargets
        {
            public DependencyObject TargetObject { get; set; }
            public DependencyProperty TargetProperty { get; set; }
        }

        protected DependencyTargets GetDependencyTargets(IServiceProvider provider)
        {
            DependencyObject targetObject;
            DependencyProperty targetProperty;
            bool haveWeTargets = TryGetTargetItems(provider, out targetObject, out targetProperty);
            return haveWeTargets ? new DependencyTargets() { TargetObject = targetObject, TargetProperty = targetProperty } : null;
        }

        protected virtual bool TryGetTargetItems(IServiceProvider provider, out DependencyObject target, out DependencyProperty dp)
        {
            target = null;
            dp = null;

            if (provider == null)
                return false;

            IProvideValueTarget service = (IProvideValueTarget)provider.GetService(typeof(IProvideValueTarget));
            if (service == null)
                return false;

            target = service.TargetObject as DependencyObject;
            dp = service.TargetProperty as DependencyProperty;
            return target != null && dp != null;
        }
    }
}
