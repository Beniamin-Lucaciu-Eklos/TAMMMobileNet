using RETIAMM.Contracts;
using RETIAMM.Contracts.IValue;
using RETIAMM.MVVM.Bindings;
using RETIAMM.MVVM.IValue;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Threading;

namespace RETIAMM
{
    public class ValueInfoBindingExtension : BindingDecoratorBase
    {
        public ValueInfoBindingExtension()
        {
            UpdateSourceTrigger = System.Windows.Data.UpdateSourceTrigger.PropertyChanged;
        }

        public override object ProvideValue(IServiceProvider provider)
        {
            var binding = base.ProvideValue(provider);

            DependencyTargets targets = GetDependencyTargets(provider);
            if (targets != null)
            {
                BindingExpression bindingExpression = (BindingExpression)binding;
                FrameworkElement uiElement = targets.TargetObject as FrameworkElement;
                AttachUIElementDataContextValidationProxy(uiElement);
            }

            return binding;
        }

        protected virtual void AttachUIElementDataContextValidationProxy(FrameworkElement uiElement)
        {
            AttachUIElementDataContextValidationProxyCore(uiElement);
        }

        protected virtual void AttachUIElementDataContextValidationProxyCore(FrameworkElement uiElement)
        {
            uiElement.Loaded += (s, e) =>
            {
                if (uiElement.DataContext is IValueInfo)
                {
                    AttachValidationProxy(uiElement);
                }
                else
                {
                    Application.Current.Dispatcher.BeginInvoke(new Action(() =>
                    {
                        AttachValidationProxy(uiElement);
                    }), DispatcherPriority.ContextIdle);

                }
            };

            uiElement.Unloaded += (s, e) => DetachValidationProxy(uiElement);
        }

        public static readonly DependencyProperty ValidationTemplateProperty = DependencyProperty.RegisterAttached(
                                                    "ValidationTemplate",
                                                    typeof(ControlTemplate),
                                                    typeof(ValueInfoBindingExtension),
                                                    new PropertyMetadata(null));

        internal static readonly DependencyProperty ValidationErrorAdornerProperty = DependencyProperty.RegisterAttached(
                                                    "ValidationErrorAdorner",
                                                    typeof(Adorner),
                                                    typeof(ValueInfoBindingExtension),
                                                    new UIPropertyMetadata(null));

        public static readonly DependencyProperty ValidationStatusProperty = DependencyProperty.RegisterAttached(
                                                    "ValidationStatus",
                                                    typeof(IValueInfoValidationStatus),
                                                    typeof(ValueInfoBindingExtension),
                                                    new PropertyMetadata(null, OnValidationStatusChanged));

        private static readonly DependencyProperty ValueInfoValidationStatusProxyProperty = DependencyProperty.RegisterAttached(
                                                    "ValueInfoValidationStatusProxy",
                                                    typeof(ValueInfoValidationStatusProxy),
                                                    typeof(ValueInfoBindingExtension),
                                                    new FrameworkPropertyMetadata(null));

        public static ControlTemplate GetValidationTemplate(DependencyObject d)
        {
            return (ControlTemplate)d.GetValue(ValidationTemplateProperty);
        }

        public static void SetValidationTemplate(DependencyObject d, ControlTemplate value)
        {
            d.SetValue(ValidationTemplateProperty, value);
        }

        protected virtual void AttachValidationProxy(FrameworkElement uiElement)
        {
            ValueInfoValidationStatusProxy oldProxy = uiElement.GetValue(ValueInfoValidationStatusProxyProperty) as ValueInfoValidationStatusProxy;
            if (oldProxy == null)
            {
                IValueInfo valueInfo = uiElement.DataContext as IValueInfo;
                if (valueInfo != null)
                {
                    uiElement.SetValue(ValueInfoValidationStatusProxyProperty, GetValidationProxy(uiElement, valueInfo));
                }
            }
        }

        protected virtual void DetachValidationProxy(FrameworkElement uiElement)
        {
            ValueInfoValidationStatusProxy oldProxy = uiElement.GetValue(ValueInfoValidationStatusProxyProperty) as ValueInfoValidationStatusProxy;
            if (oldProxy != null)
            {
                oldProxy.Detach();
                uiElement.SetValue(ValueInfoValidationStatusProxyProperty, null);
            }
        }

        protected virtual ValueInfoValidationStatusProxy GetValidationProxy(FrameworkElement uiElement, IValueInfo valueInfo)
        {
            ValueInfoValidationStatusProxy proxy = new ValueInfoValidationStatusProxy(uiElement, valueInfo, ValidationStatusProperty);
            return proxy;
        }

        private static void OnValidationStatusChanged(DependencyObject d, DependencyPropertyChangedEventArgs e)
        {
            FrameworkElement element = d as FrameworkElement;
            if (element != null)
            {
                RemoveAdorner(element);
                IValueInfoValidationStatus validationStatus = e.NewValue as IValueInfoValidationStatus;
                if (validationStatus != null)
                {
                    if (validationStatus.Behavior.ApplyAlways || validationStatus.ValidationResults != ValueInfoValidationResults.Success)
                        AddAdorner(element, validationStatus.Behavior);
                }
            }
        }

        private static void AddAdorner(FrameworkElement element, IValueInfoBehavior dataContext)
        {
            ControlTemplate template = GetValidationTemplate(element);
            if (template == null)
                return;

            AdornerLayer adornerLayer = AdornerLayer.GetAdornerLayer(element);
            if (adornerLayer != null)
            {
                ValueInfoTemplatedAdorner adorner = new ValueInfoTemplatedAdorner(element, dataContext, template);
                adornerLayer.Add(adorner);
                element.SetValue(ValidationErrorAdornerProperty, adorner);
            }
        }

        private static void RemoveAdorner(FrameworkElement element)
        {
            AdornerLayer adornerLayer = AdornerLayer.GetAdornerLayer(element);
            if (adornerLayer != null)
            {
                Adorner oldAdorner = element.GetValue(ValidationErrorAdornerProperty) as Adorner;
                if (oldAdorner != null)
                {
                    adornerLayer.Remove(oldAdorner);
                }
            }
        }
    }
}