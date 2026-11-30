using RETIAMM.MVVM.ViewModels;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Windows;
using RETIAMM.Common.Events;
using RETIAMM.Common.Extensions;
using RETIAMM.MVVM.Views;
using System.Windows.Input;

namespace RETIAMM.MVVM.Helpers
{
    public static class WindowHelper
    {
        public static void SetWindowOwnerIfVisible(Window childWindow, Window owner)
        {
            if (owner != null && owner.IsVisible)
                childWindow.Owner = owner;
        }

        public static void Show<TView, TViewModel>(TViewModel dataContext, EventHandler closed)
            where TView : WindowBase, new()
            where TViewModel : ViewModelBase
        {
            Show<TView, TViewModel>(WindowHelper.GetLastWindow(), dataContext, closed);
        }

        public static void Show<TView, TViewModel>(Window owner, TViewModel dataContext, EventHandler closed)
            where TView : WindowBase, new()
            where TViewModel : ViewModelBase
        {
            Window win = CreateWindow<TView, TViewModel>(owner, dataContext);
            if (closed != null)
                win.Closed += closed;
            win.Show();
        }

        public static void ShowDialog<TView, TViewModel>(TViewModel dataContext)
            where TView : WindowBase, new()
            where TViewModel : ViewModelBase
        {
            ShowDialog<TView, TViewModel>(WindowHelper.GetLastWindow(), dataContext);
        }

        public static void ShowDialog<TView, TViewModel>(Window owner, TViewModel dataContext)
            where TView : WindowBase, new()
            where TViewModel : ViewModelBase
        {
            Window win = CreateWindow<TView, TViewModel>(owner, dataContext);
            win.ShowDialog();
        }

        public static Window CreateWindow<TView, TViewModel>(Window owner, TViewModel dataContext)
            where TView : WindowBase, new()
            where TViewModel : ViewModelBase
        {
            bool isCursorOverridden = true;
            Cursor previousOwnerCursor = Cursors.None;
            Cursor previousCursor = Mouse.OverrideCursor;

            if (owner != null)
            {
                previousOwnerCursor = owner.Cursor;
                owner.Cursor = Cursors.Wait;
            }

            Mouse.OverrideCursor = Cursors.Wait;

            WindowBase win = new TView();

            SetWindowOwnerIfVisible(win, owner);

            win.DataContext = dataContext;

            if (dataContext != null)
            {
                dataContext.CloseRequest += ((EventHandler<CloseViewRequestEventArgs>)((s, e) =>
                {
                    try
                    {
                        win.Close(e.Result != CloseViewResult.Cancel);
                    }
                    catch (InvalidOperationException)
                    {
                        win.Close();
                    }
                })).MakeWeak(eh => dataContext.CloseRequest -= eh);

                dataContext.EndEdit += ((EventHandler<EventArgs>)((s, e) =>
                {
                    try
                    {
                        win.OnEndEdit(e);
                    }
                    catch (InvalidOperationException)
                    {
                        //intentionally empty
                    }
                })).MakeWeak(eh => dataContext.EndEdit -= eh);

                win.Loaded += (s, e) =>
                {
                    dataContext.OnUILoaded();
                };

                win.CloseRequest += ((EventHandler<CloseViewRequestEventArgs>)((s, e) =>
                {
                    try
                    {
                        dataContext.OnViewCloseRequest(e);
                    }
                    catch (InvalidOperationException)
                    {
                        win.Close();
                    }
                })).MakeWeak(eh => win.CloseRequest -= eh);
            }

            win.Activated += (sender, e) =>
            {
                if (isCursorOverridden)
                {
                    if (owner != null)
                    {
                        owner.Dispatcher.Invoke(new Action(() => owner.Cursor = previousOwnerCursor));
                    }
                    Mouse.OverrideCursor = previousCursor;
                    isCursorOverridden = false;
                }
            };

            return win;
        }

        public static Window GetLastWindow()
        {
            Window window = Application.Current.Windows.Cast<Window>().LastOrDefault();
            return window;
        }

        public static Window GetLastActiveWindow()
        {
            return Application.Current.Windows.OfType<Window>().OrderByDescending(x => x.IsActive).FirstOrDefault();
        }
    }
}