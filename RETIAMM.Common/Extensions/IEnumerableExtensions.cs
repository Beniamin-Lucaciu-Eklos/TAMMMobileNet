using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;

namespace RETIAMM.Common.Extensions
{
    [DebuggerStepThrough]
    public static class IEnumerableExtensions
    {
        public static IEnumerable<T> Each<T>(this IEnumerable<T> source, Action<T> action)
        {
            foreach (var item in source)
                action(item);
            return source;
        }

        public static List<T> AddF<T>(this List<T> items, T item)
        {
            items.Add(item);
            return items;
        }

        public static List<T> ToListEx<T>(this T item)
        {
            return new List<T>() { item };
        }
    }
}
