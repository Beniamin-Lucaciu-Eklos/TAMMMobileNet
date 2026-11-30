using RETIAMM.MVVM.ViewModels;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Windows;
using RETIAMM.Common.Extensions;
using RETIAMM.Common.Events;
using RETIAMM.MVVM.Helpers;
using RETIAMM.MVVM.Views;

namespace RETIAMM.MVVM.Commands
{
    public class ViewCompletedEventArgs<TViewModel> : EventArgs where TViewModel : ViewModelBase
    {
        public TViewModel ViewModel { get; set; }
    }

    public class ShowViewCommand<TView, TViewModel> : RelayCommand<TViewModel, TViewModel, ViewCompletedEventArgs<TViewModel>>
        where TView : WindowBase, new()
        where TViewModel : ViewModelBase, new()
    {
        public ShowViewCommand()
            : base()
        {
        }

        public ShowViewCommand(Func<bool> fCanExecute)
            : base(fCanExecute)
        {
        }

        public ShowViewCommand(Func<bool> fCanExecute, Action<ViewCompletedEventArgs<TViewModel>> completed)
            : base(fCanExecute, completed)
        {
            if (completed != null)
                this.CommandCompleted += completed;
        }

        protected override ViewCompletedEventArgs<TViewModel> OnExecute(TViewModel viewModel)
        {
            return OnExecute(viewModel, null);
        }

        protected ViewCompletedEventArgs<TViewModel> OnExecute(TViewModel viewModel, Action<TViewModel> fViewModelAction)
        {
            viewModel = viewModel.With(x => x, new TViewModel());

            if (fViewModelAction != null)
                fViewModelAction(viewModel);

            ViewCompletedEventArgs<TViewModel> eComplete = new ViewCompletedEventArgs<TViewModel>();
            eComplete.ViewModel = viewModel;
            WindowHelper.ShowDialog<TView, TViewModel>(viewModel);
            return eComplete;
        }
    }
}
