using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using RETIAMM.Common.Extensions;
using RETIAMM.MVVM.Commands;
using RETIAMM.MVVM.Menu;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media.Imaging;
using RETIAMM.MVVM.Helpers;
using RETIAMM.Common.IValue;

namespace RETIAMM.Commands
{
    public class AboutViewMenuItem : MenuItemViewModel
    {
        public AboutViewMenuItem(MenuItemViewModel parent, string propertyName)
            : base(parent, propertyName, null, null, null)
        {
            this.MenuTitle = ResourcesHelper.FindResourceString("Version");
            this.MenuGlyphText = ResourcesHelper.AboutGlypText;
            this.Command = new ShowViewCommand<AboutWindow, AboutViewModel>();
        }
    }
}
