using RETIAMM.BL.TimeLine;
using RETIAMM.Contracts.Devices;
using RETIAMM.CustomUI;
using RETIAMM.Device;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Text;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Shapes;
using RETIAMM.Common.Extensions;
using RETIAMM.Common.Events;
using RETIAMM.Contracts;
using RETIAMM.MVVM.ViewModels;
using RETIAMM.Common.Observable;
using RETIAMM.MVVM.Behaviors;
using RETIAMM.Helpers;
using RETIAMM.Commands;
using RETIAMM.Extensions;
using RETIAMM.MVVM.Helpers;
using RETIAMM.Common;
using RETIAMM.BL.Security;
using RETIAMM.BL.MDMServiceAMMReference;
using RETIAMM.MVVM.Commands;
using System.Windows.Markup;
using System.Globalization;
using System.Diagnostics;
using System.Collections.ObjectModel;
using RETIAMM.Common.IValue;
using RETIAMM.Contracts.IValue;
using ContractsResources = RETIAMM.Resources.Contracts.ResourcesHelper;
using System.Reflection;
using RETIAMM.MVVM.IValue;
using System.Linq.Expressions;

namespace RETIAMM
{
    /// <summary>
    /// Interaction logic for UCTestDeviceWindow.xaml
    /// </summary>
    public partial class TestEarlyWindow : Window
    {
        public TestEarlyWindow()
        {
            InitializeComponent();

            //BindingErrorDebugListener.SetTrace();

            //this.Loaded += new RoutedEventHandler(UCTestDeviceWindow_Loaded);

            //this.Father = new UIPFather();
            //this.DataContext = Father;

            //FatherViewModel = new TestFatherViewModel();
            //this.DataContext = FatherViewModel.Device.Value;
            //this.DataContext = this;
            //VValue = new UIP();
            OrderWM = new OrderViewModel(null);
            this.DataContext = OrderWM;
        }

        public class Pippo
        {
        }

        public virtual UIPFather Father { get; protected set; }
        public TestFatherViewModel FatherViewModel { get; protected set; }

        public OrderViewModel OrderWM { get; protected set; }

        public class OrderViewModel : RETIAMMViewModelBase
        {
            private Order order;
            private bool validationEnabled;

            private IDictionary<string, Func<string>> validationFuncs;


            public OrderViewModel(RETIAMMViewModelBase parent)
                :base(parent, "OrderViewModel")
            {
                Initialize();
            }

            protected void Initialize()
            {
                order = CreateOrder();

                order.PropertyChanged += (s, e) =>
                {
                    if (e.PropertyName == "NeedDelivery")
                    {
                    }
                };

                SubmitCommand = new SimpleCommand
                {
                    ExecuteDelegate = p =>
                    {
                        ValidationEnabled = true;
                        //bool isValid = this.IsValid;
                        if (Order.IsValid)
                            Submit();
                    },
                    CanExecuteDelegate = p => !ValidationEnabled || Order.IsValid
                };
                ResetCommand = new SimpleCommand
                {
                    ExecuteDelegate = p => ValidationEnabled = false
                };
            }

            protected IDictionary<string, Func<string>> ValidationFuncs
            {
                get { return validationFuncs; }
            }


            public bool ValidationEnabled
            {
                get { return validationEnabled; }
                set
                {
                    if (value != validationEnabled)
                    {
                        validationEnabled = value;
                        OnPropertyChanged("ValidationEnabled");
                    }
                }
            }

            private Order CreateOrder()
            {
                return new Order()
                {
                    UserName = "un"
                };
            }

            private void Submit()
            {

            }

            public Order Order
            {
                get
                {
                    return order;
                }

            }

            public SimpleCommand SubmitCommand { get; set; }
            public SimpleCommand ResetCommand { get; set; }
        }

        public class Order : RETIAMMViewModelBase
        {
            private bool? needDelivery;
            private string userName;

            public Order()
            {
                Initialize();
            }

