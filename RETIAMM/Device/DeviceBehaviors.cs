using RETIAMM.Contracts.Devices;
using RETIAMM.MVVM.Helpers;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Windows;
using System.Windows.Media;
using RETIAMM.Contracts.IValue;
using RETIAMM.Common.IValue;
using RETIAMM.Contracts;
using RETIAMM.Common.Extensions;
using RETIAMM.Contracts.Devices.Enigma;
using System.Globalization;

namespace RETIAMM.Device
{
    public abstract class DeviceBehavior<T> : ValueInfoBehaviorBase
    {
        public DeviceBehavior(DeviceValueInfo<T> property)
            : base(property)
        {
            ApplyAlways = true;
        }

        public new DeviceValueInfo<T> Property { get { return base.Property as DeviceValueInfo<T>; } }

        public abstract override void Update();
    }

    public class DeviceDefaultBehavior : ValueInfoBehaviorBase
    {
        public DeviceDefaultBehavior(IValueInfo property)
            : base(property)
        {
            ApplyAlways = true;
        }

        public override void Update()
        {
            if (!Property.IsValid)
            {
                Background = new SolidColorBrush(Colors.Yellow);
                Foreground = new SolidColorBrush(Colors.Black);
                ToolTip = ResourcesHelper.WARNINGTheValueEnteredIsNotRead;
            }
            else if (!Property.IsExpected)
            {
                Background = ResourcesHelper.DeviceWarningBrush;
                Foreground = new SolidColorBrush(Colors.Black);
                ToolTip = ResourcesHelper.WARNINGTheValueEnteredIsDifferentFromThatSeenInTheDevice;
            }
            else if (Property.IsExpected)
            {
                Background = ResourcesHelper.ReadOnlyBrush;
                Foreground = new SolidColorBrush(Colors.Black);
                ToolTip = null;
            }
            else
            {
                Background = ResourcesHelper.DeviceErrorBrush;
                Foreground = new SolidColorBrush(Colors.White);
                ToolTip = ResourcesHelper.DeviceStatus_InError;
            }
        }
    }

    public class RedOrGreenBehavior : DeviceBehavior<bool>
    {
        internal RedOrGreenBehavior(DeviceValueInfo<bool> property)
            : base(property)
        {
        }

        public override void Update()
        {
            if (Property.IsValid)
            {
                ToolTip = null;

                if (PropertyValue)
                {
                    Background = ResourcesHelper.FindResourceAs<SolidColorBrush>("DeviceCorrectBrush");
                    Foreground = new SolidColorBrush(Colors.Black);
                }
                else
                {
                    Background = ResourcesHelper.DeviceErrorBrush;
                    Foreground = new SolidColorBrush(Colors.White);
                }
            }
            else
            {
                Background = ResourcesHelper.FindResourceAs<SolidColorBrush>("DeviceReadOnlyBrush");
                Foreground = new SolidColorBrush(Colors.Black);
                ToolTip = ResourcesHelper.WARNINGTheValueEnteredIsNotRead;
            }
        }

        protected virtual bool PropertyValue { get { return Property.Value; } }
    }

    public class GreenOrRedBehavior : RedOrGreenBehavior
    {
        internal GreenOrRedBehavior(DeviceValueInfo<bool> property)
            : base(property)
        {
        }

        protected override bool PropertyValue { get { return !Property.Value; } }
    }

    public class DeviceStatusBehavior : DeviceBehavior<DeviceStatus>
    {
        public DeviceStatusBehavior(DeviceValueInfo<DeviceStatus> property) : base(property) { }

        public override void Update()
        {
            Description = Property.IsValid ? RETIAMM.Resources.Contracts.ResourcesHelper.GetLocalizedDBDescription(Property.Value) : null;

            if (Property.IsValid)
            {
                switch (Property.Value)
                {
                    case DeviceStatus.Normal:
                        Background = ResourcesHelper.FindResourceAs<SolidColorBrush>("DeviceCorrectBrush");
                        Foreground = new SolidColorBrush(Colors.Black);
                        break;

                    case DeviceStatus.Maintenance:
                        Background = ResourcesHelper.ReadOnlyBrush;
                        Foreground = new SolidColorBrush(Colors.Black);
                        break;

                    case DeviceStatus.NotConfigured:
                    case Contracts.Devices.DeviceStatus.InError:
                        Background = ResourcesHelper.DeviceErrorBrush;
                        Foreground = new SolidColorBrush(Colors.White);
                        break;

                    default:
                        Background = new SolidColorBrush(Colors.Yellow);
                        Foreground = new SolidColorBrush(Colors.Black);
                        break;
                }
            }
            else
            {
                Background = new SolidColorBrush(Colors.Yellow);
                Foreground = new SolidColorBrush(Colors.Black);
            }
        }
    }

