using RETIAMM.Contracts.IValue;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Documents;
using System.Windows.Media;

namespace RETIAMM.MVVM.IValue
{
    public sealed class ValueInfoTemplatedAdorner : Adorner
    {
        private readonly Control _child;

        public ValueInfoTemplatedAdorner(UIElement adornedElement, IValueInfoBehavior dataContext, ControlTemplate adornerTemplate)
            : base(adornedElement)
        {
            _child = new Control { Template = adornerTemplate };
            DataContext = dataContext;
            AddVisualChild(_child);
        }

        public FrameworkElement PlaceholderReferenceElement { get; set; }

        protected override Visual GetVisualChild(int index)
        {
            return _child;
        }

        protected override int VisualChildrenCount { get { return 1; } }

        protected override Size ArrangeOverride(Size size)
        {
            Size baseSize = base.ArrangeOverride(size);

            if (_child != null)
            {
                _child.Arrange(new Rect(new Point(), baseSize));
            }

            return baseSize;
        }

        public override GeneralTransform GetDesiredTransform(GeneralTransform transform)
        {
            if (PlaceholderReferenceElement != null)
            {
                GeneralTransformGroup group = new GeneralTransformGroup();
                group.Children.Add(transform);

                GeneralTransform placeholderTransform = TransformToDescendant(PlaceholderReferenceElement);
                if (placeholderTransform != null)
                {
                    group.Children.Add(placeholderTransform);
                }

                return group;
            }
            else
            {
                return transform;
            }
        }

        protected override Size MeasureOverride(Size constraint)
        {
            if (PlaceholderReferenceElement != null
                && AdornedElement != null
                && AdornedElement.IsMeasureValid
                && !AreClose(PlaceholderReferenceElement.DesiredSize, AdornedElement.DesiredSize))
            {
                PlaceholderReferenceElement.InvalidateMeasure();
            }

            _child.Measure(constraint);
            return _child.DesiredSize;
        }

        private static bool AreClose(Size size1, Size size2)
        {
            return AreClose(size1.Width, size2.Width) && AreClose(size1.Height, size2.Height);
        }

        private static bool AreClose(double value1, double value2)
        {
            if (value1 != value2)
            {
                double num = ((Math.Abs(value1) + Math.Abs(value2)) + 10.0) * 2.2204460492503131E-16;
                double num2 = value1 - value2;
    
                return (-num < num2) && (num > num2);
            }
            else
                return true;
        }
    }
}
