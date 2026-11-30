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
using RETIAMM.Common;
using System.Diagnostics;

namespace RETIAMM.CustomUI
{
    public partial class MessageBoxFolderOpener
    {
        private readonly string _filePath;

        public MessageBoxFolderOpener(Window owner, string message, string title, string filePath)
            : this(owner, message, title, filePath, MessageBoxOptions.None)
        {
        }

        public MessageBoxFolderOpener(Window owner, string message, string title, string filePath, MessageBoxOptions options)
        {
            InitializeComponent();

            _filePath = filePath;

            WindowHelper.SetWindowOwnerIfVisible(this, owner);
            txtMessage.Text = message;
            Title = !title.IsNullOrEmpty() ? title : ResourcesHelper.AppTitle;

            image.Source = SystemIcons.Information.ToImageSource();
            ApplyOptions(options);
        }

        public static MessageBoxResult Show(Window owner, string message, string title, string filePath)
        {
            var msgboxOpener = new MessageBoxFolderOpener(owner, message, title, filePath);
            msgboxOpener.ShowDialog();
            return msgboxOpener.MessageBoxResult;
        }

        public MessageBoxResult MessageBoxResult { get; set; }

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

        private void btnOk_Click(object sender, RoutedEventArgs e)
        {
            MessageBoxResult = MessageBoxResult.OK;
            Close();
        }
        private void btnOpenFolder_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                //Process.Start("explorer.exe", _filePath);
                Process.Start(_filePath);
                Close();
            }
            catch (Exception ex)
            {
                TULogger.WriteError(ex);
                MessageBoxEx.ShowError(ex);
            }
        }
    }
}