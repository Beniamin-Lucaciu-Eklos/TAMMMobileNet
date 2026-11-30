using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using RETIAMM.Common.Extensions;

namespace RETIAMM.MVVM.ModernUI.Behaviors
{
    public abstract class StringValidatorBase
    {
        public abstract bool IsValid(string value);
        public int? MaxChars { get; set; }
        public bool DisallowLeadingZeroes { get; set; }

        protected bool IsWithinAllowedChars(string value)
        {
            bool isValid = true;

            if (!value.IsNullOrWhiteSpace())
            {
                isValid &= (MaxChars == null || value.Length <= MaxChars.Value);
                isValid &= !DisallowLeadingZeroes || !value.StartsWith("0");
            }
            
            return isValid;
        }
    }
}
