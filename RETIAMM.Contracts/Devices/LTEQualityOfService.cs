namespace RETIAMM.Contracts.Devices
{
    public class LTEQualityOfService
    {
        public LTEQualityOfService()
            : this(null)
        {
        }

        public LTEQualityOfService(object[] content)
        {
            Content = content;

            if (Content != null)
                Initialize();
        }

        private void Initialize()
        {
            Rsrq = null;
            Rsrp = null;

            byte? rsrqRaw = (byte?)Content[2];
            byte? rsrpRaw = (byte?)Content[3];

            if (rsrqRaw != null)
            {
                if (rsrqRaw == 0)
                    Rsrq = -19.5;
                else if (rsrqRaw == 1)
                    Rsrq = -19;
                else if (rsrqRaw >= 2 && rsrqRaw <= 31)
                    Rsrq = -19.5 + (rsrqRaw * 0.5);
                else if (rsrqRaw == 32)
                    Rsrq = -3;
            }

            if (rsrpRaw != null && rsrpRaw >= 0 && rsrpRaw <= 96)
            {
                this.Rsrp = (double)(-140 + rsrpRaw);
            }
        }

        public object[] Content { get; protected set; }

        public double? Rsrq { get; protected set; }

        public double? Rsrp { get; protected set; }
    }
}
