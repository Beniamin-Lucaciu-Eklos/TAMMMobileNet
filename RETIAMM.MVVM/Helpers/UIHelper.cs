using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Windows;
using System.Windows.Media;
using System.Windows.Data;
using System.Windows.Interactivity;
using System.Windows.Controls;
using System.Windows.Controls.Primitives;
using System.Windows.Documents;
using RETIAMM.MVVM.ViewModels;
using System.Collections;
using System.ComponentModel;
using System.Collections.ObjectModel;
using System.Diagnostics;
using System.Windows.Input;
using RETIAMM.Contracts.IValue;
using RETIAMM.Common.Extensions;

namespace RETIAMM.MVVM.Helpers
{
    public static class UIHelper
    {
        public static IEnumerable<T> FindVisualChildren<T>(DependencyObject depObj) where T : DependencyObject
        {
            if (depObj != null)
            {
                for (int i = 0; i < VisualTreeHelper.GetChildrenCount(depObj); i++)
                {
                    DependencyObject child = VisualTreeHelper.GetChild(depObj, i);
                    if (child != null && child is T)
                    {
                        yield return (T)child;
                    }

                    foreach (T childOfChild in FindVisualChildren<T>(child))
                    {
                        yield return childOfChild;
                    }
                }
            }
        }

        private static DependencyObject FindClosestLogicalAncestor(DependencyObject initial)
        {
            DependencyObject current = initial;
            DependencyObject result = initial;

            while (current != null)
            {
                DependencyObject logicalParent = LogicalTreeHelper.GetParent(current);
                if (logicalParent != null)
                {
                    result = current;
                    break;
                }
                current = VisualTreeHelper.GetParent(current);
            }

            return result;
        }

        public static T FindParentOfType<T>(DependencyObject initial) where T : class
        {
            DependencyObject current = FindClosestLogicalAncestor(initial);

            while (current != null && !(current is T))
            {
                current = LogicalTreeHelper.GetParent(current);
            }

            return (current as T);
        }

        public static FrameworkElement GetToFirstElementInError(FrameworkElement root)
        {
            FrameworkElement foundElement = null;
            ViewModelBase context = root.DataContext as ViewModelBase;
            IValueInfoRule firstBrokenRule = context.GetFirstBrokenRule();
            string brokenPropertyName = firstBrokenRule == null ? null : firstBrokenRule.PropertyName;

            Action<FrameworkElement> findErrorInControl = element =>
            {
                if (foundElement == null)
                {
                    IValueInfo valueInfo = element.DataContext as IValueInfo;
                    if (valueInfo != null && valueInfo.PropertyName == brokenPropertyName)
                        foundElement = element;
                }
            };


            if (!brokenPropertyName.IsNullOrWhiteSpace())
            {
                List<FrameworkElement> controls = GetLogicalChildCollection<FrameworkElement>(root);
                for (int i = 0; i < controls.Count; i++)
                {
                    FrameworkElement element = controls[i];

                    if (element is ContentControl)
                    {
                        for (int z = 0; z < VisualTreeHelper.GetChildrenCount(element); z++)
                        {
                            var child = VisualTreeHelper.GetChild(element, z);

                            if (child is ContentPresenter)
                            {
                                var contentPresenter = child as ContentPresenter;
                                for (int y = 0; y < VisualTreeHelper.GetChildrenCount(contentPresenter); y++)
                                {
                                    var innerChild = VisualTreeHelper.GetChild(contentPresenter, y);

                                    findErrorInControl(innerChild as FrameworkElement);

                                    if (foundElement != null)
                                        break;

                                    List<FrameworkElement> innerControls = GetLogicalChildCollection<FrameworkElement>(innerChild);
                                    for (int j = 0; j < innerControls.Count; j++)
                                    {
                                        FrameworkElement elementj = innerControls[j];
                                        findErrorInControl(elementj);
                                        if (foundElement != null)
                                            break;
                                    }
                                }

                                if (foundElement != null)
                                    break;
                            }
                        }
                    }

                    findErrorInControl(element);

                    if (foundElement != null)
                        break;
                }
            }

            return foundElement;
        }

        public static T FindVisualChild<T>(DependencyObject obj) where T : DependencyObject
        {
            for (int i = 0; i < VisualTreeHelper.GetChildrenCount(obj); i++)
            {
                DependencyObject child = VisualTreeHelper.GetChild(obj, i);
                if (child != null && child is T)
                    return (T)child;
                else
                {
                    T childOfChild = FindVisualChild<T>(child);
                    if (childOfChild != null)
                        return childOfChild;
                }
            }
            return null;
        }

        public static List<T> GetLogicalChildCollection<T>(object parent) where T : DependencyObject
        {
            List<T> logicalCollection = new List<T>();
            GetLogicalChildCollection(parent as DependencyObject, logicalCollection);
            return logicalCollection;
        }

        private static void GetLogicalChildCollection<T>(DependencyObject parent, List<T> logicalCollection) where T : DependencyObject
        {
            IEnumerable children = LogicalTreeHelper.GetChildren(parent);
            foreach (object child in children)
            {
                if (child is DependencyObject)
                {
                    DependencyObject depChild = child as DependencyObject;
                    if (child is T)
                    {
                        logicalCollection.Add(child as T);
                    }
                    GetLogicalChildCollection(depChild, logicalCollection);
                }
            }
        }

        public static IList<DependencyProperty> GetAttachedProperties(DependencyObject obj)
        {
            List<DependencyProperty> result = new List<DependencyProperty>();

            foreach (PropertyDescriptor pd in TypeDescriptor.GetProperties(obj, new Attribute[] { new PropertyFilterAttribute(PropertyFilterOptions.All) }))
            {
                DependencyPropertyDescriptor dpd = DependencyPropertyDescriptor.FromProperty(pd);

                if (dpd != null)
                    result.Add(dpd.DependencyProperty);
            }

            return result;
        }

        public static void ToggleKeyboardFocusOnCurrentFocusedElement()
        {
            UIElement elementWithFocus = Keyboard.FocusedElement as UIElement;
            if (elementWithFocus != null)
            {
                elementWithFocus.MoveFocus(new TraversalRequest(FocusNavigationDirection.Next));
                elementWithFocus.Focus();
            }
        }
    }
}
