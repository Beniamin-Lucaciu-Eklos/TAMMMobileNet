using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Windows;
using System.Windows.Markup;
using System.Windows.Media;
using RETIAMM.Common.Extensions;

namespace RETIAMM.MVVM.IValue
{
    [ContentProperty("Child")]
    public class ValueInfoAdornedElementPlaceholder : FrameworkElement, IAddChild
    {
        private UIElement _child;
        private ValueInfoTemplatedAdorner _templatedAdorner;

        public ValueInfoAdornedElementPlaceholder()
        {
        }

        protected override void OnInitialized(EventArgs e)
        {
            base.OnInitialized(e);
        }

        public UIElement AdornedElement { get { return this.TemplatedAdorner.With(x => x.AdornedElement); } }

        public UIElement Child
        {
            get { return _child; }
            set { SetChild(value); }
        }

        private void SetChild(UIElement element)
        {
            if (this.Child != element)
            {
                RemoveVisualChild(_child);
                RemoveLogicalChild(_child);
                _child = element;
                AddVisualChild(_child);
                AddLogicalChild(_child);
                InvalidateMeasure();
            }
        }

        private ValueInfoTemplatedAdorner TemplatedAdorner
        {
            get
            {
                if (_templatedAdorner == null)
                {
                    AttachToParentAdornerPlaceholder();
                }

                return _templatedAdorner;
            }
        }

        private void AttachToParentAdornerPlaceholder()
        {
            FrameworkElement templatedParent = TemplatedParent as FrameworkElement;
            if (templatedParent != null)
            {
                _templatedAdorner = VisualTreeHelper.GetParent(templatedParent) as ValueInfoTemplatedAdorner;
                if ((_templatedAdorner != null) && (_templatedAdorner.PlaceholderReferenceElement == null))
                {
                    _templatedAdorner.PlaceholderReferenceElement = this;
                }
            }
        }

        protected override int VisualChildrenCount { get { return this.Child != null ? 1 : 0; } }

        protected override Size ArrangeOverride(Size arrangeBounds)
        {
            if (this.Child != null)
            {
                this.Child.Arrange(new Rect(arrangeBounds));
            }

            return arrangeBounds;
        }

        protected override Visual GetVisualChild(int index)
        {
            if (this.Child != null && index == 0)
            {
                return this.Child;
            }

            throw new ArgumentOutOfRangeException();
        }

        public void AddChild(object value)
        {
            if (value != null)
            {
                this.Child = (UIElement)value;
            }
        }

        public void AddText(string text)
        {
            //nothing to do here
        }

        private static Size ZeroSize = new Size(0.0, 0.0);

        protected override Size MeasureOverride(Size constraint)
        {
            Size renderSize;

            if (this.AdornedElement != null)
            {
                renderSize = AdornedElement.RenderSize;
                if (this.Child != null)
                {
                    this.Child.Measure(renderSize);
                }
            }
            else
            {
                renderSize = ZeroSize;
            }

            return renderSize;
        }
    }
}