    public class MiniDLLogStatusBehavior : DeviceBehavior<string>
    {
        public MiniDLLogStatusBehavior(DeviceValueInfo<string> property) : base(property) { }

        public override void Update()
        {
            if (Property.IsValid)
            {
                switch (Property.Value)
                {
                    case "0":
                        Description = ResourcesHelper.FindResourceString("LoggingPaused");
                        Background = ResourcesHelper.DeviceErrorBrush;
                        Foreground = new SolidColorBrush(Colors.White);
                        break;

                    case "1":
                        Description = ResourcesHelper.FindResourceString("LoggingInProgress");
                        Background = ResourcesHelper.ReadOnlyBrush;
                        Foreground = new SolidColorBrush(Colors.Black);
                        break;

                    default:
                        Description = null;
                        Background = ResourcesHelper.ReadOnlyBrush;
                        Foreground = new SolidColorBrush(Colors.Black);
                        break;
                }
            }
            else
            {
                Description = null;
                Background = new SolidColorBrush(Colors.Yellow);
                Foreground = new SolidColorBrush(Colors.Black);
            }
        }
    }


    public class MiniDLSensorAlarmStatusBehavior : DeviceBehavior<bool>
    {
        public MiniDLSensorAlarmStatusBehavior(DeviceValueInfo<bool> property) : base(property) { }

        public override void Update()
        {
            if (Property.IsValid)
            {
                switch (Property.Value)
                {
                    case true:
                        Description = ResourcesHelper.FindResourceString("SensorAlarmStatusError");
                        Background = ResourcesHelper.DeviceErrorBrush;
                        Foreground = new SolidColorBrush(Colors.White);
                        break;

                    default:
                        Description = ResourcesHelper.FindResourceString("SensorAlarmStatusNormal");
                        Background = ResourcesHelper.ReadOnlyBrush;
                        Foreground = new SolidColorBrush(Colors.Black);
                        break;
                }
            }
            else
            {
                Description = null;
                Background = new SolidColorBrush(Colors.Yellow);
                Foreground = new SolidColorBrush(Colors.Black);
            }
        }
    }


    public class MiniDLDigitalInputValueBehavior : DeviceBehavior<bool>
    {
        public MiniDLDigitalInputValueBehavior(DeviceValueInfo<bool> property) : base(property) { }

        public override void Update()
        {
            if (Property.IsValid)
            {
                switch (Property.Value)
                {
                    case false:
                        Description = ResourcesHelper.FindResourceString("DigitalInputOFF");
                        Background = ResourcesHelper.ReadOnlyBrush;
                        Foreground = new SolidColorBrush(Colors.Black);
                        break;

                    case true:
                        Description = ResourcesHelper.FindResourceString("DigitalInputON");
                        Background = ResourcesHelper.DeviceErrorBrush;
                        Foreground = new SolidColorBrush(Colors.White);
                        break;

                    default:
                        Description = null;
                        Background = ResourcesHelper.ReadOnlyBrush;
                        Foreground = new SolidColorBrush(Colors.Black);
                        break;
                }
            }
            else
            {
                Description = null;
                Background = new SolidColorBrush(Colors.Yellow);
                Foreground = new SolidColorBrush(Colors.Black);
            }
        }
    }

    public class DeviceGeneralDiagnosticsBehavior : DeviceBehavior<string>
    {
        private Func<bool> IsDeviceIdentified;
        private Func<bool> IsCurrentDiagnosticsValid;

        public DeviceGeneralDiagnosticsBehavior(DeviceValueInfo<string> property, Func<bool> isDeviceIdentified, Func<bool> isCurrentDiagnosticsValid)
            : base(property)
        {
            IsDeviceIdentified = isDeviceIdentified;
            IsCurrentDiagnosticsValid = isCurrentDiagnosticsValid;
        }

        public override void Update()
        {
            DeviceValueInfo<string> generalDiagnostics = Property;
            if (generalDiagnostics != null)
            {
                if (IsDeviceIdentified())
                {
                    if (IsCurrentDiagnosticsValid())
                    {
                        Description = ResourcesHelper.FindResourceString("FunzCorretto");
                        Background = ResourcesHelper.ReadOnlyBrush;
                        Foreground = new SolidColorBrush(Colors.Black);
                    }
                    else
                    {
                        Description = ResourcesHelper.ErrorPresent;
                        Background = ResourcesHelper.DeviceErrorBrush;
                        Foreground = new SolidColorBrush(Colors.White);
                    }
                }
                else
                {
                    Description = ResourcesHelper.FindResourceString("FunzND");
                    Background = ResourcesHelper.DeviceWarningBrush;
                    Foreground = new SolidColorBrush(Colors.Black);
                }

                generalDiagnostics.ValueException = new CriticalValueException(Description);
            }
        }
    }

