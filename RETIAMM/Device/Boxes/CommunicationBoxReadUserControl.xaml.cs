using RETIAMM.Contracts.Devices;
using RETIAMM.Device.Controls.Communication;
using System.Windows.Controls;

namespace RETIAMM.Device.Boxes
{
    /// <summary>
    /// Interaction logic for CommunicationBoxReadUserControl.xaml
    /// </summary>
    public partial class CommunicationBoxReadUserControl : UserControl
    {
        public CommunicationBoxReadUserControl()
        {
            InitializeComponent();
        }

        public CommunicationBoxReadUserControl(IDeviceModel model)
            : this()
        {
            spContent.Children.Clear();

            if (GSMSignalReadUserControl.Supports(model))
                spContent.Children.Add(new GSMSignalReadUserControl());

            if (InstantGSMSignalDBReadUserControl.Supports(model))
                spContent.Children.Add(new InstantGSMSignalDBReadUserControl());

            if (GSMSignalDataLoggerReadUserControl.Supports(model))
                spContent.Children.Add(new GSMSignalDataLoggerReadUserControl());

            if (LteEclReadUserControl.Supports(model))
                spContent.Children.Add(new LteEclReadUserControl());

            if (LteRsrpReadUserControl.Supports(model))
                spContent.Children.Add(new LteRsrpReadUserControl());

            if (LteRsrqReadUserControl.Supports(model))
                spContent.Children.Add(new LteRsrqReadUserControl());

            if (SACCommunicationEnabledReadUserControl.Supports(model))
                spContent.Children.Add(new SACCommunicationEnabledReadUserControl());

            if (AutoConnectEnabledReadUserControl.Supports(model))
                spContent.Children.Add(new AutoConnectEnabledReadUserControl());

            if (RadioModuleReadUserControl.Supports(model))
                spContent.Children.Add(new RadioModuleReadUserControl());

            if (PM1RFChannelReadUserControl.Supports(model))
                spContent.Children.Add(new PM1RFChannelReadUserControl());

            if (PM1OrfanoReadUserControl.Supports(model))
                spContent.Children.Add(new PM1OrfanoReadUserControl());

            if (PM1TransmittingERPowerReadUserControl.Supports(model))
                spContent.Children.Add(new PM1TransmittingERPowerReadUserControl());

            if (PM1TransmittingERPower2ReadUserControl.Supports(model))
                spContent.Children.Add(new PM1TransmittingERPower2ReadUserControl());

            if (PM1TransmittingERPower3ReadUserControl.Supports(model))
                spContent.Children.Add(new PM1TransmittingERPower3ReadUserControl());

            if (PM1TransmittingERPower4ReadUserControl.Supports(model))
                spContent.Children.Add(new PM1TransmittingERPower4ReadUserControl());

            if (PM1TransmittingERPower5ReadUserControl.Supports(model))
                spContent.Children.Add(new PM1TransmittingERPower5ReadUserControl());

            if (PM1TransmittingERPower6ReadUserControl.Supports(model))
                spContent.Children.Add(new PM1TransmittingERPower6ReadUserControl());

	    if (ModemStatusReadUserControl.Supports(model))
                spContent.Children.Add(new ModemStatusReadUserControl());

            if (ModemNetworkStatusReadUserControl.Supports(model))
                spContent.Children.Add(new ModemNetworkStatusReadUserControl());

            if (RadioSignalQualityReadUserControl.Supports(model))
                spContent.Children.Add(new RadioSignalQualityReadUserControl());
        }

        public static bool Supports(IDeviceModel model)
        {
            return GSMSignalReadUserControl.Supports(model)
                || GSMSignalDataLoggerReadUserControl.Supports(model)
                || InstantGSMSignalDBReadUserControl.Supports(model)
                || SACCommunicationEnabledReadUserControl.Supports(model)
                || LteEclReadUserControl.Supports(model)
                || LteRsrpReadUserControl.Supports(model)
                || LteRsrqReadUserControl.Supports(model)
                || AutoConnectEnabledReadUserControl.Supports(model)
                || RadioModuleReadUserControl.Supports(model)
                || PM1RFChannelReadUserControl.Supports(model)
                || PM1OrfanoReadUserControl.Supports(model)
                || PM1TransmittingERPowerReadUserControl.Supports(model)
                || PM1TransmittingERPower2ReadUserControl.Supports(model)
                || PM1TransmittingERPower3ReadUserControl.Supports(model)
                || PM1TransmittingERPower4ReadUserControl.Supports(model)
                || PM1TransmittingERPower5ReadUserControl.Supports(model)
                || PM1TransmittingERPower6ReadUserControl.Supports(model)
                || ModemStatusReadUserControl.Supports(model)
                || ModemNetworkStatusReadUserControl.Supports(model)
                || RadioSignalQualityReadUserControl.Supports(model);
        }
    }
}