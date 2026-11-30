using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace RETIAMM.MVVM.Menu
{
    public class MenuItemSeparatorViewModel : MenuItemViewModel
    {
        public MenuItemSeparatorViewModel(MenuItemViewModel parent)
            : base(parent, null, null, null, null, false)
        {
        }
    }
}