    public class ValveOutputStateBehavior : DeviceBehavior<bool>
    {
        public ValveOutputStateBehavior(DeviceValueInfo<bool> property) : base(property) { }

        public override void Update()
        {
            Color backColor;
            Color errorColor = ResourcesHelper.DeviceErrorBrush.Color;

            if (!Property.IsValid)
                backColor = Colors.Yellow;
            else if (Property.Value)
                backColor = ResourcesHelper.ReadOnlyBrush.Color;
            else
            {
                backColor = errorColor;
            }

            Foreground = backColor == errorColor ? new SolidColorBrush(Colors.White) : new SolidColorBrush(Colors.Black);
            Background = new SolidColorBrush(backColor);
        }
    }

    public class ValveControlStateBehavior : DeviceBehavior<ValveControlStateValues?>
    {
        internal ValveControlStateBehavior(DeviceValueInfo<ValveControlStateValues?> property) : base(property) { }

        public override void Update()
        {
            Color backColor;
            Color errorColor = ResourcesHelper.DeviceErrorBrush.Color;

            if (!Property.IsValid)
                backColor = Colors.Yellow;
            else if (Property.Value == ValveControlStateValues.Connected || Property.Value == ValveControlStateValues.ReadyForReconnection)
                backColor = ResourcesHelper.ReadOnlyBrush.Color;
            else
                backColor = errorColor;

            Foreground = backColor == errorColor ? new SolidColorBrush(Colors.White) : new SolidColorBrush(Colors.Black);
            Background = new SolidColorBrush(backColor);
        }
    }

    public class CurrentDiagnosticsFlagBehavior : DeviceBehavior<bool>
    {
        internal CurrentDiagnosticsFlagBehavior(DeviceValueInfo<bool> property) : base(property) { }

        public override void Update()
        {
            ErrorBackground = null;
            if (Property.IsValid && Property.Value)
            {
                Background = ResourcesHelper.DeviceErrorBrush;
                Foreground = new SolidColorBrush(Colors.White);
                Visibility = Visibility.Visible;
            }
            else
            {
                Visibility = Visibility.Collapsed;
            }
        }
    }

    public class CurrentDiagnosticsIssuePresenceBehavior : DeviceBehavior<bool>
    {
        internal CurrentDiagnosticsIssuePresenceBehavior(DeviceValueInfo<bool> property) : base(property) { }

        public override void Update()
        {
            if (Property.IsValid)
            {
                if (Property.Value)
                {
                    Background = ResourcesHelper.FindResourceAs<SolidColorBrush>("DeviceCorrectBrush");
                    Foreground = new SolidColorBrush(Colors.Black);
                    Visibility = Visibility.Visible;
                }
                else
                {
                    Visibility = Visibility.Collapsed;
                }
            }
            else
            {
                Background = new SolidColorBrush(Colors.Yellow);
                Foreground = new SolidColorBrush(Colors.Black);
                Visibility = Visibility.Visible;
            }
        }
    }

    public class SACCommunicationEnabledBehavior : DeviceBehavior<bool>
    {
        internal SACCommunicationEnabledBehavior(DeviceValueInfo<bool> property) : base(property) { }

        public override void Update()
        {
            Color backColor;
            Color errorColor = ResourcesHelper.DeviceErrorBrush.Color;
            string description = "";

            if (!Property.IsValid)
            {
                backColor = Colors.Yellow;
            }
            else if (Property.Value)
            {
                description = RETIAMM.Resources.ResourcesHelper.GetResourceString("SACCommunicationEnabled");
                backColor = ResourcesHelper.ReadOnlyBrush.Color;
            }
            else
            {
                description = RETIAMM.Resources.ResourcesHelper.GetResourceString("SACCommunicationDisabled");
                backColor = errorColor;
            }

            Description = description;
            Foreground = backColor == errorColor ? new SolidColorBrush(Colors.White) : new SolidColorBrush(Colors.Black);
            Background = new SolidColorBrush(backColor);
        }
    }

    public class MiniDLSensorBehavior : DeviceBehavior<float?>
    {
        private Func<ushort> _getSensorType;

