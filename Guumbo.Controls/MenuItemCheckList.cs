using Guumbo.Generics;
using System;
using System.Collections;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;

namespace Guumbo.Controls
{
    public class MenuItemCheckList
        : MenuItem
    {
        public class BindingItemArguments
        {
            public MenuItemCheckList CheckList;
            public MenuItemCheckable MenuItem;
        }
        public delegate void BindItemArgsDelgate(BindingItemArguments args);

        public event BindItemArgsDelgate BindItem;

        public event CancelEventHandler SelectedItemChanged;

        public static readonly DependencyProperty CheckableItemsSourceProperty = DependencyProperty
            .Register("CheckableItemsSource", typeof(IEnumerable), typeof(MenuItemCheckList)
                , new PropertyMetadata(new List<MenuItemCheckable>() as IEnumerable)
        );

        private IEnumerable _CheckableItemsSource;
        public IEnumerable CheckableItemsSource
        {
            get => _CheckableItemsSource;
            set
            {
                _CheckableItemsSource = value;
                List<MenuItemCheckable> vals = (CheckableItemsSource as IEnumerable).ToObjectList()
                    .Select(v => new MenuItemCheckable() { Item = v })
                    .ToList();
                CheckableItems = vals;
            }
        }

        private void V_Click(object sender, RoutedEventArgs e)
        {
        }

        private void V_Checked(object sender, RoutedEventArgs e)
        {
            MenuItemCheckable chk = sender as MenuItemCheckable;
            var sels = CheckableItems
                .Where(c => c != chk)
            ;
            sels.ForEach(m => m.IsChecked = false);
            SelectedItem = chk.Item;
            CancelEventArgs args = new CancelEventArgs
            {
                Cancel=false
            };
            SelectedItemChanged?.Invoke(this, args);
        }

        private List<MenuItemCheckable> _CheckableItems;
        public List<MenuItemCheckable> CheckableItems
        {
            get => _CheckableItems;
            set
            {
                _CheckableItems = value;
                RefreshItems();
            }
        }

        private void RefreshItems()
        {
            Items.Clear();
            CheckableItems.ForEach(i =>
            {
                Items.Add(i);
                i.Checked += V_Checked;
                i.Click += V_Click;
                i.DisplayMemberPath = DisplayMemberPath;
                BindingItemArguments args = new BindingItemArguments
                {
                    CheckList=this,
                    MenuItem=i,
                };
                BindItem?.Invoke(args);
            });
        }

        public object SelectedItem
        {
            get; set;
        }
        public string Text => SelectedItem?.ToString();

        protected override void OnClick()
        {
            base.OnClick();
        }
        protected override void OnInitialized(EventArgs e)
        {
            base.OnInitialized(e);
        }
    }
}
