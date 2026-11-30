using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.ComponentModel;
using System.Reflection;
using System.Globalization;
using RETIAMM.MVVM.Helpers;
using RETIAMM.MVVM.Menu;
using System.Collections.ObjectModel;
using RETIAMM.Commands;
using RETIAMM.CustomUI;
using RETIAMM.MVVM.Commands;
using RETIAMM.Common.Observable;
using RETIAMM.Common;
using RETIAMM.MVVM.Views;

namespace RETIAMM
{
    public class AboutViewModel : RETIAMMViewModelBase
    {
        public AboutViewModel()
            : this(null, null)
        {
        }

        public AboutViewModel(RETIAMMViewModelBase parent, string propertyName)
            : base(parent, propertyName, validateAfterUILoaded: false)
        {
            try
            {
                Initialize();
                Bind();
                CreateCommands();
                EnsureMenuItems();
                AcceptChanges();
            }
            catch (Exception ex)
            {
                TULogger.WriteError(ex);
                MessageBoxEx.ShowError(ex);
            }
        }

        protected override void Initialize()
        {
            //nothing to do here
        }

        protected override void Bind()
        {
            base.Bind();

            Version = ResourcesHelper.AppVersionDescription;
            CompanyHomepage = ResourcesHelper.Company_Homepage;

            Validate();
        }

        private string _version;
        public string Version
        {
            get { return _version; }
            set { _version = value; OnPropertyChanged(() => Version); }
        }

        private string _title;
        public string Title
        {
            get { return _title; }
            set { _title = value; OnPropertyChanged(() => Title); }
        }

        private string _companyHomepage;
        public string CompanyHomepage
        {
            get { return _companyHomepage; }
            set { _companyHomepage = value; OnPropertyChanged(() => CompanyHomepage); }
        }

        public RelayCommand OkCommand { get; private set; }

        protected override void CreateCommands()
        {
            base.CreateCommands();

            OkCommand = new RelayCommand(() => RaiseCloseRequest(CloseViewResult.OK));
        }

        protected override ObservableCollectionEx<MenuItemViewModel> SetupChildMenuItems()
        {
            ObservableCollectionEx<MenuItemViewModel> childMenuItems = new ObservableCollectionEx<MenuItemViewModel>();
            return childMenuItems;
        }

        protected override ObservableCollectionEx<MenuItemViewModel> SetupDotsMenuBarItems()
        {
            ObservableCollectionEx<MenuItemViewModel> childMenuItems = new ObservableCollectionEx<MenuItemViewModel>();
            return childMenuItems;
        }
    }
}
