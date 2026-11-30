using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Windows;
using System.Windows.Media;
using System.Windows.Controls;
using System.ComponentModel;
using RETIAMM.MVVM.Commands;
using RETIAMM.BL.WorkOrder;
using RETIAMM.Device;
using RETIAMM.MVVM.Helpers;
using RETIAMM.Contracts.WorkOrder;
using RETIAMM.CustomUI;
using RETIAMM.Common.Extensions;
using RETIAMM.Contracts;
using RETIAMM.CustomUI.OpenFileDialog;

namespace RETIAMM.Helpers
{
    public static class GuiHelper
    {
        public static string BrowseForFolder()
        {
            string selectedFolderPath = null;
            using (OpenDialogViewModel openFileDialog = OpenDialogViewModel.Create(null, true))
            {
                openFileDialog.ShowOnlyDirectories = true;
                WindowHelper.ShowDialog<OpenDialogView, OpenDialogViewModel>(openFileDialog);
                selectedFolderPath = openFileDialog.CurrentDirectory.IsSelected
                                        ? openFileDialog.CurrentDirectory.FullName
                                        : null;
            }

            return selectedFolderPath;
        }

        public static string BrowseForXmlFile(this RETIAMMViewModelBase vm)
        {
            OpenDialogViewModel vmOpenDialogViewMode = BrowseForFile(vm, false, Contracts.FileTypes.XML);
            string selectedFilePath = GetSelectedFilePathFromOpenDialog(vmOpenDialogViewMode);
            return selectedFilePath;
        }

        public static string BrowseForFile(this RETIAMMViewModelBase vm)
        {
            OpenDialogViewModel vmOpenDialogViewMode = BrowseForFile(vm, false, Contracts.FileTypes.AllFiles);
            string selectedFilePath = GetSelectedFilePathFromOpenDialog(vmOpenDialogViewMode);
            return selectedFilePath;
        }

        public static OpenDialogViewModel BrowseForFile(this RETIAMMViewModelBase vm, bool isSaveDialog, params FileTypes[] filters)
        {
            OpenDialogViewModel openFileDialog = OpenDialogViewModel.Create(vm, isSaveDialog, filters);
            WindowHelper.ShowDialog<OpenDialogView, OpenDialogViewModel>(openFileDialog);
            return openFileDialog;
        }

        public static string GetSelectedFilePathFromOpenDialog(OpenDialogViewModel openFileDialog)
        {
            return openFileDialog.HasFileViewItemSelected ? openFileDialog.SelectedFilePath : null;
        }

        public static string SaveToAnXmlFile()
        {
            string selectedFilePath = null;
            using (OpenDialogViewModel openFileDialog = OpenDialogViewModel.Create(null, true))
            {
                openFileDialog.AddFilter(Contracts.FileTypes.XML);
                openFileDialog.SetSelectedFilter(Contracts.FileTypes.XML);
                WindowHelper.ShowDialog<OpenDialogView, OpenDialogViewModel>(openFileDialog);
                selectedFilePath = openFileDialog.HasFileViewItemSelected ? openFileDialog.SelectedFilePath : null;
            }

            return selectedFilePath;
        }
    }
}
