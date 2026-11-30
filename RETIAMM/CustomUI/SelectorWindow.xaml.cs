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
using System.Windows.Shapes;
using System.Collections;
using RETIAMM.MVVM.ViewModels;
using RETIAMM.MVVM.Commands;
using RETIAMM.MVVM.Helpers;
using RETIAMM.Common.Extensions;
using RETIAMM.MVVM.Views;
using RETIAMM.Common;

namespace RETIAMM.CustomUI
{
    /// <summary>
    /// Interaction logic for SelectorWindow.xaml
    /// </summary>
    public partial class SelectorWindow
    {
        public SelectorWindow()
        {
            InitializeComponent();
        }
    }

    public class SelectorModel
    {
        public string Title { get; private set; }
        public string PleaseSelectMessage { get; private set; }
        public string NoSelectionMessage { get; private set; }
        public object ItemTemplateSelector { get; private set; }

        public SelectorModel(string title, string pleaseSelectMessage, string NoSelectionMessage, object itemDataTemplateSelector)
        {
            Bind(title, pleaseSelectMessage, NoSelectionMessage, itemDataTemplateSelector);
        }

        private void Bind(string title, string pleaseSelectMessage, string NoSelectionMessage, object itemDataTemplateSelector)
        {
            this.Title = title;
            this.PleaseSelectMessage = pleaseSelectMessage;
            this.NoSelectionMessage = NoSelectionMessage;
            this.ItemTemplateSelector = itemDataTemplateSelector;
        }
    }
}
