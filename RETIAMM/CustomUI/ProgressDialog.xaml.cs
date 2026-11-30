using RETIAMM.MVVM.Helpers;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Windows;
using RETIAMM.Common.Extensions;
using RETIAMM.Contracts.Apm;
using RETIAMM.Common;
using RETIAMM.CustomUI;

namespace RETIAMM.CustomUI
{
    public partial class ProgressDialog
    {
        public ProgressDialog()
        {
            InitializeComponent();
        }

        public static ITaskResult<T> Execute<T>(string title, ITask<T> task)
        {
            return Execute(title, task, null);
        }

        public static ITaskResult<T> Execute<T>(string title, ITask<T> task, int? overallTimeout)
        {
            Window owner = WindowHelper.GetLastActiveWindow();
            return Execute(owner, title, task, null, overallTimeout);
        }

        public static ITaskResult<T> Execute<T>(Window owner, string title, ITask<T> task, object state)
        {
            return Execute(owner, title, task, state, null);
        }

        public static ITaskResult<T> Execute<T>(Window owner, string title, ITask<T> task, object state, int? overallTimeout)
        {
            TULogger.WriteInfo("Start Execution Progress {0}", title);
            return (ITaskResult<T>)Application.Current.Dispatcher.Invoke(new Func<ITaskResult<T>>(() =>
            {
                using (ProgressViewModel<T> vmProgress = new ProgressViewModel<T>(title, task, overallTimeout))
                {
                    WindowHelper.ShowDialog<ProgressDialog, ProgressViewModel<T>>(owner, vmProgress);
                    ITaskResult<T> result = vmProgress.Result;
                    TULogger.WriteInfo("End Execution Progress {0}", title);
                    return result;
                }
            }));
        }

        protected override void OnRenderSizeChanged(SizeChangedInfo sizeInfo)
        {
            base.OnRenderSizeChanged(sizeInfo);

            if (sizeInfo.HeightChanged)
            {
                Top += (sizeInfo.PreviousSize.Height - sizeInfo.NewSize.Height) / 2;
            }

            if (sizeInfo.WidthChanged)
            {
                Left += (sizeInfo.PreviousSize.Width - sizeInfo.NewSize.Width) / 2;
            }
        }
    }
}