            protected override void Initialize()
            {
                this.Disco = new RETIAMMValueInfo<string>(this, "Disco");
                this.Disco.SetValue("b");

                this.AddValidationFor<IValueInfo, ValueInfoRuleBehavior>(() => this.Disco)
                    .When(() => this.Disco.Value == "a")
                    .UseBrokenDescription(() => "Disco is 'a'")
                    .OnBehavior(x =>
                    {
                        x.ErrorBackgroundImage = ResourcesHelper.ImageErrorRequired;
                        x.Background = new SolidColorBrush(Colors.DarkOrange);
                    });

                this.AddValidationFor<IValueInfo, ValueInfoRuleBehavior>(() => this.Disco)
                    .When(() => this.Disco.Value == "b")
                    .UseBrokenDescription(() => "Disco is 'b'")
                    .OnBehavior(x =>
                    {
                        x.ErrorBackgroundImage = ResourcesHelper.ImageApproved;
                        x.Background = new SolidColorBrush(Colors.DarkGreen);
                    });

                //this.AddValidationForFatal
            }

            //public override IValueInfoRule<TProperty, TBehavior> AddValidationFor<TProperty, TBehavior>(Expression<Func<TProperty>> property)
            //{
            //    return base.AddValidationFor<TProperty, TBehavior>(property);
            //}

            //public IValueInfoRule<TProperty, TBehavior> AddValidationFor<TProperty, TBehavior>(Expression<Func<TProperty>> property)
            //    where TProperty : IValueInfo
            //    where TBehavior : ValueInfoRuleBehavior, new()
            //{
            //    return base.AddValidationFor<TProperty, TBehavior>(property);
            //}

            public RETIAMMValueInfo<string> Disco { get; protected set; }


            public string UserName
            {
                get { return userName; }
                set
                {
                    if (userName != value)
                    {
                        userName = value;
                        OnPropertyChanged("UserName");
                    }
                }
            }


            public bool? NeedDelivery
            {
                get { return needDelivery; }
                set
                {
                    if (needDelivery != value)
                    {
                        needDelivery = value;
                        OnPropertyChanged("NeedDelivery");
                    }
                }
            }
        }

        public class SimpleCommand : ICommand
        {
            public Action<object> ExecuteDelegate { get; set; }
            public Func<object, bool> CanExecuteDelegate { get; set; }


            public void Execute(object parameter)
            {
                ExecuteDelegate.Invoke(parameter);
            }

            public bool CanExecute(object parameter)
            {
                if (CanExecuteDelegate == null) return true;
                return CanExecuteDelegate.Invoke(parameter);
            }

            public event EventHandler CanExecuteChanged
            {
                add { CommandManager.RequerySuggested += value; }
                remove { CommandManager.RequerySuggested -= value; }
            }
        }

        public class UIPFather : ViewModelBase
        {
            public UIPFather(ViewModelBase parent)
                : base(parent, new ValueInfoPropertyChangedEventArgs("UIPFather"))
            {

            }
            //private static UIPro

            //public static ValueInfoPropertyChangedEventArgs FatherNamePropertyChangeArgs = ValueInfoPropertyChangedEventArgs.Create<UIPFather>(x => x.FatherName);

            //public UIPFather()
            //    : base(null)
            //{
            //    //FatherName = new ValueInfo<string>(this, FatherNamePropertyChangeArgs);
            //    //FatherName.SetValue("pippo");

            //    //this.AddValidationFor(() => FatherName)
            //    //    .When(() => FatherName.Value == "a")
            //    //    .UseBrokenDescription("FatherName is 'a'!")
            //    //    .WhenFailed(x =>
            //    //    {
            //    //        IValueInfo property = x.PropertyValue;
            //    //        property.ResetError();
            //    //        property.Error = x.BrokenDescription;
            //    //        property.ErrorBackgroundImage = ResourcesHelper.ImageErrorRequired;
            //    //    });


            //    //Child = new ValueInfo<UIPChild>(this, new ValueInfoPropertyChangedEventArgs("Child"));
            //    //Child.Value = new UIPChild(this);
            //    //Child.Value.ChildName.Value = "child name";

