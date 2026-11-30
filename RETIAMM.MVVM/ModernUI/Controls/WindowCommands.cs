using System.Windows;
using System.Windows.Controls;

namespace RETIAMM.MVVM.ModernUI.Controls
{
    public class WindowCommands : ItemsControl
    {
        static WindowCommands()
        {
            DefaultStyleKeyProperty.OverrideMetadata(typeof(WindowCommands), new FrameworkPropertyMetadata(typeof(WindowCommands)));
        }
    }
}
