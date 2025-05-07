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
                ((MainViewModel)DataContext).OnSelectionChanged(node);
            }
        }
    }
}