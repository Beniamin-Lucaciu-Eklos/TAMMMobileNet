using System;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Windows.Input;
using RETIAMM.Common.Observable;
using RETIAMM.MVVM.ViewModels;
using RETIAMM.Common.Extensions;
using RETIAMM.Common.Events;
using System.Windows.Media;
using System.Windows;
using System.Windows.Controls;
using RETIAMM.MVVM.Commands;
using RETIAMM.Common.IValue;

namespace RETIAMM.MVVM.Menu
{
    public class MenuItemViewModel : ViewModelBase
    {
        private ObservableCollectionEx<MenuItemViewModel> _childMenuItems;

        public MenuItemViewModel(MenuItemViewModel parent, string propertyName, string title, GlyphText menuGlyphText, ICommand command)
            : this(parent, propertyName, title, menuGlyphText, command, false)
        {
        }

        public MenuItemViewModel(MenuItemViewModel parent, string propertyName, string title, GlyphText menuGlyphText, ICommand command,
                                    bool validateAfterUILoaded)
            : base(parent, propertyName, validateAfterUILoaded)
        {
            MenuTitle = title;
            MenuGlyphText = menuGlyphText;
            Command = command;
            MenuVisibility = Visibility.Visible;
            _childMenuItems = SetupChildMenuItems();
        }

        public new MenuItemViewModel Parent { get; protected set; }

        public bool HasParent
        {
            get { return Parent != null; }
        }

        private GlyphText _menuGlyphText;
        public GlyphText MenuGlyphText
        {
            get { return _menuGlyphText; }
            set
            {
                _menuGlyphText = value;
                OnPropertyChanged(() => MenuGlyphText);
            }
        }

        private string _menuTitle;
        public string MenuTitle
        {
            get { return _menuTitle; }
            set
            {
                _menuTitle = value;
                OnPropertyChanged(() => MenuTitle);
            }
        }

        private bool _isEnabled;
        public bool IsEnabled
        {
            get { return _isEnabled; }
            set
            {
                if (_isEnabled != value)
                {
                    _isEnabled = value;
                    OnPropertyChanged(() => IsEnabled);
                }
            }
        }

        private bool _isSelected;
        public bool IsSelected
        {
            get { return _isSelected; }
            set { _isSelected = value; OnPropertyChanged(() => IsSelected); }
        }

        private ICommand _command;
        public virtual ICommand Command { get { return _command; } set { AssignCommand(value); } }

        private Visibility _menuVisibility;
        public Visibility MenuVisibility
        {
            get { return _menuVisibility; }
            set
            {
                if (_menuVisibility != value)
                {
                    _menuVisibility = value;
                    OnPropertyChanged(() => MenuVisibility);
                }
            }
        }

        private DataTemplate _menuDataTemplate;
        public DataTemplate MenuDataTemplate
        {
            get { return _menuDataTemplate; }
            set { _menuDataTemplate = value; OnPropertyChanged(() => MenuDataTemplate); }
        }

        protected virtual void AssignCommand(ICommand command)
        {
            _command = command;
            if (_command != null)
            {
                IsEnabled = _command.CanExecute(this);
                _command.CanExecuteChanged += new EventHandler(OnCommandCanExecuteChanged).MakeWeak(eh => _command.CanExecuteChanged -= eh);
            }
        }

        protected virtual void OnCommandCanExecuteChanged(object sender, EventArgs e)
        {
            bool canExecute = _command.CanExecute(null);
            IsEnabled = canExecute;
        }

        public ObservableCollectionEx<MenuItemViewModel> ChildMenuItems { get { return _childMenuItems; } set { _childMenuItems = value; } }

        public bool HasChildren
        {
            get { return ChildMenuItems != null && ChildMenuItems.Count > 0; }
        }

        protected virtual ObservableCollectionEx<MenuItemViewModel> SetupChildMenuItems()
        {
            ObservableCollectionEx<MenuItemViewModel> menuItems = new ObservableCollectionEx<MenuItemViewModel>();
            return menuItems;
        }

        public override string ToString()
        {
            return string.Format("{0} {1}", MenuTitle, base.ToString());
        }
    }
}
