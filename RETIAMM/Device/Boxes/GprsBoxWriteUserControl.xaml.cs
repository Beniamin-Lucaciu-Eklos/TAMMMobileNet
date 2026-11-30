using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Windows;
using System.Windows.Controls;
using RETIAMM.Contracts.Devices;
using RETIAMM.CustomUI;
using RETIAMM.Device.Controls.Communication;
using RETIAMM.Common;

namespace RETIAMM.Device.Boxes
{
    /// <summary>
    /// Interaction logic for GprsBoxWriteUserControl.xaml
    /// </summary>
    public partial class GprsBoxWriteUserControl : UserControl
    {
        public GprsBoxWriteUserControl()
        {
            InitializeComponent();
        }

        public GprsBoxWriteUserControl(IDeviceModel model)
            : this()
        {
            try
            {
                spContent.Children.Clear();

                if (ApnWriteUserControl.Supports(model))
                    spContent.Children.Add(new ApnWriteUserControl());

                if (ApnUserNameWriteUserControl.Supports(model))
                    spContent.Children.Add(new ApnUserNameWriteUserControl());

                if (ApnPasswordWriteUserControl.Supports(model))
                    spContent.Children.Add(new ApnPasswordWriteUserControl());

                if (EnigmaNetworkCouplingStrategyWriteUserControl.Supports(model))
                    spContent.Children.Add(new EnigmaNetworkCouplingStrategyWriteUserControl());

                if (EnigmaTelephoneOperatorRoamingCodeWriteUserControl.Supports(model))
                    spContent.Children.Add(new EnigmaTelephoneOperatorRoamingCodeWriteUserControl());
            }
            catch (Exception ex)
            {
                TULogger.WriteError(ex);
                MessageBoxEx.ShowError(ex);
            }
        }

        public static bool Supports(IDeviceModel model)
        {
            return ApnWriteUserControl.Supports(model)
                || ApnUserNameWriteUserControl.Supports(model)
                || ApnPasswordWriteUserControl.Supports(model)
                || EnigmaNetworkCouplingStrategyWriteUserControl.Supports(model)
                || EnigmaTelephoneOperatorRoamingCodeWriteUserControl.Supports(model);
        }
    }
}