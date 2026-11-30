using RETIAMM.Contracts.Devices;
using RETIAMM.Common.Extensions;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using ClientResources = RETIAMM.Resources.ResourcesHelper;

namespace RETIAMM.Device.ViewModels.Enigma
{
    public class ChannelsReadingsForEnigmaViewModel : RETIAMMViewModelBase
    {
        public ChannelsReadingsForEnigmaViewModel(RETIAMMViewModelBase parent, string propertyName)
            : base(parent, propertyName, validateAfterUILoaded: false)
        {
            Initialize();
            AcceptChanges();
        }

        protected override void Initialize()
        {
            LastReadingOnChannel1 = new DeviceValueInfo<string>(this, "LastReadingOnChannel1", vi => new DeviceDefaultBehavior(vi));
            LastReadingOnChannel2 = new DeviceValueInfo<string>(this, "LastReadingOnChannel2", vi => new DeviceDefaultBehavior(vi));
            LastReadingOnChannel3 = new DeviceValueInfo<string>(this, "LastReadingOnChannel3", vi => new DeviceDefaultBehavior(vi));
            LastReadingOnChannel4 = new DeviceValueInfo<string>(this, "LastReadingOnChannel4", vi => new DeviceDefaultBehavior(vi));
            LastReadingOnChannel5 = new DeviceValueInfo<string>(this, "LastReadingOnChannel5", vi => new DeviceDefaultBehavior(vi));
            LastReadingOnChannel6 = new DeviceValueInfo<string>(this, "LastReadingOnChannel6", vi => new DeviceDefaultBehavior(vi));
            LastReadingOnChannel7 = new DeviceValueInfo<string>(this, "LastReadingOnChannel7", vi => new DeviceDefaultBehavior(vi));
            LastReadingOnChannel8 = new DeviceValueInfo<string>(this, "LastReadingOnChannel8", vi => new DeviceDefaultBehavior(vi));
            LastReadingOnChannel9 = new DeviceValueInfo<string>(this, "LastReadingOnChannel9", vi => new DeviceDefaultBehavior(vi));
            LastReadingOnChannel10 = new DeviceValueInfo<string>(this, "LastReadingOnChannel10", vi => new DeviceDefaultBehavior(vi));
            LastReadingOnChannel11 = new DeviceValueInfo<string>(this, "LastReadingOnChannel11", vi => new DeviceDefaultBehavior(vi));
            LastReadingOnChannel12 = new DeviceValueInfo<string>(this, "LastReadingOnChannel12", vi => new DeviceDefaultBehavior(vi));
        }

        public void Bind(IEnigmaDeviceValues enigmaValues)
        {
            Action<IDeviceValue<float?>, DeviceValueInfo<string>> bindChannel = (src, dst) =>
            {
                if (src.IsValid)
                {
                    dst.SetValue(null);

                    if (src.Value != null)
                        dst.Behavior.Description = src.Value.Value.FormatAsUINumeric();
                    else
                        dst.Behavior.Description = ClientResources.FindResourceString("ChannelInactiveOrAbsent");
                }
                else
                    dst.Invalidate();

               dst.Behavior.Update();
            };

            bindChannel(enigmaValues.LastReadingOnChannel1, LastReadingOnChannel1);
            bindChannel(enigmaValues.LastReadingOnChannel2, LastReadingOnChannel2);
            bindChannel(enigmaValues.LastReadingOnChannel3, LastReadingOnChannel3);
            bindChannel(enigmaValues.LastReadingOnChannel4, LastReadingOnChannel4);
            bindChannel(enigmaValues.LastReadingOnChannel5, LastReadingOnChannel5);
            bindChannel(enigmaValues.LastReadingOnChannel6, LastReadingOnChannel6);
            bindChannel(enigmaValues.LastReadingOnChannel7, LastReadingOnChannel7);
            bindChannel(enigmaValues.LastReadingOnChannel8, LastReadingOnChannel8);
            bindChannel(enigmaValues.LastReadingOnChannel9, LastReadingOnChannel9);
            bindChannel(enigmaValues.LastReadingOnChannel10, LastReadingOnChannel10);
            bindChannel(enigmaValues.LastReadingOnChannel11, LastReadingOnChannel11);
            bindChannel(enigmaValues.LastReadingOnChannel12, LastReadingOnChannel12);
        }

        public DeviceValueInfo<string> LastReadingOnChannel1 { get; protected set; }

        public DeviceValueInfo<string> LastReadingOnChannel2 { get; protected set; }

        public DeviceValueInfo<string> LastReadingOnChannel3 { get; protected set; }

        public DeviceValueInfo<string> LastReadingOnChannel4 { get; protected set; }

        public DeviceValueInfo<string> LastReadingOnChannel5 { get; protected set; }

        public DeviceValueInfo<string> LastReadingOnChannel6 { get; protected set; }

        public DeviceValueInfo<string> LastReadingOnChannel7 { get; protected set; }

        public DeviceValueInfo<string> LastReadingOnChannel8 { get; protected set; }

        public DeviceValueInfo<string> LastReadingOnChannel9 { get; protected set; }

        public DeviceValueInfo<string> LastReadingOnChannel10 { get; protected set; }

        public DeviceValueInfo<string> LastReadingOnChannel11 { get; protected set; }

        public DeviceValueInfo<string> LastReadingOnChannel12 { get; protected set; }
    }
}