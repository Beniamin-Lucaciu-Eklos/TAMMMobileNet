#if(DEBUG)

using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Windows;
using System.Diagnostics;

namespace RETIAMM
{
    public class BindingErrorDebugListener : DefaultTraceListener
    {
        private static BindingErrorDebugListener _listener;
        private StringBuilder _sbMessage = new StringBuilder();

        private BindingErrorDebugListener()
        {
        }

        public static void SetTrace()
        {
            SetTrace(SourceLevels.Error, TraceOptions.None);
        }

        public static void SetTrace(SourceLevels level, TraceOptions options)
        {
            if (_listener == null)
            {
                _listener = new BindingErrorDebugListener();
                PresentationTraceSources.DataBindingSource.Listeners.Add(_listener);
            }

            _listener.TraceOutputOptions = options;
            PresentationTraceSources.DataBindingSource.Switch.Level = level;
        }

        public static void CloseTrace()
        {
            if (_listener != null)
            {
                _listener.Flush();
                _listener.Close();
                PresentationTraceSources.DataBindingSource.Listeners.Remove(_listener);
            }
        }

        public override void Write(string message)
        {
            _sbMessage.Append(message);
        }

        public override void WriteLine(string message)
        {
            _sbMessage.Append(message);

            var messageLine = _sbMessage.ToString();

            Application.Current.Dispatcher.BeginInvoke(System.Windows.Threading.DispatcherPriority.Normal, new System.Windows.Threading.DispatcherOperationCallback(delegate
            {
                Console.WriteLine(messageLine);
                //MessageBox.Show(messageLine, "Binding Error", MessageBoxButton.OK, MessageBoxImage.Error); 
                return null;
            }), null);
        }
    }
}
#endif