using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading;
using System.Windows;
using System.Windows.Threading;

namespace RETIAMM.Common.Extensions
{
    public static class ThreadExtensions
    {
        public static Thread CreateLocalizedBackgroundThread<T>(this T obj, Action work, string name) where T : class
        {
            Thread newThread = new Thread(new ThreadStart(work));
            newThread.Name = name;
            newThread.IsBackground = true;
            newThread.CurrentCulture = Thread.CurrentThread.CurrentCulture;
            newThread.CurrentUICulture = Thread.CurrentThread.CurrentUICulture;
            return newThread;
        }
    }
}
