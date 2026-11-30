using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Navigation;
using System.Windows.Shapes;
using RETIAMM.MVVM.ViewModels;

namespace RETIAMM.MVVM.ModernUI.Controls
{
    public partial class UWPCircleUserControl : UserControl
    {
        public UWPCircleUserControl()
        {
            InitializeComponent();
            DataContext = this;
        }

        public string Symbol
        {
            get { return (string)GetValue(SymbolProperty); }
            set { SetValue(SymbolProperty, value); }
        }

        public static readonly DependencyProperty SymbolProperty =
            DependencyProperty.Register("Symbol", typeof(string), typeof(UWPCircleUserControl), new UIPropertyMetadata(null));

        public SolidColorBrush BackgroundColor
        {
            get { return (SolidColorBrush)GetValue(BackgroundColorProperty); }
            set { SetValue(BackgroundColorProperty, value); }
        }

        public static readonly DependencyProperty BackgroundColorProperty =
            DependencyProperty.Register("BackgroundColor", typeof(SolidColorBrush), typeof(UWPCircleUserControl), new FrameworkPropertyMetadata(new SolidColorBrush(Colors.White), FrameworkPropertyMetadataOptions.BindsTwoWayByDefault));

        public SolidColorBrush ForegroundColor
        {
            get { return (SolidColorBrush)GetValue(ForegroundColorProperty); }
            set { SetValue(ForegroundColorProperty, value); }
        }

        public static readonly DependencyProperty ForegroundColorProperty =
            DependencyProperty.Register("ForegroundColor", typeof(SolidColorBrush), typeof(UWPCircleUserControl), new UIPropertyMetadata(new SolidColorBrush(Colors.Black)));

        public ImageSource BackgroundImage
        {
            get { return (ImageSource)GetValue(BackgroundImageProperty); }
            set { SetValue(BackgroundImageProperty, value); }
        }

        public static readonly DependencyProperty BackgroundImageProperty =
            DependencyProperty.Register("BackgroundImage", typeof(ImageSource), typeof(UWPCircleUserControl), new UIPropertyMetadata(null));

        public int SymbolFontSize
        {
            get { return (int)GetValue(SymbolFontSizeProperty); }
            set { SetValue(SymbolFontSizeProperty, value); }
        }

        public static readonly DependencyProperty SymbolFontSizeProperty =
            DependencyProperty.Register("SymbolFontSize", typeof(int), typeof(UWPCircleUserControl), new UIPropertyMetadata(72));

        public SolidColorBrush CircleStrokeSolidColorBrush
        {
            get { return (SolidColorBrush)GetValue(CircleStrokeSolidColorBrushProperty); }
            set { SetValue(CircleStrokeSolidColorBrushProperty, value); }
        }

        public static readonly DependencyProperty CircleStrokeSolidColorBrushProperty =
            DependencyProperty.Register("CircleStrokeSolidColorBrush", typeof(SolidColorBrush), typeof(UWPCircleUserControl), new PropertyMetadata(new SolidColorBrush(Colors.Transparent)));


        public double CircleStrokeThickness
        {
            get { return (double)GetValue(CircleStrokeThicknessProperty); }
            set { SetValue(CircleStrokeThicknessProperty, value); }
        }

        public static readonly DependencyProperty CircleStrokeThicknessProperty =
            DependencyProperty.Register("CircleStrokeThickness", typeof(double), typeof(UWPCircleUserControl), new PropertyMetadata(0D));

        public FontWeight SymbolFontWeight
        {
            get { return (FontWeight)GetValue(SymbolFontWeightProperty); }
            set { SetValue(SymbolFontWeightProperty, value); }
        }

        public static readonly DependencyProperty SymbolFontWeightProperty =
            DependencyProperty.Register("SymbolFontWeight", typeof(FontWeight), typeof(UWPCircleUserControl), new PropertyMetadata(FontWeights.Normal));
    }
}