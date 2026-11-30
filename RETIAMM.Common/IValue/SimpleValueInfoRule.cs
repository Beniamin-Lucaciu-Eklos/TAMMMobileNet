using RETIAMM.Contracts.IValue;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Expressions;
using System.Text;

namespace RETIAMM.Common.IValue
{
    public class SimpleValueInfoRule<TProperty> : ValueInfoRuleBase<TProperty>
        where TProperty : IValueInfo
    {
        public SimpleValueInfoRule(Expression<Func<TProperty>> property)
            : base(property)
        {
        }
    }
}
