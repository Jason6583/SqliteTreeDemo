using StructureMap;
using SqliteTreeDemo.Services;
using SqliteTreeDemo.ViewModels;

namespace SqliteTreeDemo.Commons
{
    // StructureMap配置
    public class AppRegistry : Registry
    {
        public AppRegistry()
        {
            For<KLineRepository>().Use(() => new KLineRepository("kline.db"));
            For<MainViewModel>().Use<MainViewModel>();
            //类：
            Scan(scanner =>
            {
                scanner.TheCallingAssembly();
                scanner.WithDefaultConventions();
            });
        }
    }
}
