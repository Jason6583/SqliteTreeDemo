using StructureMap;

namespace SqliteTreeDemo.Commons
{
    public class ServiceLocator
    {
        private static readonly IContainer _container;
        static ServiceLocator()
        {
            _container = new Container(new AppRegistry());
        }
        public static T GetInstance<T>()
        {
            return _container.GetInstance<T>();
        }
    }
}
