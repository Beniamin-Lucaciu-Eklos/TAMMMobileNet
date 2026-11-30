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
using RETIAMM.Contracts.Devices;
using RETIAMM.CustomUI;
using RETIAMM.MVVM.Helpers;
using RETIAMM.Device.Controls.Communication;
using RETIAMM.Device.Controls.WakeUp;

namespace RETIAMM.Device.Boxes
{
    /// <summary>
    /// Interaction logic for WakeUpBoxWriteUserControl.xaml
    /// </summary>
    public partial class WakeUpBoxWriteUserControl : UserControl
    {
        public WakeUpBoxWriteUserControl()
        {
            InitializeComponent();
        }
        
        public WakeUpBoxWriteUserControl(IDeviceModel model) 
            : this(model, false) 
        {
        }

        public WakeUpBoxWriteUserControl(IDeviceModel model, bool isSACCommunicationEnabledNeeded)
            : this()
        {
            spContent.Children.Clear();

            if (WakeUpsWriteControl.Supports(model))
            {
                spContent.Children.Add(new Label
                {
                    Style = ResourcesHelper.FindResourceAs<Style>("DeviceFieldLabelStyle"),
                    Content = ResourcesHelper.FindResourceString("AwakeningTime")
                });

                spContent.Children.Add(new WakeUpsWriteControl(model));
            }

            if (WakeUpDurationWriteControl.Supports(model))
                spContent.Children.Add(new WakeUpDurationWriteControl());

            if (WakeUpRandomisationStartIntervalWriteUserControl.Supports(model))
                spContent.Children.Add(new WakeUpRandomisationStartIntervalWriteUserControl());

            if (isSACCommunicationEnabledNeeded && SACCommunicationEnabledWriteUserControl.Supports(model))
                spContent.Children.Add(new SACCommunicationEnabledWriteUserControl());

            if (isSACCommunicationEnabledNeeded && AutoConnectEnabledWriteUserControl.Supports(model))
                spContent.Children.Add(new AutoConnectEnabledWriteUserControl());

            if (PushFrequency1WriteUserControl.Supports(model))
                spContent.Children.Add(new PushFrequency1WriteUserControl());

            if (PushFrequency2WriteUserControl.Supports(model))
                spContent.Children.Add(new PushFrequency2WriteUserControl());
        }

        public static bool Supports(IDeviceModel model)
        {
            return Supports(model, false);
        }

        public static bool Supports(IDeviceModel model, bool isSACCommunicationEnabledNeeded)
        {
            return WakeUpsWriteControl.Supports(model)
                || WakeUpDurationWriteControl.Supports(model)
                || WakeUpRandomisationStartIntervalWriteUserControl.Supports(model)
                || (isSACCommunicationEnabledNeeded && SACCommunicationEnabledWriteUserControl.Supports(model))
                || (isSACCommunicationEnabledNeeded && AutoConnectEnabledWriteUserControl.Supports(model))
                || PushFrequency1WriteUserControl.Supports(model)
                || PushFrequency2WriteUserControl.Supports(model);
        }
    }
}