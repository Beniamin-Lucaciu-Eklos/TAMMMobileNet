using System;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Linq;
using RETIAMM.BL.Security;
using RETIAMM.BL.Services;
using RETIAMM.Common.Extensions;
using RETIAMM.MVVM.Helpers;
using RETIAMM.MVVM.Commands;
using RETIAMM.MVVM.Menu;
using RETIAMM.Commands;
using RETIAMM.CustomUI;
using RETIAMM.BL.Domain;
using RETIAMM.Configuration;
using RETIAMM.Common.Observable;
using System.Collections.Generic;
using RETIAMM.Common.Security;
using RETIAMM.Common;
using RETIAMM.Contracts.Apm;
using RETIAMM.Common.Events;
using RETIAMM.Extensions;
using RETIAMM.Contracts.IValue;
using RETIAMM.MVVM.Views;
using RETIAMM.Contracts.Security;
using RETIAMM.Contracts.MDMServiceAMMReference;
using RETIAMM.Contracts.Services;

namespace RETIAMM.Security
{
    public class LoginViewModel : RETIAMMViewModelBase
    {
        public LoginViewModel()
            : this(null, null)
        {
        }

        public LoginViewModel(RETIAMMViewModelBase parent, string propertyName)
            : base(parent, propertyName, validateAfterUILoaded: true)
        {
            try
            {
                Initialize();
                SetupValidations();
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
            App.UserContext.Clear();
            SelectedAZI = new RETIAMMValueInfo<AZI>(this, "SelectedAZI");
            SelectedAZI.ValueChanged += new EventHandler<EventArgs>(SelectedAZI_ValueChanged).MakeWeak(eh => SelectedAZI.ValueChanged -= eh);
            OPE ope = new OPE();
            Username = new RETIAMMValueInfo<string>(this, "Username");
            Username.ValueChanged += new EventHandler<EventArgs>(Credentials_ValueChanged).MakeWeak(eh => Username.ValueChanged -= eh);
            Username.MaxLength = ope.GetMaxLength(x => x.Usn);
            Password = new RETIAMMValueInfo<string>(this, "Password");
            Password.ValueChanged += new EventHandler<EventArgs>(Credentials_ValueChanged).MakeWeak(eh => Password.ValueChanged -= eh);
            Barcode = new RETIAMMValueInfo<string>(this, "Barcode");
            Barcode.ValueChanged += new EventHandler<EventArgs>(Barcode_ValueChanged).MakeWeak(eh => Barcode.ValueChanged -= eh);

            HeaderTitle = ResourcesHelper.FindResourceString("Login");
            HeaderIcon = ResourcesHelper.ImageHeaderLogin;
        }

        private void SetupValidations()
        {
            this.AddValidationForFatal(() => SelectedAZI)
                .When(() => SelectedAZI.Value == null)
                .UseBrokenDescription(() => ResourcesHelper.FindResourceString("SelectCompany"));

            this.AddValidationForFatal(() => Username)
                 .When(() => Username.Value.IsNullOrWhiteSpace());

            this.AddValidationForFatal(() => Password)
                .When(() => Password.Value.IsNullOrWhiteSpace());
        }

        protected override void Bind()
        {
            base.Bind();

            List<AZI> aziEntries = AZIDB.LoadAll();
            AZIItems = new ObservableCollectionEx<AZI>(aziEntries);

            AZI aziToSelect = null;
            UserAccount ua = UserAccountDB.LoadBy(SecurityHelper.GetCurrentUserAccountFullName());
            if (ua != null)
            {
                Username.SetValue(ua.USN);
                aziToSelect = aziEntries.FirstOrDefault(x => x.IDN == ua.IDN);
            }

            if (aziToSelect == null && aziEntries.Count == 1)
                aziToSelect = aziEntries[0];

            SelectedAZI.SetValue(aziToSelect);
        }

        public RETIAMMValueInfo<string> Barcode { get; set; }

        private bool _isBarcodeFocusedOrEnabled;
        public bool IsBarcodeFocusedOrEnabled
        {
            get { return _isBarcodeFocusedOrEnabled; }
            set
            {
                if (_isBarcodeFocusedOrEnabled != value)
                {
                    _isBarcodeFocusedOrEnabled = value;
                    OnPropertyChanged(() => IsBarcodeFocusedOrEnabled);
                }
            }
        }

        private void Barcode_ValueChanged(object sender, EventArgs e)
        {
            if (!Barcode.Value.IsNullOrWhiteSpace())
            {
                OPE ope = OPEDB.SearchFor(SelectedAZI.Value.IDN, null, null, null, null, Barcode.Value).FirstOrDefault();
                string username = ope.With(x => x.Usn).With(x => x.Value);
                string password = ope.With(x => x.PSW);

                Username.SetValue(username);
                Password.SetValue(password);

                ValidateAndLogin();
            }
        }

        public RETIAMMValueInfo<string> Username { get; protected set; }

        public RETIAMMValueInfo<string> Password { get; protected set; }

        public ObservableCollectionEx<AZI> AZIItems { get; protected set; }

        public RETIAMMValueInfo<AZI> SelectedAZI { get; protected set; }

        public bool IsValidAZI { get { return SelectedAZI != null; } }

        private LoginOutcomesExtended? _loginStatus;
        public LoginOutcomesExtended? LoginStatus
        {
            get { return _loginStatus; }
            set
            {
                _loginStatus = value;
                OnPropertyChanged(() => LoginStatus);
            }
        }

        private void SelectedAZI_ValueChanged(object sender, EventArgs e)
        {
            LoginStatus = null;
            OnPropertyChanged(() => Password);
            OnPropertyChanged(() => Username);
            OnPropertyChanged(() => SelectedAZI);
            OnPropertyChanged(() => IsValidAZI);

            IsBarcodeFocusedOrEnabled = SelectedAZI.Value != null;
        }

        private void Credentials_ValueChanged(object sender, EventArgs e)
        {
            LoginStatus = null;
        }

        [MediatorMessageSink(App.MessageConfigurationChanged)]
        public void OnNotifyCommunicationConfigurationChanged(bool dummy)
        {
            AppDispatcher.BeginInvoke(new Action(() =>
            {
                try
                {
                    Bind();
                    OnPropertyChanged(() => AZIItems);
                }
                catch (Exception ex)
                {
                    TULogger.WriteError(ex);
                    MessageBoxEx.ShowError(ex);
                }
            }));
        }

        [MediatorMessageSink(App.MessageCloseView)]
        private void CloseView(CloseViewResult closeResult)
        {
            AppDispatcher.Invoke(new Action(() =>
            {
                try
                {
                    RaiseCloseRequest(new CloseViewRequestEventArgs(closeResult));
                }
                catch (Exception ex)
                {
                    TULogger.WriteError(ex);
                    MessageBoxEx.ShowError(ex);
                }
            }));
        }

        private RelayCommand _cmdLogin;
        public RelayCommand LoginCommand
        {
            get
            {
                if (_cmdLogin == null)
                    _cmdLogin = new RelayCommand(() => ValidateAndLogin());
                return _cmdLogin;
            }
        }

        private void ValidateAndLogin()
        {
            try
            {
                IValueInfoValidationStatus validationStatus = Validate();
                if (validationStatus.IsValid)
                {
                    PerformLogin();

                    if (LoginStatus == LoginOutcomesExtended.Success)
                    {
                        UserAccount ua = new UserAccount() { USNACCOUNT = SecurityHelper.GetCurrentUserAccountFullName(), IDN = SelectedAZI.Value.IDN, USN = Username.Value };
                        UserAccountDB.Save(ua);
                        RaiseCloseRequest(CloseViewResult.OK);
                    }
                    else if (LoginStatus == LoginOutcomesExtended.SuccessAndMustChangePassword)
                    {
                        DisableOperator();
                    }
                    else
                    {
                        UserAccountDB.Delete(SecurityHelper.GetCurrentUserAccountFullName());
                    }
                }
                else
                {
                    RaiseScrollToFirstElementInError();
                }
            }
            catch (Exception ex)
            {
                TULogger.WriteError(ex);
                MessageBoxEx.ShowError(ex);
            }
        }

        private static void DisableOperator()
        {
            OPE ope = OPEDB.LoadBy(App.UserContext.IDN, App.UserContext.KOP);
            ope.FST = OPE.Status.Disabled;
            OPEDB.InsertOrUpdate(ope);
        }

        private void PerformLogin()
        {
            using (IAMMServiceProxy svcAMM = App.CreateAMMService())
            {
                LoginStatus = PerformLogin(svcAMM, SelectedAZI.Value.IDN, Username.Value, Password.Value, false).Outcome;
            }
        }

        public static ITaskResult<LoginOutcomesExtended> PerformLogin(IAMMServiceProxy svcAMM, string idn, string username, string password, bool notifyUserAlso)
        {
            LoginTask tLogin = new LoginTask(svcAMM, idn, username, password);
            ITaskResult<LoginOutcomesExtended> result = ProgressDialog.Execute("Login", tLogin);

            if (result.Outcome != LoginOutcomesExtended.Success && notifyUserAlso)
            {
                string errorMessage = ResourcesHelper.FindResourceString("LoginOutcomesExtended_" + result.Outcome.ToString());
                MessageBoxEx.ShowError(errorMessage);
            }

            return result;
        }

        public ConfigurationViewCommand ConfigurationViewCommand { get; set; }

        protected override void CreateCommands()
        {
            base.CreateCommands();

            ConfigurationViewCommand = new ConfigurationViewCommand(() => true);
        }

        protected override ObservableCollectionEx<MenuItemViewModel> SetupChildMenuItems()
        {
            ObservableCollectionEx<MenuItemViewModel> childMenuItems = new ObservableCollectionEx<MenuItemViewModel>();

            ConfigurationViewMenuItem miConfiguration = new ConfigurationViewMenuItem(this, () => true);
            childMenuItems.Add(miConfiguration);

            return childMenuItems;
        }

        protected override ObservableCollectionEx<MenuItemViewModel> SetupDotsMenuBarItems()
        {
            ObservableCollectionEx<MenuItemViewModel> childMenuItems = base.SetupDotsMenuBarItems();

            ConfigurationViewMenuItem miConfigurationView = new ConfigurationViewMenuItem(this, () => true);
            childMenuItems.Insert(0, miConfigurationView);

            return childMenuItems;
        }
    }

    public class LoginEventArgs : EventArgs
    {
        public LoginEventArgs(LoginOutcomes? loginOutCome)
        {
            LoginOutCome = loginOutCome;
        }

        public LoginOutcomes? LoginOutCome { get; protected set; }
    }
}
