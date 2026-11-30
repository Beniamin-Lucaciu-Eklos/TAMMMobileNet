using RETIAMM.MVVM.Commands;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using RETIAMM.MVVM.Views;
using RETIAMM.Common;
using RETIAMM.Contracts.Apm;
using RETIAMM.MVVM.ViewModels;
using System.Windows;
using System.Windows.Threading;
using System.Windows.Media.Imaging;

namespace RETIAMM.Tools.CustomUI
{
    public class ProgressViewModel<TResult> : ViewModelBase
    {
        public ProgressViewModel()
            : this(null, null, null)
        {
        }

        public ProgressViewModel(string title, ITask<TResult> progress, int? overallTimeout)
            : base(null, null, validateAfterUILoaded: false)
        {
            Title = title;
            Progress = progress;
            Progress.ProgressChanged += ProgressChanged;
            Progress.CancelableChanged += CancelableChanged;
            Progress.UIVisibilityChanged += UIVisibilityChanged;

            Initialize();
            CreateCommands();

            AppDispatcher.BeginInvoke(new Action(() => Start(overallTimeout)), System.Windows.Threading.DispatcherPriority.ContextIdle);
        }

        protected Dispatcher AppDispatcher { get { return Application.Current.Dispatcher; } }

        protected virtual void Initialize()
        {
            //nothing to do here
        }

        private void Start(int? overallTimeout)
        {
            try
            {
                Progress.Begin(Complete, overallTimeout);
            }
            catch (Exception ex)
            {
                TULogger.WriteError(ex);
                MessageBox.Show(ex.Message, "Error");
            }
        }

        private void Cancel()
        {
            AppDispatcher.BeginInvoke(new Action(() =>
            {
                try
                {
                    if (Progress.Completed)
                    {
                        RaiseCloseRequest(CloseViewResult.Cancel);
                    }
                    else
                    {
                        Progress.Cancel(8000);
                        OnPropertyChanged(() => Cancelable);
                    }
                }
                catch (Exception ex)
                {
                    TULogger.WriteError(ex);
                    MessageBox.Show(ex.Message, "Error");
                }
            }));
        }

        public bool Cancelable { get { return Progress.Cancelable; } }

        private void CancelableChanged(EventArgs e)
        {
            AppDispatcher.BeginInvoke(new Action(() =>
            {
                try
                {
                    OnPropertyChanged(() => Cancelable);
                }
                catch (Exception ex)
                {
                    TULogger.WriteError(ex);
                    //intentionally not rethrown
                }
            }));
        }

        private void ProgressChanged(TaskProgressChangedEventArgs e)
        {
            AppDispatcher.BeginInvoke(new Action(() =>
            {
                try
                {
                    OnPropertyChanged(() => Progress);
                }
                catch (Exception ex)
                {
                    TULogger.WriteError(ex);
                    //intentionally not rethrown
                }
            }));
        }

        public bool IsUIVisible
        {
            get { return Progress.IsUIVisible; }
            set {; }
        }

        private void UIVisibilityChanged(TaskProgressUIVisibilityEventArgs e)
        {
            Application.Current.Dispatcher.BeginInvoke(new Action(() =>
            {
                try
                {
                    OnPropertyChanged(() => IsUIVisible);
                }
                catch (Exception ex)
                {
                    TULogger.WriteError(ex);
                    //intentionally not rethrown
                }
            }));
        }

        private void Complete(IAsyncResult<TResult> arResult)
        {
            try
            {
                AppDispatcher.BeginInvoke(new Action(() =>
                {
                    Result = Progress.End(arResult);
                    RaiseCloseRequest(CloseViewResult.OK);
                }));
            }
            catch (Exception ex)
            {
                TULogger.WriteError(ex);
                MessageBox.Show(ex.Message, "Error");
                RaiseCloseRequest(CloseViewResult.Cancel);
            }
        }

        public override void OnViewCloseRequest(CloseViewRequestEventArgs e)
        {
            e.Cancel = true;
        }

        public ITaskResult<TResult> Result { get; private set; }

        public string Title { get; private set; }

        public ITask<TResult> Progress { get; private set; }

        public RelayCommand CancelCommand { get; private set; }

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

        protected void CreateCommands()
        {  
            CancelCommand = new RelayCommand(() => Cancel());
        }

        public override void Dispose()
        {
            if (Progress != null)
            {
                Progress.ProgressChanged -= ProgressChanged;
                Progress.CancelableChanged -= CancelableChanged;
            }

            base.Dispose();
        }
    }
}