            //    Child = new UIPChild(this);

            //    //this.Child.Value.AddValidationFor(() => this.Child.Value.ChildName)
            //    //    .When(() => this.Child.Value.ChildName.Value == "a")
            //    //    .UseBrokenDescription("ChildName is 'aaaaaaaaaa'!")
            //    //    .WhenFailed(x =>
            //    //    {
            //    //        IValueInfo property = x.PropertyValue;
            //    //        property.ResetError();
            //    //        property.Error = x.BrokenDescription;
            //    //        property.ErrorBackgroundImage = ResourcesHelper.ImageErrorRequired;
            //    //    });

            //    //this.AddValidationFor(new ValueInfoPropertyChangedEventArgs("Child"), () => this.Child.ChildName)
            //    //    .When(() => this.Child.ChildName.Value == "b")
            //    //    .UseBrokenDescription("ChildName is 'bbbbbbbbbbbb'!")
            //    //    .WhenFailed(x =>
            //    //    {
            //    //        IValueInfo property = x.PropertyValue;
            //    //        //property.ResetError();
            //    //        //property.ValueException = new ValueException(x.BrokenDescription);
            //    //        //property.ErrorBackgroundImage = ResourcesHelper.ImageErrorRequired;
            //    //    });
            //}

            //public ValueInfo<string> FatherName { get; set; }

            private UIPChild _child;
            public UIPChild Child
            {
                get { return _child; }
                set { _child = value; OnPropertyChanged("Child"); }
            }
            //public ValueInfo<UIPChild> Child { get; set; }

            protected override void OnPropertyChanged<PropertyType>(System.Linq.Expressions.Expression<Func<PropertyType>> property)
            {
                base.OnPropertyChanged<PropertyType>(property);
            }
        }

        public class UIPChild : ViewModelBase
        {
            public UIPChild(ViewModelBase parent)
                : base(parent, new ValueInfoPropertyChangedEventArgs("UIPChild"))
            {
                ChildName = new ValueInfo<string>(this, ChildNamePropertyChangeArgs.PropertyName);
            }

            public static ValueInfoPropertyChangedEventArgs ChildNamePropertyChangeArgs = ValueInfoPropertyChangedEventArgs.Create<UIPChild>(x => x.ChildName);
            public ValueInfo<string> ChildName { get; set; }

        }

        public class TestFatherViewModel : RETIAMMViewModelBase
        {
            public TestFatherViewModel()
            {
                Initialize();
            }

            protected override void Initialize()
            {
                PracticeModel practice = PracticeModel.Create("0045", "1234", true);
                Device = new DeviceValueInfo<DeviceViewModel>(this, "Device");
                Device.SetValue(new DeviceViewModel(practice));

                //this.Device .Value
                //this.AddValidationForAlwaysInWarning(() => this.Device.Value.DeviceStatus);               

                //Device.DeviceStatus.ValueChanged += (new EventHandler<EventArgs>(DeviceStatus_ValueChanged))
                //                                            .MakeWeak(eh => Device.DeviceStatus.ValueChanged -= eh);

                //this.AddValidationForAlwaysInFatalError(() => Device.DeviceStatus).UseEarlyValidation();
                //Device.DeviceStatus.SetValue(Contracts.Devices.DeviceStatus.Maintenance);

                TestStringProperty = new RETIAMMValueInfo<string>(this, "TestStringProperty");
                /**********************************************************************************************************************/
                //WORKING:
                //this.AddValidationForLengthConstraint(() => this.TestStringProperty, 3, false);

                //this.AddValidationForFatal(() => this.TestStringProperty)
                //                .When(() => this.TestStringProperty.Value.IsNullOrEmpty())
                //                .UseBrokenDescription(() => "NULL");
                /**********************************************************************************************************************/


                //this.AddValidationForFatal(() => this.TestStringProperty)
                //.When(() => this.TestStringProperty.Value.IsNullOrEmpty());            

                TestSimpleChild = new TestChildViewModel(this);

                //this.AddValidationForLengthConstraint(() => this.TestSimpleChild.Pippo, 3, false);

                //this.TestSimpleChild.AddValidationForFatal(() => this.TestSimpleChild.Pippo)
                //                .When(() => this.TestSimpleChild.Pippo.Value.IsNullOrEmpty())
                //                .UseBrokenDescription(() => "Pippo ERROR");



                //this.AddValidationForFatal(() => this.TestSimpleChild.Pippo, () => "Pippo ERROR FATHER")
                //    .When(() => this.TestSimpleChild.Pippo.Value.IsNullOrEmpty());

                //this.TestSimpleChild.Pippo.ValueChanged += Pippo_ValueChanged;

                //this.AddValidationForFatal(() => this.TestSimpleChild).WhenNot(() => this.TestSimpleChild.IsValid);

            }