        public MiniDLSensorBehavior(DeviceValueInfo<float?> property, Func<ushort> getSensorType)
            : base(property)
        {
            _getSensorType = getSensorType;
        }

        public override void Update()
        {
            if (Property.IsValid)
            {
                ushort sensorType = _getSensorType != null ? _getSensorType() : (ushort)0;

                if (sensorType == 0)
                {
                    Description = RETIAMM.Resources.ResourcesHelper.GetResourceString("SensorOff");
                    Background = ResourcesHelper.DeviceErrorBrush;
                    Foreground = new SolidColorBrush(Colors.White);
                }
                else
                {
                    Description = Property.Value.FormatAsUISensor();
                    Background = ResourcesHelper.ReadOnlyBrush;
                    Foreground = new SolidColorBrush(Colors.Black);
                }
            }
            else
            {
                Description = null;
                Background = new SolidColorBrush(Colors.Yellow);
                Foreground = new SolidColorBrush(Colors.Black);
            }
        }
    }

    public class IMSetupPermissionBehavior : DeviceBehavior<bool>
    {
        private Func<bool> _hasIMSetupPermissions;
        public IMSetupPermissionBehavior(DeviceValueInfo<bool> property, Func<bool> hasIMSetupPermissions)
            : base(property)
        {
            ApplyAlways = true;
            _hasIMSetupPermissions = hasIMSetupPermissions;
        }

        public override void Update()
        {
            bool hasImSetupPermissions = _hasIMSetupPermissions();

            if (hasImSetupPermissions)
            {
                Property.Behavior.Visibility = Visibility.Visible;


                if (Property.Value)
                {
                    Background = ResourcesHelper.FindResourceAs<SolidColorBrush>("DeviceCorrectBrush");
                    Foreground = new SolidColorBrush(Colors.Black);
                }
                else
                {
                    Background = ResourcesHelper.DeviceErrorBrush;
                    Foreground = new SolidColorBrush(Colors.White);
                    ToolTip = ResourcesHelper.DeviceStatus_InError;
                }
            }
            else
                Property.Behavior.Visibility = Visibility.Collapsed;
        }
    }

    public class DeviceLocalTimeBehavior : ValueInfoBehaviorBase
    {
        public DeviceLocalTimeBehavior(IValueInfo property)
            : base(property)
        {
            ApplyAlways = true;
        }

        public override void Update()
        {
            if (!Property.IsValid)
            {
                Background = new SolidColorBrush(Colors.Yellow);
                Foreground = new SolidColorBrush(Colors.Black);
                ToolTip = ResourcesHelper.WARNINGTheValueEnteredIsNotRead;
            }
            else if (!Property.IsExpected)
            {
                Background = ResourcesHelper.DeviceWarningBrush;
                Foreground = new SolidColorBrush(Colors.Black);
                ToolTip = ResourcesHelper.WARNINGUnsynchronizedClock;
            }
            else if (Property.IsExpected)
            {
                Background = ResourcesHelper.ReadOnlyBrush;
                Foreground = new SolidColorBrush(Colors.Black);
                ToolTip = null;
            }
            else
            {
                Background = ResourcesHelper.DeviceErrorBrush;
                Foreground = new SolidColorBrush(Colors.White);
                ToolTip = ResourcesHelper.DeviceStatus_InError;
            }
        }
    }

    public class GSMSignaldBmBehavior : DeviceBehavior<string>
    {
        public GSMSignaldBmBehavior(DeviceValueInfo<string> property) : base(property) { }

        public override void Update()
        {
            if (Property.IsValid)
            {
                short gsmSignal = Convert.ToInt16(Property.Value, CultureInfo.CurrentCulture);
                if (gsmSignal >= -73)
                {
                    Background = ResourcesHelper.FindResourceAs<SolidColorBrush>("DeviceCorrectBrush");
                    Foreground = new SolidColorBrush(Colors.Black);
                }
                else if (gsmSignal < -73 && gsmSignal >= -87)
                {
                    Background = new SolidColorBrush(Colors.Orange);
                    Foreground = new SolidColorBrush(Colors.Black);
                }
                else if (gsmSignal < -87)
                {
                    Background = ResourcesHelper.DeviceErrorBrush;
                    Foreground = new SolidColorBrush(Colors.Black);
                }
                else
                {
                    Background = ResourcesHelper.ReadOnlyBrush;
                    Foreground = new SolidColorBrush(Colors.Black);
                }
            }
            else
            {
                Background = new SolidColorBrush(Colors.Yellow);
                Foreground = new SolidColorBrush(Colors.Black);
            }
        }
    }
}