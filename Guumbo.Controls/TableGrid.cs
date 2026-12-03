using Guumbo.Generics;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;

namespace Guumbo.Controls
{
    public class TableGrid : Grid, IOnPropertyChanged
    {

        #region IOnPropertyChanged
        public event PropertyChangedEventHandler PropertyChanged;

        public PropBag Props { get; set; } = new PropBag();
        #endregion

        public int ColumnCount
        {
            get => Props["ColumnCount"].To<int>();
            set
            {
                this.SetPropertyChanged(value);
                RefreshPositions();
            }
        }

        public TableGrid()
        {
            ColumnCount = 1;
            INotifyPropertyChangedExtension.InitializePropertyChanged(this);
        }
        protected override void OnInitialized(EventArgs e)
        {
            base.OnInitialized(e);
            RefreshPositions();
        }

        bool Changing = false;
        public void RefreshPositions()
        {
            if (this.Children.Count > 0)
            {
                if (ColumnCount == 0)
                    ColumnCount = 1;
                ColumnDefinitions.Clear();
                RowDefinitions.Clear();
                int rowCount = this.Children.Count / ColumnCount;
                rowCount.ForEach(i => {
                    RowDefinition cellD = GridUnitType.Auto.ToRowDefinition();
                    RowDefinitions.Add(cellD);
                });
                RowDefinitions.Last().Height = GridUnitType.Star.ToLength();
                ColumnCount.ForEach(i => {
                    ColumnDefinition cellD = GridUnitType.Auto.ToColumnDefinition();
                    ColumnDefinitions.Add(cellD);
                });
                ColumnDefinitions.Last().Width = GridUnitType.Star.ToLength();
                int c = 0;

                if (!Changing)
                {
                    Changing = true;
                    foreach (UIElement child in this.Children)
                    {
                        int col = c % ColumnCount;
                        int row = c / ColumnCount;

                        child.SetGridPosition(col, row);

                        c++;
                    }
                    Changing = false;
                }
            }
        }
    }
}