            private void DeviceStatus_ValueChanged(object sender, EventArgs e)
            {
            }

            public DeviceValueInfo<DeviceViewModel> Device { get; protected set; }

            public RETIAMMValueInfo<string> TestStringProperty { get; protected set; }

            public TestChildViewModel TestSimpleChild { get; protected set; }
        }

        public class TestChildViewModel : RETIAMMViewModelBase
        {
            public TestChildViewModel(RETIAMMViewModelBase parent)
                : base(parent)
            {
                Initialize();
            }

            protected override void Initialize()
            {
                Pippo = new RETIAMMValueInfo<string>(this, "Pippo");
                Pippo.Value = "simple pippo";
            }

            public RETIAMMValueInfo<string> Pippo { get; set; }
        }

        //public DeviceIdentityViewModel DeviceIdentity { get; protected set; }


        //public UIProperty<string> PDR { get { return DeviceContext.Pdr; } }

        private void btnToggleDeviceStatus_Click(object sender, RoutedEventArgs e)
        {

            OrderWM.SubmitCommand.Execute(null);

            //if (FatherViewModel.Device.Value.DeviceStatus.Value == DeviceStatus.Normal)
            //{
            //    FatherViewModel.Device.Value.DeviceStatus.SetValue(Contracts.Devices.DeviceStatus.Maintenance);
            //}
            //else
            //    FatherViewModel.Device.Value.DeviceStatus.SetValue(Contracts.Devices.DeviceStatus.Normal);
        }

        void Pippo_ValueChanged(object sender, EventArgs e)
        {
            //FatherViewModel.RaiseOnPropertyChanged("TestSimpleChild");
            //FatherViewModel.RaiseOnPropertyChanged(null);

            //if (PDR.Value != "hhhh")
            //    PDR.SetValue("hhhh");
            //else
            //    PDR.SetValue("2222");
        }

        private void UCTestDeviceWindow_Loaded(object sender, RoutedEventArgs e)
        {
            PracticeModel practice = PracticeModel.Create("0099", "1234", true);
            using (ServiceViewModel vmService = new ServiceViewModel(practice))
            {
                WindowHelper.ShowDialog<ServiceWindow, ServiceViewModel>(vmService);
            }
        }
    
        private void btnPippo2_Click(object sender, RoutedEventArgs e)
        {
            //PracticeModel practice = GetFirstAvailablePractice();
            //PracticePerformCommand cmdPerform = new PracticePerformCommand(() => practice, () => true);
            //cmdPerform.Execute();
        }

        private static PracticeModel GetFirstAvailablePractice()
        {
            TimeLineModel timeLine = new TimeLineModel();
            timeLine.LoadActivePractices(onlyToBeCompleted: false);
            PracticeModel practice = timeLine.Practices.First();
            return practice;
        }

