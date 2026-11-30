using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Text;

namespace RETIAMM.Contracts.IValue
{
    public interface IValueInfoValidationContext : IObservable
    {
        void Validate(string propertyName, IValueInfoValidationStatus status);
        IValueInfoValidationStatus Validate();
    }
}
