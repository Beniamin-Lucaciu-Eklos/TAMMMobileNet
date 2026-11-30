using RETIAMM.MVVM.Helpers;
using RETIAMM.MVVM.Menu;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Windows.Controls;
using System.Windows.Input;
using System.Windows.Media.Imaging;
using System.Windows;

namespace RETIAMM.Commands
{
    public class ConfigurationResetMenuItem : MenuItemViewModel
    {
        public ConfigurationResetMenuItem(ICommand cmd)
            : base(null, null, null, null, null)
        {
            this.MenuTitle = ResourcesHelper.FindResourceString("ConfigurationReset");
            this.MenuGlyphText = new GlyphText(null, "\uf015", ResourcesHelper.FindResourceAs<Style>("ICommonFont"));
            this.Command = cmd;
        }
    }
}
