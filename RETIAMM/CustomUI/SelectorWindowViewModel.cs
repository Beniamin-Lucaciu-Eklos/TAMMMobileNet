using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Collections.ObjectModel;
using RETIAMM.Common.Observable;
using RETIAMM.MVVM.Commands;
using RETIAMM.MVVM.Menu;
using RETIAMM.Commands;
using RETIAMM.Common;
using RETIAMM.Common.IValue;
using RETIAMM.MVVM.Views;

namespace RETIAMM.CustomUI
{
    public class SelectorWindowViewModel<TResult> : RETIAMMViewModelBase
    {
        public SelectorWindowViewModel()
            : this(null, null, null, null)
        {
        }

        public SelectorWindowViewModel(RETIAMMViewModelBase parent, string propertyName, SelectorModel selectorModel, IEnumerable<TResult> items)
            : base(parent, propertyName, validateAfterUILoaded: false)
        {
            try
            {
                ItemsSource = new ObservableCollectionEx<TResult>(items);
                SelectorModel = selectorModel;

                Bind();
                CreateCommands();
                EnsureMenuItems();
                RefreshContent();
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

        public ObservableCollectionEx<TResult> ItemsSource { get; private set; }

        private TResult _selectedItem;
        public TResult SelectedItem
        {
            get { return _selectedItem; }
            set { _selectedItem = value; OnPropertyChanged(() => SelectedItem); }
        }

        private SelectorModel _selectorModel;
        public SelectorModel SelectorModel
        {
            get { return _selectorModel; }
            set { _selectorModel = value; OnPropertyChanged(() => SelectorModel); }
        }

        private void PerformSelection()
        {
            try
            {
                if (SelectedItem != null)
                    RaiseCloseRequest(CloseViewResult.OK);
                else
                    MessageBoxEx.ShowInformation(SelectorModel.NoSelectionMessage);
            }
            catch (Exception ex)
            {
                TULogger.WriteError(ex);
                MessageBoxEx.ShowError(ex);
            }
        }

        private void PerformCancel()
        {
            try
            {
                RefreshContent();
                RaiseCloseRequest(CloseViewResult.Cancel);
            }
            catch (Exception ex)
            {
                TULogger.WriteError(ex);
                MessageBoxEx.ShowError(ex);
            }
        }

        private void RefreshContent()
        {
            try
            {
                SelectedItem = default(TResult);
            }
            catch (Exception ex)
            {
                TULogger.WriteError(ex);
                MessageBoxEx.ShowError(ex);
            }
        }

        public RelayCommand PerformSelectionCommand { get; private set; }
        public RelayCommand CancelCommand { get; private set; }

        protected override void CreateCommands()
        {
            base.CreateCommands();

            PerformSelectionCommand = new RelayCommand(() => PerformSelection());
            CancelCommand = new RelayCommand(() => PerformCancel());
        }

        protected override ObservableCollectionEx<MenuItemViewModel> SetupChildMenuItems()
        {
            ObservableCollectionEx<MenuItemViewModel> childMenuItems = new ObservableCollectionEx<MenuItemViewModel>();
            return childMenuItems;
        }
    }
}
