using System.ComponentModel;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Interactivity;
using RETIAMM.MVVM.Helpers;
using System.Linq;
using System.Windows.Data;
using System.Collections.Generic;
using RETIAMM.MVVM.Commands;
using RETIAMM.MVVM.ViewModels;
using System.Windows.Documents;
using System;
using RETIAMM.Common.Extensions;
using RETIAMM.Common.Events;

namespace RETIAMM.MVVM.ModernUI.Behaviors
{
    public class ScrollToFirstInErrorBehavior : Behavior<ScrollViewer>
    {
        protected override void OnAttached()
        {
            ResetEventHandlers(null, AssociatedObject.DataContext);
            AssociatedObject.DataContextChanged += OnDataContextChanged;
        }

        protected override void OnDetaching()
        {
            AssociatedObject.DataContextChanged -= OnDataContextChanged;
        }

        private void OnDataContextChanged(object sender, DependencyPropertyChangedEventArgs e)
        {
            ResetEventHandlers(e.OldValue, e.NewValue);
        }

        private void ResetEventHandlers(object oldValue, object newValue)
        {
            ViewModelBase newContext = newValue as ViewModelBase;
            if (newContext != null)
                newContext.ScrollToFirstElementInError += new EventHandler<EventArgs>(OnScrollRequested).MakeWeak(eh => eh -= OnScrollRequested);
        }

        private void OnScrollRequested(object sender, System.EventArgs e)
        {
            ScrollToFirstElementInError();
        }

        private void ScrollToFirstElementInError()
        {
            FrameworkElement elementlInError = UIHelper.GetToFirstElementInError(AssociatedObject);

            if (elementlInError != null)
            {
                AdornerLayer adornerLayer = AdornerLayer.GetAdornerLayer(elementlInError);
                Adorner validationAdorner = adornerLayer.With(x => x.GetAdorners(elementlInError).With(elems => elems.FirstOrDefault()));

                if (validationAdorner != null)
                {
                    validationAdorner.BringIntoView();
                    validationAdorner.AdornedElement.Focus();
                }
                else
                {
                    elementlInError.BringIntoView();
                    elementlInError.Focus();
                }

                TabItem errorElementInTabItem = UIHelper.FindParentOfType<TabItem>(elementlInError);
                if (errorElementInTabItem != null)
                    errorElementInTabItem.Focus();
            }
        }
    }
}
