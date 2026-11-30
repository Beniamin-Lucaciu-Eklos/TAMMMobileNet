using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using RETIAMM.BL.Services;
using RETIAMM.MVVM.ViewModels;
using RETIAMM.BL.Security;
using RETIAMM.MVVM.Helpers;
using System.Windows.Threading;
using RETIAMM.Common.IValue;

namespace RETIAMM.CustomUI
{
    public class FooterViewModel : RETIAMMViewModelBase
    {
        public FooterViewModel()
            : this(null, null)
        {
        }

        public FooterViewModel(RETIAMMViewModelBase parent, string propertyName)
            : base(parent, propertyName, validateAfterUILoaded: false)
        {
            Bind();
            CreateCommands();
            EnsureMenuItems();
        }

        protected override void Initialize()
        {
            //Nothing to do here
        }
    }
}
