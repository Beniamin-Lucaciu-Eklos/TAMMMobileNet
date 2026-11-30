using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using RETIAMM.MVVM.Menu;
using System.Windows;
using RETIAMM.Common.Events;
using RETIAMM.MVVM.Helpers;
using RETIAMM.Common.Extensions;
using RETIAMM.Common.Observable;
using RETIAMM.Commands;
using System.Linq.Expressions;
using System.Windows.Threading;
using System.Windows.Media.Imaging;
using RETIAMM.Contracts.Security;
using System.Diagnostics;
using RETIAMM.Common;
using RETIAMM.CustomUI;
using System.Threading;
using RETIAMM.Contracts.Devices;

namespace RETIAMM
{
    public abstract class RETIAMMViewModelBase : MenuItemViewModel
    {
        protected Stopwatch _swShowingLoadingIndicator;
        private const int MinimalTimeShowingLoadingIndicatorMsecs = 1000;

        public RETIAMMViewModelBase(RETIAMMViewModelBase parent, string propertyName, bool validateAfterUILoaded)
            : base(parent, propertyName, null, null, null, validateAfterUILoaded)
        {
            _swShowingLoadingIndicator = new Stopwatch();
            IsLoadingIndicatorActive = new RETIAMMValueInfo<bool>(this, "IsLoadingIndicatorActive");
        }

        protected abstract void Initialize();

        protected virtual void Bind()
        {
            RaiseEndEdit();
            OperatorID = string.Format("{0} {1}", ResourcesHelper.FindResourceString("OperatorID"), App.UserContext.KOP);
            OperatorUserName = App.UserContext.USN;
            WebServiceStatus = App.WebServiceStatus;
            WindowTitleIcon = ResourcesHelper.ImageWindowTitle;
            ApplicationTaskBarIcon = ResourcesHelper.ImageApplicationTaskBar;
        }

        public void ShowLoadingIndicator()
        {
            AppDispatcher.Invoke(new Action(() =>
            {
                try
                {
                    IsLoadingIndicatorActive.SetValue(true);
                    _swShowingLoadingIndicator.Restart();
                }
                catch (Exception ex)
                {
                    TULogger.WriteError(ex);
                    MessageBoxEx.ShowError(ex);
                }
            }));
        }

        public void HideLoadingIndicator()
        {
            AppDispatcher.Invoke(new Action(() =>
            {
                try
                {
                    while (_swShowingLoadingIndicator.IsRunning 
                            && _swShowingLoadingIndicator.ElapsedMilliseconds < MinimalTimeShowingLoadingIndicatorMsecs)
                        Thread.Sleep(100);
                    IsLoadingIndicatorActive.SetValue(false);
                }
                catch (Exception ex)
                {
                    TULogger.WriteError(ex);
                    MessageBoxEx.ShowError(ex);
                }
            }));
        }

        public RETIAMMValueInfo<bool> IsLoadingIndicatorActive { get; protected set; }

        [MediatorMessageSink]
        public void OnNotifyWebServiceStatusChanged(WebServiceStatus webServiceStatus)
        {
            AppDispatcher.BeginInvoke(new Action(() => { WebServiceStatus = webServiceStatus; }));
        }

        protected Dispatcher AppDispatcher { get { return Application.Current.Dispatcher; } }

        private BitmapImage _windowTitleIcon;
        public BitmapImage WindowTitleIcon
        {
            get { return _windowTitleIcon; }
            set { _windowTitleIcon = value; OnPropertyChanged(() => WindowTitleIcon); }
        }

        private BitmapImage _applicationTaskBarIcon;
        public BitmapImage ApplicationTaskBarIcon
        {
            get { return _applicationTaskBarIcon; }
            set { _applicationTaskBarIcon = value; OnPropertyChanged(() => ApplicationTaskBarIcon); }
        }

        private string _operatorID;
        public string OperatorID
        {
            get { return _operatorID; }
            set { _operatorID = value; OnPropertyChanged(() => OperatorID); }
        }

        private string _operatorUserName;
        public string OperatorUserName
        {
            get { return _operatorUserName; }
            set { _operatorUserName = value; OnPropertyChanged(() => OperatorUserName); }
        }

        public bool IsUserLogged { get { return App.UserContext.IsUserLogged; } }

        protected bool IsIntegrationMode { get { return App.App2App.IsApplicable; } }

        private WebServiceStatus _webServiceStatus;
        public WebServiceStatus WebServiceStatus
        {
            get { return _webServiceStatus; }
            set
            {
                if (_webServiceStatus != value)
                {
                    bool previousIsChanged = IsChanged;
                    try
                    {
                        _webServiceStatus = value;
                        OnPropertyChanged(() => WebServiceStatus);
                    }
                    finally
                    {
                        IsChanged = previousIsChanged;
                    }
                }
            }
        }

        protected virtual void CreateCommands()
        {
        }

        protected void EnsureMenuItems()
        {
            _dotsMenuBarItems = SetupDotsMenuBarItems();
            _childHorizontalMenuItems = SetupHorizontalMenuItems();
            _childNavigationMenuItems = SetupNavigationMenuItems();
        }

        private ObservableCollectionEx<MenuItemViewModel> _childHorizontalMenuItems;
        public ObservableCollectionEx<MenuItemViewModel> ChildHorizontalMenuItems
        {
            get { return _childHorizontalMenuItems; }
            set { _childHorizontalMenuItems = value; }
        }

        protected virtual ObservableCollectionEx<MenuItemViewModel> SetupHorizontalMenuItems()
        {
            ObservableCollectionEx<MenuItemViewModel> horizontalItems = new ObservableCollectionEx<MenuItemViewModel>();

            return horizontalItems;
        }

        private ObservableCollectionEx<MenuItemViewModel> _childNavigationMenuItems;
        public ObservableCollectionEx<MenuItemViewModel> ChildNavigationMenuItems
        {
            get { return _childNavigationMenuItems; }
            set { _childNavigationMenuItems = value; }
        }

        protected virtual ObservableCollectionEx<MenuItemViewModel> SetupNavigationMenuItems()
        {
            ObservableCollectionEx<MenuItemViewModel> navigationItems = new ObservableCollectionEx<MenuItemViewModel>();
            return navigationItems;
        }

        private ObservableCollectionEx<MenuItemViewModel> _dotsMenuBarItems;
        public ObservableCollectionEx<MenuItemViewModel> DotsMenuBarItems
        {
            get { return _dotsMenuBarItems; }
            set { _dotsMenuBarItems = value; }
        }

        protected virtual ObservableCollectionEx<MenuItemViewModel> SetupDotsMenuBarItems()
        {
            ObservableCollectionEx<MenuItemViewModel> childMenuItems = new ObservableCollectionEx<MenuItemViewModel>();

            childMenuItems.Add(new AboutViewMenuItem(this, null));

            return childMenuItems;
        }

        protected virtual bool CanViewConfiguration()
        {
            return true;
        }

        public override void Dispose()
        {
            base.Dispose();
        }
    }
}
