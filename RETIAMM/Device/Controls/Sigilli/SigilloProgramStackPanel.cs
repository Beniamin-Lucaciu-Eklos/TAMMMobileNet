using RETIAMM.MVVM.Helpers;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Windows;
using System.Windows.Controls;

namespace RETIAMM.Device.Controls.Sigilli
{
    public class SigilloProgramStackPanel : StackPanel
    {
        public SigilloProgramStackPanel()
        {
            Initialize();
        }

        public SigilloProgramStackPanel(UserControl child)
            : this()
        {
            Children.Add(child);
        }

        private void Initialize()
        {
            Orientation = Orientation.Horizontal;

            Label lblSigillo = new Label();
            lblSigillo.Content = new TextBlock
            {
                TextWrapping = TextWrapping.Wrap,
                Text = ResourcesHelper.FindResourceString("LabelOperazioneConSigilloTastoProgFiorentini")
            };
            lblSigillo.Style = ResourcesHelper.FindResourceAs<Style>("DeviceFieldDocumentationWithBottomMarginLabelStyle");

            Children.Add(lblSigillo);
        }
    }
}