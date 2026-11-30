using RETIAMM.Common;
using RETIAMM.CustomUI;
using RETIAMM.MVVM.Helpers;
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO.MemoryMappedFiles;
using System.Linq;
using System.Runtime.InteropServices;
using System.Text;

namespace RETIAMM
{
    public class SingletonAppChecker : IDisposable
    {
        public enum StatusValues
        {
            Hold,
            AnotherInstanceIsRunning,
            AnotherInstanceIsRunningInAnotherSession,
        }

        private const int SW_RESTORE = 9;

        [DllImport("user32.dll", SetLastError = true, CharSet = CharSet.Auto)]
        private static extern bool ShowWindow(IntPtr hwnd, int nCmdShow);

        [DllImport("user32.dll", SetLastError = true, CharSet = CharSet.Auto)]
        private static extern bool SetForegroundWindow(IntPtr hWnd);

        [DllImport("user32.dll", SetLastError = true, CharSet = CharSet.Auto)]
        private static extern bool IsIconic(IntPtr handle);

        private MemoryMappedFile _memoryMap;

        public SingletonAppChecker()
        {
            try
            {
                _memoryMap = MemoryMappedFile.CreateOrOpen(ResourcesHelper.AppTitle + "Mobile", sizeof(int), MemoryMappedFileAccess.ReadWrite);

                using (MemoryMappedViewAccessor view = _memoryMap.CreateViewAccessor())
                {
                    Process process = null;
                    int existingProcessId = view.ReadInt32(0L);

                    if (existingProcessId != 0)
                    {
                        try
                        {
                            process = Process.GetProcessById(existingProcessId);
                        }
                        catch
                        {
                            //intentionally empty    
                        }
                    }

                    if (process == null)
                    {
                        this.Status = StatusValues.Hold;
                        view.Write(0L, Process.GetCurrentProcess().Id);
                        view.Flush();
                    }
                    else if (process.SessionId == Process.GetCurrentProcess().SessionId)
                    {
                        TULogger.WriteWarning("Another application instance is running in this session (sid={0}, pid={1})", process.SessionId, process.Id);

                        this.Status = StatusValues.AnotherInstanceIsRunning;

                        if (IsIconic(process.MainWindowHandle))
                            ShowWindow(process.MainWindowHandle, SW_RESTORE);

                        SetForegroundWindow(process.MainWindowHandle);
                    }
                    else
                    {
                        TULogger.WriteWarning("Another application instance is running in another session (sid={0}, pid={1})", process.SessionId, process.Id);
                        this.Status = StatusValues.AnotherInstanceIsRunningInAnotherSession;
                    }
                }
            }
            catch (Exception ex)
            {
                TULogger.WriteError(ex);
                throw;
            }
        }

        public StatusValues Status { get; protected set; }

        public void Dispose()
        {
            if (_memoryMap != null)
                _memoryMap.Dispose();
        }
    }
}
