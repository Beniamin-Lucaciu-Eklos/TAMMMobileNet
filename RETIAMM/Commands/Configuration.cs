using RETIAMM.Configuration;
using RETIAMM.MVVM.Commands;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using RETIAMM.Common.Extensions;
using RETIAMM.MVVM.Menu;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media.Imaging;
using RETIAMM.MVVM.Helpers;

namespace RETIAMM.Commands
{
    public class ConfigurationViewCommand : ShowViewCommand<ConfigurationWindow, ConfigurationViewModel>
    {
        public ConfigurationViewCommand(Func<bool> fCanExecute)
            : base(fCanExecute)
        {
        }

        protected override ViewCompletedEventArgs<ConfigurationViewModel> OnExecute(ConfigurationViewModel viewModel)
        {
            ViewCompletedEventArgs<ConfigurationViewModel> viewCompletedConfigurationViewModel = base.OnExecute(viewModel, null);
            return viewCompletedConfigurationViewModel;
        }
    }

    public class ConfigurationViewMenuItem : MenuItemViewModel
    {
        public ConfigurationViewMenuItem(MenuItemViewModel parent, Func<bool> fCanExecute)
            : base(parent, null, null, null, null)
        {
            this.MenuTitle = ResourcesHelper.FindResourceString("Settings");
            this.MenuGlyphText = ResourcesHelper.SettingsGlypText;
            this.Command = new ConfigurationViewCommand(fCanExecute);
        }
    }
}
