using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Windows;
using System.Windows.Controls;
using RETIAMM.Common.Extensions;
using RETIAMM.MVVM.Helpers;
using RETIAMM.Common.Helpers;

namespace RETIAMM.CustomUI
{
    public partial class MessageBoxEx : INotifyPropertyChanged
    {
        public MessageBoxEx(Window owner, string message, string title, MessageBoxButton button, MessageBoxImage icon, MessageBoxResult defaultResult, MessageBoxOptions options)
            : this(owner, message, title, button, icon, defaultResult, options, null)
        {
        }

        public MessageBoxEx(Window owner, string message, string title, MessageBoxButton button, MessageBoxImage icon, MessageBoxResult defaultResult, MessageBoxOptions options, string additionInformation)
        {
            InitializeComponent();

            WindowHelper.SetWindowOwnerIfVisible(this, owner);
            txtMessage.Text = message;
            Title = !title.IsNullOrEmpty() ? title : ResourcesHelper.AppTitle;

            CreateButtons(button, defaultResult);
            CreateImage(icon);
            ApplyOptions(options);
            SetAdditionalInformation(additionInformation);
        }

        private static MessageBoxResult Show(Window owner, string message, string title, MessageBoxButton button, MessageBoxImage icon, MessageBoxResult defaultResult, MessageBoxOptions options, string additionInformation)
        {
            var messageBox = new MessageBoxEx(owner, message, title, button, icon, defaultResult, options, additionInformation);
            messageBox.ShowDialog();
            return messageBox.MessageBoxResult;
        }

        public static MessageBoxResult ShowInformation(string message)
        {
            return Show(null, message, null, MessageBoxButton.OK, MessageBoxImage.Information, MessageBoxResult.OK, MessageBoxOptions.None, null);
        }

        public static MessageBoxResult ShowInformation(string message, string title)
        {
            return Show(null, message, title, MessageBoxButton.OK, MessageBoxImage.Information, MessageBoxResult.OK, MessageBoxOptions.None, null);
        }

        public static MessageBoxResult ShowInformation(string message, string title, string additionInformation)
        {
            return Show(null, message, title, MessageBoxButton.OK, MessageBoxImage.Information, MessageBoxResult.OK, MessageBoxOptions.None, additionInformation);
        }

        public static MessageBoxResult ShowInformation(Window owner, string message)
        {
            return Show(owner, message, null, MessageBoxButton.OK, MessageBoxImage.Information, MessageBoxResult.OK, MessageBoxOptions.None, null);
        }

        public static MessageBoxResult ShowInformation(Window owner, string message, string title)
        {
            return Show(owner, message, title, MessageBoxButton.OK, MessageBoxImage.Information, MessageBoxResult.OK, MessageBoxOptions.None, null);
        }

        public static MessageBoxResult ShowInformation(Window owner, string message, string title, string additionInformation)
        {
            return Show(owner, message, title, MessageBoxButton.OK, MessageBoxImage.Information, MessageBoxResult.OK, MessageBoxOptions.None, additionInformation);
        }

        public static MessageBoxResult ShowError(Exception ex)
        {
            return Show(null, ex.Message, null, MessageBoxButton.OK, MessageBoxImage.Error, MessageBoxResult.OK, MessageBoxOptions.None, null);
        }

        public static MessageBoxResult ShowError(Exception ex, string title)
        {
            return Show(null, ex.Message, title, MessageBoxButton.OK, MessageBoxImage.Error, MessageBoxResult.OK, MessageBoxOptions.None, null);
        }

        public static MessageBoxResult ShowError(Exception ex, string title, string additionInformation)
        {
            return Show(null, ex.Message, title, MessageBoxButton.OK, MessageBoxImage.Error, MessageBoxResult.OK, MessageBoxOptions.None, additionInformation);
        }

        public static MessageBoxResult ShowError(Window owner, Exception ex, string title)
        {
            return Show(owner, ex.Message, title, MessageBoxButton.OK, MessageBoxImage.Error, MessageBoxResult.OK, MessageBoxOptions.None, null);
        }

