using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Windows;
using System.Windows.Controls;
using RETIAMM.Contracts.Devices;
using RETIAMM.Device.Controls.GeneralInformations;

namespace RETIAMM.Device.Boxes
{
    /// <summary>
    /// Interaction logic for GeneralInformationsBoxReadUserControl.xaml
    /// </summary>
    public partial class GeneralInformationsBoxReadUserControl : UserControl
    {
        public GeneralInformationsBoxReadUserControl()
        {
            InitializeComponent();
        }

        public GeneralInformationsBoxReadUserControl(IDeviceModel model)
            : this()
        {
            spContent.Children.Clear();

            if (ModelReadUserControl.Supports(model))
                spContent.Children.Add(new ModelReadUserControl());

            if (SerialNumberReadUserControl.Supports(model))
                spContent.Children.Add(new SerialNumberReadUserControl());

            if (AssociatedMeterSerialNumberReadUserControl.Supports(model))
                spContent.Children.Add(new AssociatedMeterSerialNumberReadUserControl());

            if (PlantCodeReadUserControl.Supports(model))
                spContent.Children.Add(new PlantCodeReadUserControl());

            if (PDRReadUserControl.Supports(model))
                spContent.Children.Add(new PDRReadUserControl());

            if (PODReadUserControl.Supports(model))
                spContent.Children.Add(new PODReadUserControl());

            if (DiscoReadUserControl.Supports(model))
                spContent.Children.Add(new DiscoReadUserControl());
        }

        public static bool Supports(IDeviceModel model)
        {
            return ModelReadUserControl.Supports(model)
                    || SerialNumberReadUserControl.Supports(model)
                    || AssociatedMeterSerialNumberReadUserControl.Supports(model)
                    || PlantCodeReadUserControl.Supports(model)
                    || PDRReadUserControl.Supports(model)
                    || PODReadUserControl.Supports(model)
                    || DiscoReadUserControl.Supports(model);
        }
    }
}