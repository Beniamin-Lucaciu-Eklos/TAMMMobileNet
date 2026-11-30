using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Windows;
using RETIAMM.Common.IValue;

namespace RETIAMM.MVVM.Menu
{
    public class GlyphText : ValueInfoNotifierBase
    {
        public GlyphText()
            : this(null, null, null)
        {
        }

        public GlyphText(string propertyName)
            : this(propertyName, null, null)
        {
        }

        public GlyphText(string propertyName, string unicodeString, Style glyphIconStyle)
            : base(propertyName)
        {
            this.UnicodeString = unicodeString;
            this.GlyphIconStyle = glyphIconStyle;
        }

        private string _unicodeString;
        public string UnicodeString
        {
            get { return _unicodeString; }
            set { _unicodeString = value; OnPropertyChanged(() => UnicodeString); }
        }

        private Style _glyphIconStyle;
        public Style GlyphIconStyle
        {
            get { return _glyphIconStyle; }
            set
            {
                if (_glyphIconStyle != value)
                {
                    _glyphIconStyle = value; OnPropertyChanged(() => GlyphIconStyle);
                }
            }
        }
    }
}