        public static MessageBoxResult ShowError(Window owner, Exception ex, string title, string additionInformation)
        {
            return Show(owner, ex.Message, title, MessageBoxButton.OK, MessageBoxImage.Error, MessageBoxResult.OK, MessageBoxOptions.None, additionInformation);
        }

        public static MessageBoxResult ShowError(string message)
        {
            return Show(null, message, null, MessageBoxButton.OK, MessageBoxImage.Error, MessageBoxResult.OK, MessageBoxOptions.None, null);
        }

        public static MessageBoxResult ShowError(string message, string title)
        {
            return Show(null, message, title, MessageBoxButton.OK, MessageBoxImage.Error, MessageBoxResult.OK, MessageBoxOptions.None, null);
        }

        public static MessageBoxResult ShowError(string message, string title, string additionInformation)
        {
            return Show(null, message, title, MessageBoxButton.OK, MessageBoxImage.Error, MessageBoxResult.OK, MessageBoxOptions.None, additionInformation);
        }

        public static MessageBoxResult ShowError(Window owner, string message)
        {
            return Show(owner, message, null, MessageBoxButton.OK, MessageBoxImage.Error, MessageBoxResult.OK, MessageBoxOptions.None, null);
        }

        public static MessageBoxResult ShowError(Window owner, string message, string title)
        {
            return Show(owner, message, title, MessageBoxButton.OK, MessageBoxImage.Error, MessageBoxResult.OK, MessageBoxOptions.None, null);
        }

        public static MessageBoxResult ShowError(Window owner, string message, string title, string additionInformation)
        {
            return Show(owner, message, title, MessageBoxButton.OK, MessageBoxImage.Error, MessageBoxResult.OK, MessageBoxOptions.None, additionInformation);
        }

        public static MessageBoxResult ShowQuestion(string message, string title)
        {
            return ShowQuestion(null, message, title, false, null);
        }

        public static MessageBoxResult ShowQuestion(string message, string title, bool showCancel)
        {
            return ShowQuestion(null, message, title, showCancel, null);
        }

        public static MessageBoxResult ShowQuestion(Window owner, string message, string title, bool showCancel, string additionInformation)
        {
            return Show(owner, message, title, showCancel ? MessageBoxButton.YesNoCancel : MessageBoxButton.YesNo, MessageBoxImage.Question, MessageBoxResult.Yes, MessageBoxOptions.None, additionInformation);
        }

        //public static MessageBoxResult ShowWarning(string message, bool showCancel )
        //{
        //    return ShowWarning(null, message, showCancel, options);
        //}

        //public static MessageBoxResult ShowWarning(Window owner, string message, bool showCancel )
        //{
        //    return Show(owner, message, showCancel ? MessageBoxButton.OKCancel : MessageBoxButton.OK, MessageBoxImage.Warning, MessageBoxResult.OK, options);
        //}

        public MessageBoxResult MessageBoxResult { get; set; }

        private void ApplyVisibilityForButtons(Visibility btnOkVisibility, Visibility btnYesVisibility, Visibility btnNoVisibility, Visibility btnCancelVisibility)
        {
            btnOk.Visibility = btnOkVisibility;
            btnYes.Visibility = btnYesVisibility;
            btnNo.Visibility = btnNoVisibility;
            btnCancel.Visibility = btnCancelVisibility;
        }

