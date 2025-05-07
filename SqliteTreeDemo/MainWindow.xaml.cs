using System.Windows;
using SqliteTreeDemo.Models;
using SqliteTreeDemo.ViewModels;

namespace SqliteTreeDemo
{
    public partial class MainWindow : Window
    {
        public MainWindow()
        {
            InitializeComponent();
        }
        // 后台代码
        private void DataTree_SelectedItemChanged(object sender, RoutedPropertyChangedEventArgs<object> e)
        {
            if (e.NewValue is TreeNode node &&
               !string.IsNullOrEmpty(node.Platform) &&
               !string.IsNullOrEmpty(node.Symbol) &&
               !string.IsNullOrEmpty(node.Timeframe))
            {
                //var data = ((MainViewModel)DataContext)
                //          .Repository
                //          .QueryData(node.Platform, node.Symbol, node.Timeframe);
                //KLineGrid.ItemsSource = data;
                ((MainViewModel)DataContext).OnSelectionChanged(node);
            }
        }
    }
}