        bool _toggle;
        private void btnRaiseOnPropertyChange_Click(object sender, RoutedEventArgs e)
        {
            //this.FatherViewModel.RaiseOnPropertyChanged("TestSimpleChild");
            //this.FatherViewModel.RaiseOnPropertyChanged("TestSimpleChild");
            //IValueInfoValidationStatus results = new  ValueInfoValidationResults(null);

            //if (Father != null)
            //{
            //    if (!_toggle)
            //    {
            //        _toggle = true;
            //        //Father.Child.Value.ChildName.ErrorBackgroundImage = ResourcesHelper.ImageErrorRequired;
            //    }
            //    else
            //    {
            //        //Father.Child.Value.ChildName.ErrorBackgroundImage = null;
            //    }

            //    results = Father.Validate();
            //}

            //if (this.FatherViewModel != null)
            //{
            //    results = this.FatherViewModel.Validate();
            //}

            //MessageBox.Show("Results: " + results.ToString());
        }
    }


    //    public static readonly DependencyProperty IsUIValidationErrorSinkProperty =
    //DependencyProperty.RegisterAttached("IsUIValidationErrorSink",
    //                                    typeof(bool),
    //                                    typeof(TestEarlyWindow),
    //                                    new PropertyMetadata(false, IsErrorSinkPropertyChangedCallback));

    //public static bool GetIsUIValidationErrorSink(DependencyObject d)
    //{
    //    return (bool)obj.GetValue(IsUIValidationErrorSinkProperty);
    //}

    //public static void SetIsUIValidationErrorSink(DependencyObject d, object value)
    //{
    //    obj.SetValue(IsUIValidationErrorSinkProperty, value);
    //}

    //private static void IsErrorSinkPropertyChangedCallback(DependencyObject dependencyObject, DependencyPropertyChangedEventArgs e)
    //{
    //    var control = dependencyObject as FrameworkElement;
    //    if (control == null)
    //        throw new ArgumentException("IsUIValidationErrorSink property could be attached only to FrameworkElement descendants");

    //    control.AddHandler(Validation.ErrorEvent, new RoutedEventHandler(HandleErrorEvent));
    //}

    //private static void HandleErrorEvent(object sender, RoutedEventArgs e)
    //{
    //    var args = (ValidationErrorEventArgs)e;
    //    if (!(args.Error.RuleInError is UIValidationRule)) return;

    //    var sinkControl = (FrameworkElement)sender;
    //    var sink = sinkControl.DataContext as IUIValidationErrorSink;
    //    if (sink == null)
    //    {
    //        PresentationTraceSources.DataBindingSource.TraceEvent(TraceEventType.Error, 0, "UIValidation.IsUIValidationErrorSink attached property's HandleError encountered an error: DataContext does not implement IUIValidationErrorSink");
    //        return;
    //    }

    //    // filter out rules that are not UiValidationRule - we're handling only these
    //    var error = Validation.GetErrors((DependencyObject)args.OriginalSource)
    //        .FirstOrDefault(err => err.RuleInError is UIValidationRule);

    //    var bindingExpression = (BindingExpression)args.Error.BindingInError;
    //    string propertyPath = bindingExpression.ParentBinding.Path.Path;

    //    if (error == null)
    //    {
    //        sink.RemoveUIValidationError(propertyPath);
    //    }
    //    else
    //    {
    //        var errorMessage = (string)error.ErrorContent;
    //        sink.AddUIValidationError(propertyPath, errorMessage);
    //    }

    //    args.Handled = true;
    //}

    //public interface IUIValidationErrorSink
    //{
    //    void AddUIValidationError(string propertyPath, string errorContent);
    //    void RemoveUIValidationError(string propertyPath);
    //}

    //class VM : IUIValidationErrorSink
    //{
    //    private Dictionary<string, string> _uiErrors = new Dictionary<string, string>();

    //    public VM()
    //    {
    //        Ok = new RelayCommand(DoOk, () => CanOk(null));
    //    }

    //    public int Value { get; set; }
    //    public ICommand Ok { get; set; }

    //    private void DoOk()
    //    {
    //        // Do something useful
    //    }

    //    private bool CanOk(object _)
    //    {
    //        return _uiErrors.Count() == 0;
    //    }

    //    void IUIValidationErrorSink.AddUIValidationError(string propertyPath, string errorContent)
    //    {
    //        _uiErrors[propertyPath] = errorContent;
    //    }

