using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Collections.Specialized;
using System.Linq;
using System.Text;
using System.Windows.Threading;
using System.Windows.Data;
using System.Windows;
using System.ComponentModel;
using System.Linq.Expressions;
using RETIAMM.Common.IValue;
using RETIAMM.Common.Extensions;

namespace RETIAMM.Common.Observable
{
    public class ObservableCollectionEx<T> : ObservableCollection<T>
    {
        public ObservableCollectionEx()
        {
        }

        public ObservableCollectionEx(IEnumerable<T> collection)
            : base(collection)
        {
        }

        public ObservableCollectionEx(List<T> collection)
            : base(collection)
        {
        }

        public void ClearAndAddRange(IEnumerable<T> collection)
        {
            Clear();
            foreach (T item in collection)
                Add(item);
        }
    }

    public class KvpStringObservableCollection : ObservableCollectionEx<KVStringPair>
    {
        public KvpStringObservableCollection()
        {
        }

        public KvpStringObservableCollection(IEnumerable<KVStringPair> collection)
            : base(collection)
        {
        }

        public KvpStringObservableCollection(List<KVStringPair> collection)
            : base(collection)
        {
        }

        public KVStringPair Add(string value)
        {
            KVStringPair item = new KVStringPair(value, value);
            Add(item);
            return item;
        }

        public KVStringPair GetItemWithKey(string key)
        {
            var item = Items.FirstOrDefault(x => string.Compare(x.Key, key, ignoreCase: true) == 0);
            return item;
        }

        public KVStringPair GetEmptyItem()
        {
            var emptyItem = KVStringPair.CreateEmptyItem();
            var item = Items.FirstOrDefault(x => x.Key == emptyItem.Key);
            return item;
        }
    }

    public static class KvpStringObservableCollectionExtensions
    {
        public static KvpStringObservableCollection CreateObservable<T>(this IEnumerable<T> source, Func<T, KVStringPair> createItem, bool withEmptyItem)
        {
            List<KVStringPair> kvps = new List<KVStringPair>();

            if (withEmptyItem)
                kvps.Add(KVStringPair.CreateEmptyItem());
            kvps.AddRange(source.Select(x => createItem(x)));

            return new KvpStringObservableCollection(kvps);
        }
    }

    public class CollectionView<T> : CollectionView, IEnumerable<T>, IWeakEventListener
    {
        public CollectionView(IEnumerable<T> collection)
            : base(collection)
        {
        }

        public CollectionView(INotifyPropertyChanged source, Expression<Func<IEnumerable<T>>> prop)
            : base(prop.Compile().Invoke())
        {
            PropertyChangedEventManager.AddListener(source, this, ((MemberExpression)prop.Body).Member.Name);
        }

        IEnumerator<T> IEnumerable<T>.GetEnumerator()
        {
            return this.Cast<T>().GetEnumerator();
        }

        public bool ReceiveWeakEvent(Type managerType, object sender, EventArgs e)
        {
            Refresh();
            return true;
        }
    }
}
