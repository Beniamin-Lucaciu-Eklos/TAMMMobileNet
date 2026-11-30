using RETIAMM.MVVM.Commands;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using RETIAMM.MVVM.Views;
using RETIAMM.Common;
using RETIAMM.Contracts.Apm;
using RETIAMM.BL.Settings;

namespace RETIAMM.CustomUI
{
    public class ProgressViewModel<TResult> : RETIAMMViewModelBase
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

            CreateCommands();
            EnsureMenuItems();
            AppDispatcher.BeginInvoke(new Action(() => Start(overallTimeout)), System.Windows.Threading.DispatcherPriority.ContextIdle);
        }

        protected override void Initialize()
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
                MessageBoxEx.ShowError(ex);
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
                        Progress.Cancel(RETIAMMSettings.DefaultCancelOverallTimeout);
                        OnPropertyChanged(() => Cancelable);
                    }
                }
                catch (Exception ex)
                {
                    TULogger.WriteError(ex);
                    MessageBoxEx.ShowError(ex);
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
            AppDispatcher.BeginInvoke(new Action(() =>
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
                MessageBoxEx.ShowError(ex);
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

        protected override void CreateCommands()
        {
            base.CreateCommands();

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
