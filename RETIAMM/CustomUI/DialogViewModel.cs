using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using RETIAMM.MVVM.Menu;
using System.Collections.ObjectModel;
using RETIAMM.MVVM.Commands;
using System.Windows;
using RETIAMM.BL.Devices;
using RETIAMM.Device.Communication;
using RETIAMM.BL.WorkOrder;
using RETIAMM.Device;
using RETIAMM.Commands;
using RETIAMM.MVVM.Helpers;
using System.Windows.Threading;
using RETIAMM.Common.Observable;
using RETIAMM.Common.IValue;
using System.Windows.Controls;

namespace RETIAMM.CustomUI
{
    public class DialogViewModel : RETIAMMViewModelBase
    {
        public DialogViewModel()
            : this(null, null, null)
        {
        }

        public DialogViewModel(RETIAMMViewModelBase parent, string propertyName, ContentControl dialogContentControl)
            : base(parent, propertyName, validateAfterUILoaded: false)
        {
            DialogContentControl = dialogContentControl;
            Bind();
            CreateCommands();
            EnsureMenuItems();
        }


        public ContentControl DialogContentControl { get; protected set; }

        protected override void Initialize()
        {
            //nothing to do here
        }

        protected override ObservableCollectionEx<MenuItemViewModel> SetupChildMenuItems()
        {
            ObservableCollectionEx<MenuItemViewModel> childMenuItems = new ObservableCollectionEx<MenuItemViewModel>();
            return childMenuItems;
        }
    }
}
