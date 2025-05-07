using System.Windows;
using SqliteTreeDemo.Commons;
using SqliteTreeDemo.ViewModels;

namespace SqliteTreeDemo
{
    /// <summary>
    /// Interaction logic for App.xaml
    /// </summary>
    public partial class App : Application
    {
        protected override void OnStartup(StartupEventArgs e)
        {
            base.OnStartup(e);
            var mainViewModel = ServiceLocator.GetInstance<MainViewModel>();
            var mainView = ServiceLocator.GetInstance<MainWindow>();
            mainView.DataContext = mainViewModel;
            mainView.Show();
        }
    }
}
