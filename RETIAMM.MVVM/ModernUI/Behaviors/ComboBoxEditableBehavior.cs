using RETIAMM.Common.Extensions;
using RETIAMM.Common.IValue;
using RETIAMM.Common.Observable;
using RETIAMM.Contracts.IValue;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;

namespace RETIAMM.MVVM.ModernUI.Behaviors
{
    public class ComboBoxEditableBehavior : BehaviorBase<ComboBox>
    {
        private KVStringPair _inEditingItem;

        protected override void OnAttached()
        {
            base.OnAttached();

            AssociatedObject.Loaded += AssociatedObject_Loaded;
        }

        protected override void OnDetaching()
        {
            AssociatedObject.Loaded -= AssociatedObject_Loaded;
            var textbox = GetTextBox();
            textbox.TextChanged -= Part_EditableTextBox_TextChanged;
            textbox.LostFocus -= Part_EditableTextBox_LostFocus;

            base.OnDetaching();
        }

        private void AssociatedObject_Loaded(object sender, System.Windows.RoutedEventArgs e)
        {
            AssociatedObject.IsEditable = true;
            var textbox = GetTextBox();
            textbox.TextChanged += Part_EditableTextBox_TextChanged;
            textbox.LostFocus += Part_EditableTextBox_LostFocus;

            var dataContext = GetDataContext();
            textbox.MaxLength = dataContext.MaxLength;
        }

        private void Part_EditableTextBox_TextChanged(object sender, TextChangedEventArgs e)
        {
            if (MaskedChanges)
                return;

            using (MaskChanges())
            {
                var textBox = GetTextBox();
                string normalizedText = GetNormalizedText();

                var item = FindItemWithValue(normalizedText);

                if (item == null)
                {
                    item = FindItemWithKey(normalizedText);

                    if (item == null)
                    {
                        int lastCaretIndex = textBox.CaretIndex;

                        if (_inEditingItem == null)
                        {
                            item = _inEditingItem = AddItem(normalizedText);
                        }
                        else
                        {
                            item = _inEditingItem = RefreshItem(_inEditingItem, normalizedText);
                        }

                        RemoveAddedItems(item);
                        AssociatedObject.SelectedItem = item;
                        textBox.CaretIndex = lastCaretIndex;
                    }
                    else
                    {
                        //Do nothing, inserted text is a key of an existing item, 
                        //we have to wait for LostFocus in order to resolve it and select the item with that key
                    }
                }
                else
                {
                    _inEditingItem = item.IsAdded ? item : null;

                    RemoveAddedItems(item);
                    AssociatedObject.SelectedItem = item;
                }
            }
        }

        private void Part_EditableTextBox_LostFocus(object sender, System.Windows.RoutedEventArgs e)
        {
            if (MaskedChanges)
                return;

            using (MaskChanges())
            {
                string normalizedText = GetNormalizedText();

                var item = FindItemWithValue(normalizedText);
                if (item == null)
                {
                    item = FindItemWithKey(normalizedText);
                    if (item != null)
                    {
                        GetTextBox().Text = item.Value;
                    }
                }

                AssociatedObject.SelectedItem = item;
            }
        }

        private KVStringPair FindItemWithValue(string value)
        {
            var item = GetItemSource().FirstOrDefault(x => string.Compare(x.Value, value, ignoreCase: true) == 0);
            return item;
        }

        private KVStringPair FindItemWithKey(string key)
        {
            var item = GetItemSource().FirstOrDefault(x => string.Compare(x.Key, key, ignoreCase: true) == 0);
            return item;
        }

        private KVStringPair AddItem(string text)
        {
            var inEditingItem = new KVStringPair(text, text);
            inEditingItem.IsAdded = true;
            GetItemSource().Add(inEditingItem);
            return inEditingItem;
        }

        private KVStringPair RefreshItem(KVStringPair item, string newKeyAndValue)
        {
            var itemSource = GetItemSource();

            itemSource.Remove(item);
            item = new KVStringPair(newKeyAndValue, newKeyAndValue);
            itemSource.Add(item);

            return item;
        }

        private void RemoveAddedItems(KVStringPair excludedItem)
        {
            var itemSource = GetItemSource();

            foreach (var item in itemSource.ToList())
            {
                if (item.IsAdded && item != excludedItem)
                    itemSource.Remove(item);
            }
        }

        private ValueInfo<KVStringPair> GetDataContext()
        {
            return AssociatedObject.DataContext as ValueInfo<KVStringPair>;
        }

        private TextBox GetTextBox()
        {
            return AssociatedObject.Template.FindName("PART_EditableTextBox", AssociatedObject) as TextBox;
        }

        private KvpStringObservableCollection GetItemSource()
        {
            return AssociatedObject.ItemsSource as KvpStringObservableCollection;
        }

        private string GetNormalizedText()
        {
            var text = GetTextBox().Text;
            return !text.IsNullOrWhiteSpace() ? text : null;
        }
    }
}
