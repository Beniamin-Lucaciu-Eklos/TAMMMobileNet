using RETIAMM.MVVM.Helpers;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Windows;
using System.Windows.Media;
using RETIAMM.Common.Extensions;
using System.Windows.Threading;

namespace RETIAMM.MVVM.Views
{
    public partial class WindowBase : Window
    {
        private double _initialTop;
        private double _initialLeft;

        public WindowBase()
            : base()
        {
            Initialize();
        }

        private void Initialize()
        {
            this.Loaded += new RoutedEventHandler(WindowBase_Loaded);
        }

        private void WindowBase_Loaded(object sender, RoutedEventArgs e)
        {
            AdjustScreen();
        }

        private void AdjustScreen()
        {
            double screenWorkAreaHeight = SystemParameters.WorkArea.Height;
            double screenWorkAreaWidth = SystemParameters.WorkArea.Width;

            if (Height > screenWorkAreaHeight)
            {
                Top = 0;
                Height = screenWorkAreaHeight;
            }

            if (Width > screenWorkAreaWidth)
            {
                Left = 0;
                Width = screenWorkAreaWidth;
            }

            _initialTop = Top;
            _initialLeft = Left;
        }

        public event EventHandler<CloseViewRequestEventArgs> CloseRequest;

        protected override void OnClosing(System.ComponentModel.CancelEventArgs e)
        {
            base.OnClosing(e);

            if (!CloseRequestedByCode)
            {
                CloseViewResult closeResult = this.DialogResult == true ? CloseViewResult.OK : CloseViewResult.Cancel;
                CloseViewRequestEventArgs eClose = new CloseViewRequestEventArgs(closeResult);
                RaiseCloseRequest(eClose);
                e.Cancel = eClose.Cancel;
            }
        }

        protected bool CloseRequestedByCode { get; set; }

        public void Close(bool? result)
        {
            Dispatcher.Invoke(new Action(() =>
            {
                try
                {
                    CloseRequestedByCode = true;
                    DialogResult = result;
                }
                catch
                {
                    this.Close();
                }
            }));
        }

        protected virtual void RaiseCloseRequest(CloseViewRequestEventArgs eClose)
        {
            EventHandler<CloseViewRequestEventArgs> handlers = CloseRequest;
            if (handlers != null)
            {
                try
                {
                    handlers(this, eClose);
                }
                catch
                {
                    //intentionally empty
                }
            }
        }

        public virtual void OnEndEdit(EventArgs e)
        {
            UIHelper.ToggleKeyboardFocusOnCurrentFocusedElement();
        }

        public bool IsVisibleVirtual
        {
            set { SimulateMoving(value); }
        }

        private void SimulateMoving(bool value)
        {
            Top = value ? _initialTop + 1500 : _initialTop;
            Left = value ? _initialLeft + 1500 : _initialLeft;
        }
    }
}
