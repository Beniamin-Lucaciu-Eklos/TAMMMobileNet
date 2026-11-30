using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Windows;
using RETIAMM.Contracts.Devices;
using RETIAMM.CustomUI;
using RETIAMM.Common;
using RETIAMM.Device.Boxes;
using RETIAMM.MVVM.Helpers;
using RETIAMM.MVVM.ModernUI.Controls;

namespace RETIAMM.Device.Views.Gateway
{
    /// <summary>
    /// Interaction logic for CommunicationManagementForGatewayView.xaml
    /// </summary>
    public partial class CommunicationManagementForGatewayView : DeviceBaseUserControl
    {
        public CommunicationManagementForGatewayView() : base()
        {
            InitializeComponent();
        }

        protected override void CreateControls(IDevice device)
        {
            try
            {
                ucDeviceActivity.ClearContent();
                dpCommands.Children.Clear();

                if (WakeUpBoxWriteUserControl.Supports(device.Model, true))
                    ucDeviceActivity.AddContent(new WakeUpBoxWriteUserControl(device.Model, true));

                if (SimBoxWriteUserControl.Supports(device.Model))
                    ucDeviceActivity.AddContent(new SimBoxWriteUserControl(device.Model));

                if (GprsBoxWriteUserControl.Supports(device.Model))
                    ucDeviceActivity.AddContent(new GprsBoxWriteUserControl(device.Model));

                if (CommunicationBoxWriteUserControl.Supports(device.Model))
                    ucDeviceActivity.AddContent(new CommunicationBoxWriteUserControl(device.Model));

                if (PhysicalChannelInformationPlanBoxWriteUserControl.Supports(device.Model))
                    ucDeviceActivity.AddContent(new PhysicalChannelInformationPlanBoxWriteUserControl(device.Model));

                if (PhysicalChannelInformationPlan2BoxWriteUserControl.Supports(device.Model))
                    ucDeviceActivity.AddContent(new PhysicalChannelInformationPlan2BoxWriteUserControl(device.Model));

                if (PhysicalChannelInformationPlan3BoxWriteUserControl.Supports(device.Model))
                    ucDeviceActivity.AddContent(new PhysicalChannelInformationPlan3BoxWriteUserControl(device.Model));

                if (PhysicalChannelInformationPlan4BoxWriteUserControl.Supports(device.Model))
                    ucDeviceActivity.AddContent(new PhysicalChannelInformationPlan4BoxWriteUserControl(device.Model));

                if (PhysicalChannelInformationPlan5BoxWriteUserControl.Supports(device.Model))
                    ucDeviceActivity.AddContent(new PhysicalChannelInformationPlan5BoxWriteUserControl(device.Model));

                if (PhysicalChannelInformationPlan6BoxWriteUserControl.Supports(device.Model))
                    ucDeviceActivity.AddContent(new PhysicalChannelInformationPlan6BoxWriteUserControl(device.Model));

                if (UIDeviceRules.IsCommunicationTestSupported(device.Model))
                {
                    var btnCommunicationTest = new UWPCommandBarButton(ResourcesHelper.FindResourceAs<Style>("DeviceCommandBarButtonCommunicationTestStyle"));
                    dpCommands.Children.Add(btnCommunicationTest);
                }
            }
            catch (Exception ex)
            {
                TULogger.WriteError(ex);
                MessageBoxEx.ShowError(ex);
            }
        }
    }
}