    //    void IUIValidationErrorSink.RemoveUIValidationError(string propertyPath)
    //    {
    //        _uiErrors.Remove(propertyPath);
    //    }
    //}

    //public abstract class UIValidationRule : ValidationRule
    //{
    //    public string DefaultErrorMessage { get; set; }
    //}

    //public sealed class RelayUIValidationRule : UIValidationRule
    //{
    //    private readonly Func<string, CultureInfo, string> _validator;

    //    /// <param name="validator">Mapper from string value to error or null if validation succeeded</param>
    //    public RelayUIValidationRule(Func<string, CultureInfo, string> validator)
    //    {
    //        _validator = validator;
    //    }

    //    public override ValidationResult Validate(object value, CultureInfo cultureInfo)
    //    {
    //        var str = (string)value;
    //        string err = _validator(str, cultureInfo);
    //        return err == null ? ValidationResult.ValidResult : new ValidationResult(false, err);
    //    }
    //}

    //public class ValidatedBinding : Binding
    //{
    //    private UIValidationRule _uiValidation;

    //    public ValidatedBinding()
    //    {
    //        NotifyOnValidationError = true;
    //        UpdateSourceTrigger = UpdateSourceTrigger.PropertyChanged;
    //    }

    //    public UIValidationRule UIValidation
    //    {
    //        get { return _uiValidation; }
    //        set
    //        {
    //            if (_uiValidation != null)
    //                ValidationRules.Remove(_uiValidation);
    //            _uiValidation = value;
    //            if (_uiValidation != null)
    //                ValidationRules.Add(_uiValidation);
    //        }
    //    }
    //}

    //internal delegate bool TryParseFunc<T>(string source, CultureInfo cultureInfo, out T result);

    //public abstract class UIValidationExtensionBase<T> : MarkupExtension
    //{
    //    private readonly string _customErrorMessage;
    //    private readonly TryParseFunc<T> _tryParseFunc;

    //    internal UIValidationExtensionBase(string customErrorMessage, TryParseFunc<T> tryParseFunc)
    //    {
    //        _customErrorMessage = customErrorMessage;
    //        _tryParseFunc = tryParseFunc;
    //    }

    //    /// <summary>
    //    /// Specifies that empty string and null values should be allowed by the validation mechanism. 
    //    /// False by default.
    //    /// </summary>
    //    public bool AllowNulls { get; set; }

    //    public override object ProvideValue(IServiceProvider serviceProvider)
    //    {
    //        Func<string, CultureInfo, string> validation =
    //            (s, c) =>
    //            {
    //                if (AllowNulls && String.IsNullOrEmpty(s))
    //                    return null;
    //                T result;
    //                bool success = _tryParseFunc(s, c, out result);
    //                return success ? null : _customErrorMessage;
    //            };

    //        return new RelayUIValidationRule(validation)
    //        {
    //            DefaultErrorMessage = _customErrorMessage
    //        };
    //    }
    //}

    //[MarkupExtensionReturnType(typeof(UIValidationRule))]
    //public class IntUIValidationExtension : UIValidationExtensionBase<int>
    //{
    //    public IntUIValidationExtension()
    //        : this("Incorrect number format")
    //    {
    //    }

    //    public IntUIValidationExtension(string customErrorMessage)
    //        : base(customErrorMessage, (string s, CultureInfo c, out int result) => int.TryParse(s, NumberStyles.Integer, c, out result))
    //    {
    //    }
    //}

    //[MarkupExtensionReturnType(typeof(UIValidationRule))]
    //public class DateTimeUIValidationExtension : UIValidationExtensionBase<DateTime>
    //{
    //    public DateTimeUIValidationExtension()
    //        : this("Incorrect date/time format")
    //    {
    //    }

    //    public DateTimeUIValidationExtension(string customErrorMessage)
    //        : base(customErrorMessage, (string s, CultureInfo c, out DateTime result) => DateTime.TryParse(s, c, DateTimeStyles.None, out result))
    //    {
    //    }
    //}

}
