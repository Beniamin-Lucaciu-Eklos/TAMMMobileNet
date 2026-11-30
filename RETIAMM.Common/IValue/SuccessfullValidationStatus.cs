using RETIAMM.Contracts;
using RETIAMM.Contracts.IValue;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Text;

namespace RETIAMM.Common.IValue
{
    public class SuccessfullValidationStatus : IValueInfoValidationStatus
    {
        public event PropertyChangedEventHandler PropertyChanged = delegate { };

        public SuccessfullValidationStatus()
        {
            IsValid = true;
            ValidationResults = ValueInfoValidationResults.Success;
            IsExpected = true;
        }

        public void SetValuesFromRule(IValueInfoRule rule)
        {
            BrokenDescription = rule.BrokenDescription;
            Behavior = rule.Behavior;
            ValidationResults = rule.LastResults;
        }

        public string BrokenDescription { get; set; }

        public ValueExceptionBase ValueException { get; set; }

        public bool IsValid { get; private set; }

        public bool IsExpected { get; set; }

        public bool IsValidAndExpected { get { return IsValid && IsExpected; } }

        public ValueInfoValidationResults ValidationResults { get; private set; }

        public IValueInfoBehavior Behavior { get; private set; }
    }
}