using RETIAMM.Contracts.IValue;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Windows;
using System.Windows.Media;

namespace RETIAMM.Common.IValue
{
    public abstract class ValueInfoBehaviorBase : ValueInfoNotifierBase, IValueInfoBehavior
    {
        private static readonly SolidColorBrush NullColor = new SolidColorBrush(Colors.Transparent);

        public ValueInfoBehaviorBase(IValueInfo property)
            : base(property.PropertyName)
        {
            using (MaskChanges())
            {
                Property = property;
                Clear();
            }
        }

        public virtual void Update()
        {
        }

        public void SetValuesFrom(IValueInfoBehavior other)
        {
            if (other != null)
            {
                Description = other.Description;
                Background = other.Background;
                Foreground = other.Foreground;
                ErrorMessage = other.ErrorMessage;
                ErrorSymbol = other.ErrorSymbol;
                ToolTip = other.ToolTip;
                ErrorForeground = other.ErrorForeground;
                ErrorBackground = other.ErrorBackground;
                ErrorBackgroundImage = other.ErrorBackgroundImage;
                Visibility = other.Visibility;
            }
        }

        public void Clear()
        {
            using (MaskChanges())
            {
                Description = null;
                Background = new SolidColorBrush(Colors.White);
                Foreground = new SolidColorBrush(Colors.Black);
                ErrorMessage = null;
                ErrorSymbol = null;
                ToolTip = null;
                ErrorForeground = NullColor;
                ErrorBackground = NullColor;
                ErrorBackgroundImage = null;
                Visibility = Visibility.Visible;
            }

            OnPropertyChanged();
        }

        public IValueInfo Property { get; private set; }

        public bool ApplyAlways { get; set; }

        public bool IsEarlyBehavior { get; set; }

        private string _text;
        public string Description
        {
            get { return _text; }
            set
            {
                if (_text != value)
                {
                    _text = value;
                    OnPropertyChanged(() => Description);
                }
            }
        }

        private int _maxLength;
        public int MaxLength
        {
            get { return _maxLength; }
            set
            {
                if (_maxLength != value)
                {
                    _maxLength = value;
                    OnPropertyChanged(() => MaxLength);
                }
            }
        }

        private SolidColorBrush _background;
        public SolidColorBrush Background
        {
            get { return _background; }
            set
            {
                if (_background != value)
                {
                    _background = value;
                    OnPropertyChanged(() => Background);
                }
            }
        }

        private SolidColorBrush _foreground;
        public SolidColorBrush Foreground
        {
            get { return _foreground; }
            set
            {
                if (_foreground != value)
                {
                    _foreground = value;
                    OnPropertyChanged(() => Foreground);
                }
            }
        }

        private string _errorMessage;
        public string ErrorMessage
        {
            get { return _errorMessage; }
            set
            {
                if (_errorMessage != value)
                {
                    _errorMessage = value;
                    OnPropertyChanged(() => ErrorMessage);
                }
            }
        }

        private string _errorSymbol;
        public string ErrorSymbol
        {
            get { return _errorSymbol; }
            set
            {
                if (_errorSymbol != value)
                {
                    _errorSymbol = value;
                    OnPropertyChanged(() => ErrorSymbol);
                }
            }
        }

        private SolidColorBrush _errorBackground;
        public SolidColorBrush ErrorBackground
        {
            get { return _errorBackground; }
            set
            {
                if (_errorBackground != value)
                {
                    _errorBackground = value;
                    OnPropertyChanged(() => ErrorBackground);
                }
            }
        }

        private SolidColorBrush _errorForeground;
        public SolidColorBrush ErrorForeground
        {
            get { return _errorForeground; }
            set
            {
                if (_errorForeground != value)
                {
                    _errorForeground = value;
                    OnPropertyChanged(() => ErrorForeground);
                }
            }
        }

        private ImageSource _errorBackgroundImage;
        public ImageSource ErrorBackgroundImage
        {
            get { return _errorBackgroundImage; }
            set
            {
                if (_errorBackgroundImage != value)
                {
                    _errorBackgroundImage = value;
                    OnPropertyChanged(() => ErrorBackgroundImage);
                }
            }
        }

        private Visibility _visibility;
        public Visibility Visibility
        {
            get { return _visibility; }
            set
            {
                if (_visibility != value)
                {
                    _visibility = value;
                    OnPropertyChanged(() => Visibility);
                }
            }
        }

        private string _toolTip;
        public string ToolTip
        {
            get
            {
                return _toolTip;
            }
            set
            {
                if (_toolTip != value)
                {
                    _toolTip = value;
                    OnPropertyChanged(() => ToolTip);
                }
            }
        }
    }
}