        private void CreateButtons(MessageBoxButton button, MessageBoxResult defaultResult)
        {
            System.Windows.Visibility collapsedVisibility = System.Windows.Visibility.Collapsed;
            System.Windows.Visibility visibleVisibility = System.Windows.Visibility.Visible;

            ApplyVisibilityForButtons(collapsedVisibility, collapsedVisibility, collapsedVisibility, collapsedVisibility);

            switch (button)
            {
                case MessageBoxButton.OK:
                    ApplyVisibilityForButtons(visibleVisibility, collapsedVisibility, collapsedVisibility, collapsedVisibility);
                    AssignPropertiesForOkButton(defaultResult);
                    break;

                case MessageBoxButton.OKCancel:
                    ApplyVisibilityForButtons(visibleVisibility, collapsedVisibility, collapsedVisibility, visibleVisibility);
                    AssignPropertiesForOkButton(defaultResult);
                    AssignPropertiesForCancelButton(defaultResult);
                    break;

                case MessageBoxButton.YesNoCancel:
                    ApplyVisibilityForButtons(collapsedVisibility, visibleVisibility, visibleVisibility, visibleVisibility);
                    AssignPropertiesForYesButton(defaultResult);
                    AssignPropertiesForNoButton(defaultResult);
                    AssignPropertiesForCancelButton(defaultResult);
                    break;

                case MessageBoxButton.YesNo:
                    ApplyVisibilityForButtons(collapsedVisibility, visibleVisibility, visibleVisibility, collapsedVisibility);
                    AssignPropertiesForYesButton(defaultResult);
                    AssignPropertiesForNoButton(defaultResult);
                    break;

                default:
                    throw new ArgumentOutOfRangeException(ResourcesHelper.FindResourceString("Button"));
            }
        }

        private void AssignPropertiesForButton(Button button, MessageBoxResult result, MessageBoxResult defaultResult)
        {
            button.IsDefault = result == defaultResult;
            button.Tag = result;
            button.Click += ButtonClick;
        }

        private void AssignPropertiesForOkButton(MessageBoxResult defaultResult)
        {
            AssignPropertiesForButton(btnOk, MessageBoxResult.OK, defaultResult);
        }

        private void AssignPropertiesForCancelButton(MessageBoxResult defaultResult)
        {
            AssignPropertiesForButton(btnCancel, MessageBoxResult.Cancel, defaultResult);
        }

        private void AssignPropertiesForYesButton(MessageBoxResult defaultResult)
        {
            AssignPropertiesForButton(btnYes, MessageBoxResult.Yes, defaultResult);
        }

        private void AssignPropertiesForNoButton(MessageBoxResult defaultResult)
        {
            AssignPropertiesForButton(btnNo, MessageBoxResult.No, defaultResult);
        }

        private void ButtonClick(object sender, RoutedEventArgs e)
        {
            MessageBoxResult = (MessageBoxResult)(sender as Button).Tag;
            Close();
        }

        private void CreateImage(MessageBoxImage icon)
        {
            switch (icon)
            {
                case MessageBoxImage.None:
                    image.Visibility = Visibility.Collapsed;
                    break;
                case MessageBoxImage.Information:
                    image.Source = SystemIcons.Information.ToImageSource();
                    break;
                case MessageBoxImage.Question:
                    image.Source = SystemIcons.Question.ToImageSource();
                    break;
                case MessageBoxImage.Warning:
                    image.Source = SystemIcons.Warning.ToImageSource();
                    break;
                case MessageBoxImage.Error:
                    image.Source = SystemIcons.Error.ToImageSource();
                    break;
                default:
                    throw new ArgumentOutOfRangeException(ResourcesHelper.FindResourceString("Icon"));
            }
        }

        private void ApplyOptions(MessageBoxOptions options)
        {
            if ((options & MessageBoxOptions.RightAlign) == MessageBoxOptions.RightAlign)
            {
                txtMessage.TextAlignment = TextAlignment.Right;
            }
            if ((options & MessageBoxOptions.RtlReading) == MessageBoxOptions.RtlReading)
            {
                FlowDirection = FlowDirection.RightToLeft;
            }
        }

        public void SetAdditionalInformation(string additionalInformation)
        {
            expShowAdditionalInformation.Visibility = additionalInformation.IsNullOrWhiteSpace() ? Visibility.Collapsed : Visibility.Visible;
            txtAdditionalInformation.Text = additionalInformation;
        }

        public event PropertyChangedEventHandler PropertyChanged;

        protected virtual void OnPropertyChanged(string propertyName)
        {
            var handler = this.PropertyChanged;
            if (handler != null)
                handler(this, new PropertyChangedEventArgs(propertyName));
        }
    }
}