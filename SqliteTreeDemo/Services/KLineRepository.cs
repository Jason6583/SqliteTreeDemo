using SQLite;
using System.IO;
using SqliteTreeDemo.Models;

namespace SqliteTreeDemo.Services
{
    // 数据库操作类
    public class KLineRepository
    {
        private SQLiteConnection _connection;
        private readonly string _databasePath;
        public KLineRepository(string databaseName)
        {
            _databasePath = Path.Combine(Directory.GetCurrentDirectory(), databaseName);
            _connection = new SQLiteConnection(_databasePath);
            // 检查表是否存在
            var tableInfo = _connection.GetTableInfo(nameof(KLineData));
            if (tableInfo.Count == 0)
            {
                _connection.CreateTable<KLineData>();
            }
        }
        // 模拟数据插入
        public void UpsertMockData()
        {
            var platforms = new[] { "PlatformA", "PlatformB" };
            var symbols = new[] { "EURUSD", "XAUUSD" };
            var periods = new[] { "M1", "H1", "D1" };
            var random = new Random();
            foreach (var platform in platforms)
            {
                foreach (var symbol in symbols)
                {
                    foreach (var period in periods)
                    {
                        for (int i = 0; i < 100; i++) // 每个组合100条模拟数据
                        {
                            var time = DateTime.Now.AddMinutes(-i * 5);
                            var entity = new KLineData
                            {
                                Id = $"{platform}_{symbol}_{period}_{time.ToString()}",
                                Platform = platform,
                                Symbol = symbol,
                                Period = period,
                                Time = DateTime.Now.AddMinutes(-i * 5),
                                Open = random.Next(1000, 2000),
                                High = random.Next(1000, 2000),
                            };
                            _connection.InsertOrReplace(entity);
                        }
                    }
                }
            }
        }
        // 条件查询
        public List<KLineData> QueryData(string platform, string symbol, string period)
        {
            return _connection.Table<KLineData>()
                .Where(x => x.Platform == platform &&
                           x.Symbol == symbol &&
                           x.Period == period)
                .OrderByDescending(x => x.Time).ToList();
        }
        // 根据树节点查询数据
        public List<KLineData> QueryByNode(TreeNode node)
        {
            return _connection.Table<KLineData>()
                .Where(x => x.Platform == node.Platform &&
                           x.Symbol == node.Symbol &&
                           x.Period == node.Timeframe)
                .OrderByDescending(x => x.Time)
                .ToList();
        }
        public TableQuery<KLineData> GetAll() => _connection.Table<KLineData>();
        public void BulkUpsert(IEnumerable<KLineData> data)
        {
            _connection.RunInTransaction(() => {
                foreach (var item in data)
                {
                    _connection.InsertOrReplace(item);
                }
            });
        }
    }
}
