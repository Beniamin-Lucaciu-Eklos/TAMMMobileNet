using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Windows;
using System.Windows.Controls;
using RETIAMM.Contracts.Devices;
using RETIAMM.Device.Controls.Statistics;
using RETIAMM.Device.Controls.Readings;

namespace RETIAMM.Device.Boxes
{
    /// <summary>
    /// Interaction logic for ReadingsBoxReadUserControl.xaml
    /// </summary>
    public partial class ReadingsBoxReadUserControl : UserControl
    {
        public ReadingsBoxReadUserControl()
        {
            InitializeComponent();
        }

        public ReadingsBoxReadUserControl(IDeviceModel model)
            : this()
        {
            spContent.Children.Clear();

            if (QMReadUserControl.Supports(model))
                spContent.Children.Add(new QMReadUserControl());

            if (QBReadUserControl.Supports(model))
                spContent.Children.Add(new QBReadUserControl());

            if (QBHReadUserControl.Supports(model))
                spContent.Children.Add(new QBHReadUserControl());

            if (PReadUserControl.Supports(model))
                spContent.Children.Add(new PReadUserControl());

            if (PHReadUserControl.Supports(model))
                spContent.Children.Add(new PHReadUserControl());

            if (TReadUserControl.Supports(model))
                spContent.Children.Add(new TReadUserControl());

            if (TCelsiusReadUserControl.Supports(model))
                spContent.Children.Add(new TCelsiusReadUserControl());

            if (THReadUserControl.Supports(model))
                spContent.Children.Add(new THReadUserControl());

            if (QMHReadUserControl.Supports(model))
                spContent.Children.Add(new QMHReadUserControl());

            if (ChannelsReadingsForDroneKompactReadUserControl.Supports(model))
                spContent.Children.Add(new ChannelsReadingsForDroneKompactReadUserControl());

            if (InstantaneousActivePowerExportReadUserControl.Supports(model))
                spContent.Children.Add(new InstantaneousActivePowerExportReadUserControl());

            if (InstantaneousActivePowerImportReadUserControl.Supports(model))
                spContent.Children.Add(new InstantaneousActivePowerImportReadUserControl());
        }

        public static bool Supports(IDeviceModel model)
        {
            return QBHReadUserControl.Supports(model)
                    || QMHReadUserControl.Supports(model)
                    || PHReadUserControl.Supports(model)
                    || THReadUserControl.Supports(model)
                    || QBReadUserControl.Supports(model)
                    || QMReadUserControl.Supports(model)
                    || PReadUserControl.Supports(model)
                    || TReadUserControl.Supports(model)
                    || TCelsiusReadUserControl.Supports(model)
                    || ChannelsReadingsForDroneKompactReadUserControl.Supports(model)
                    || InstantaneousActivePowerExportReadUserControl.Supports(model)
                    || InstantaneousActivePowerImportReadUserControl.Supports(model);
        }
    }
}
