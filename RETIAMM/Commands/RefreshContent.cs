using RETIAMM.MVVM.Helpers;
using RETIAMM.MVVM.Commands;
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
    public class RefreshContentMenuItem : MenuItemViewModel
    {
        public RefreshContentMenuItem(ICommand cmd)
            : base(null, null, null, null, null)
        {
            this.MenuTitle = ResourcesHelper.FindResourceString("Aggiorna");
            this.MenuGlyphText = new GlyphText(null, "\uf015", ResourcesHelper.FindResourceAs<Style>("FontAwesome"));
            this.Command = cmd;
        }
    }
}
