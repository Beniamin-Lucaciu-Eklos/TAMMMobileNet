using RETIAMM.MVVM.Menu;
using RETIAMM.Common.Extensions;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace RETIAMM.WorkOrder
{
    public enum WorkOrderPerformContentType
    {
        DeviceMain,
        Installation,
        ResetCurrentDiagnostics,
        PushData,
        CommunicationManagement,
        ValveConfiguration,
        BatteryChange,
        FirmwareUpdate,
        DataReadings,
        AdvancedSettings,
        CloneConfiguration,
        SendSecuredMessages,
        MainMenu,
        LogOut,
        SupperView,
        CrossCall,
        VolumesAlignment,
        WorkOrderDetails,
        RealTime,
    }

    public class WorkOrderContent
    {
        public WorkOrderContent(MenuItemViewModel menuItem)
        {
            MenuItem = menuItem;
            ViewState = new ViewState();
        }

        public void ClearViewState()
        {
            ViewState.Value.With(x => x.Dispose());
            ViewState.Value = null;
        }

        public MenuItemViewModel MenuItem { get; private set; }

        public ViewState ViewState { get; private set; }
    }

    public class WorkOrderContents : Dictionary<WorkOrderPerformContentType, WorkOrderContent>
    {
        public void Add(WorkOrderPerformContentType key, MenuItemViewModel menuItem)
        {
            Add(key, new WorkOrderContent(menuItem));
        }

        public void ClearViewStates()
        {
            foreach (var item in this)
                item.Value.ClearViewState();
        }
    }
}
