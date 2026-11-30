using RETIAMM.Common.Extensions;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Linq.Expressions;
using System.Text;
using System.Windows;
using RETIAMM.Common.Events;
using RETIAMM.MVVM.Views;
using System.Windows.Media;
using RETIAMM.Common.IValue;
using RETIAMM.Contracts.IValue;
using RETIAMM.Common;

namespace RETIAMM.MVVM.ViewModels
{
    public abstract class ViewModelBase : ValidationContextBase, IDisposable
    {
        public event EventHandler<CloseViewRequestEventArgs> CloseRequest;
        public event EventHandler<EventArgs> ScrollToFirstElementInError;
        public event EventHandler<EventArgs> EndEdit;
        public event EventHandler<EventArgs> ViewModelCompleted;

        private bool _validateAfterUILoaded;

        public ViewModelBase(ViewModelBase parent, string propertyName, bool validateAfterUILoaded)
            : base(propertyName)
        {
            Parent = parent;
            _validateAfterUILoaded = validateAfterUILoaded;
            CloseViewResult = CloseViewResult.Cancel;
            Mediator.Instance.RegisterIfNotInDesignMode(this);
        }

        public void OnUILoaded()
        {
            try
            {
                if (_validateAfterUILoaded)
                {
                    IValueInfoValidationStatus validationStatus = Validate();
                    if (!validationStatus.IsValid)
                    {
                        RaiseScrollToFirstElementInError();
                    }
                }
            }
            catch (Exception ex)
            {
                TULogger.WriteError(ex);
                //intentionally not rethrown
            }
        }

        public void RaiseScrollToFirstElementInError()
        {
            EventHandler<EventArgs> handlers = ScrollToFirstElementInError;
            if (handlers != null)
            {
                try
                {
                    handlers(this, EventArgs.Empty);
                }
                catch
                {
                    //intentionally empty
                }
            }
        }

        public void RaiseEndEdit()
        {
            EventHandler<EventArgs> handlers = EndEdit;
            if (handlers != null)
            {
                try
                {
                    handlers(this, EventArgs.Empty);
                }
                catch
                {
                    //intentionally empty
                }
            }
        }

        public void RaiseViewModelCompleted()
        {
            EventHandler<EventArgs> handlers = ViewModelCompleted;
            if (handlers != null)
            {
                try
                {
                    handlers(this, EventArgs.Empty);
                }
                catch
                {
                    //intentionally empty
                }
            }
        }

        public CloseViewResult CloseViewResult { get; private set; }

        public virtual void RaiseCloseRequest(CloseViewResult closeResult)
        {
            RaiseCloseRequest(new CloseViewRequestEventArgs(closeResult));
        }

        public virtual void RaiseCloseRequest(CloseViewRequestEventArgs eClose)
        {
            this.CloseViewResult = eClose.Result;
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

        public virtual void OnViewCloseRequest(CloseViewRequestEventArgs e) { }

        public ViewModelBase Parent { get; protected set; }

        private string _headerTitle;
        public string HeaderTitle
        {
            get { return _headerTitle; }
            set { _headerTitle = value; OnPropertyChanged(() => HeaderTitle); }
        }

        private string _headerSubTitle;
        public string HeaderSubTitle
        {
            get { return _headerSubTitle; }
            set
            {
                _headerSubTitle = value;
                OnPropertyChanged(() => HeaderSubTitle);
                OnPropertyChanged(() => HasHeaderSubTitle);
            }
        }

        public bool HasHeaderSubTitle { get { return !HeaderSubTitle.IsNullOrEmpty(); } }

        private ImageSource _headerIcon;
        public ImageSource HeaderIcon
        {
            get { return _headerIcon; }
            set
            {
                _headerIcon = value;
                OnPropertyChanged(() => HeaderIcon);
            }
        }

        protected string FormatValidationPropertyWithParentPropertyName(string propertyName)
        {
            return string.Format("{0}_{1}", PropertyName, propertyName);
        }

        public virtual void Dispose()
        {
            Mediator.Instance.UnregisterIfNotInDesignMode(this);
        }
    }
}