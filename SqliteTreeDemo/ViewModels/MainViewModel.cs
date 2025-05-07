using System.IO;
using CsvHelper;
using System.Windows.Input;
using System.Globalization;
using SqliteTreeDemo.Models;
using SqliteTreeDemo.Commons;
using SqliteTreeDemo.Services;
using System.Collections.ObjectModel;

namespace SqliteTreeDemo.ViewModels
{
    // ViewModel
    public class MainViewModel : BindableBase
    {
        private readonly KLineRepository _repository;
        public KLineRepository Repository { get { return _repository; } }
        public ObservableCollection<TreeNode> TreeNodes { get; set; } = new ObservableCollection<TreeNode>();
        public MainViewModel()
        {
            _repository = new KLineRepository("kline.db");
            this._repository.UpsertMockData();
            BuildTreeStructure();
        }
        private ObservableCollection<KLineData> kLineDatas = new ObservableCollection<KLineData>();
        public ObservableCollection<KLineData> KLineDatas
        {
            get { return this.kLineDatas; }
            set { this.SetProperty(ref this.kLineDatas, value); }
        }
        private ICommand selectionChangedCommand;
        public ICommand SelectionChangedCommand
        {
            get { return this.selectionChangedCommand ?? (this.selectionChangedCommand = new RelayCommand<TreeNode>(this.OnSelectionChanged)); }
        }
        public void OnSelectionChanged(TreeNode node)
        {
            this.KLineDatas.Clear();
            var datas = this._repository.QueryData(node.Platform, node.Symbol, node.Timeframe);
            foreach (var data in datas)
            {
                this.KLineDatas.Add(data);
            }
        }
        private void BuildTreeStructure()
        {
            // 从数据库获取所有账户/品种/周期组合
            var groups = _repository.GetAll()
                          .GroupBy(x => new { x.Platform, x.Symbol, x.Period });
            TreeNodes = new ObservableCollection<TreeNode>();
            // 构建三级树形结构
            foreach (var platformGroup in groups.GroupBy(x => x.Key.Platform))
            {
                var platformNode = new TreeNode
                {
                    DisplayName = platformGroup.Key,
                    Platform = platformGroup.Key
                };
                foreach (var symbolGroup in platformGroup.GroupBy(x => x.Key.Symbol))
                {
                    var symbolNode = new TreeNode
                    {
                        Platform = platformGroup.Key,
                        DisplayName = symbolGroup.Key,
                        Symbol = symbolGroup.Key
                    };
                    foreach (var periodItem in symbolGroup)
                    {
                        symbolNode.Children.Add(new TreeNode
                        {
                            Platform = platformGroup.Key,
                            Symbol = symbolGroup.Key,
                            DisplayName = periodItem.Key.Period,
                            Timeframe = periodItem.Key.Period
                        });
                    }
                    platformNode.Children.Add(symbolNode);
                }
                TreeNodes.Add(platformNode);
            }
        }
        // 使用CsvHelper实现CSV导入[1,3](@ref)
        public void ImportCSV(string csvPath, TreeNode selectedNode)
        {
            using (var reader = new StreamReader(csvPath))
            using (var csv = new CsvReader(reader, CultureInfo.InvariantCulture))
            {
                var records = csv.GetRecords<dynamic>();
                var data = records.Select(x => new KLineData
                {
                    Id = $"{selectedNode.Platform}_{selectedNode.Symbol}_{selectedNode.Timeframe}_{x.Time}",
                    Platform = selectedNode.Platform,
                    Symbol = selectedNode.Symbol,
                    Period = selectedNode.Timeframe,
                    Time = DateTime.Parse(x.Time),
                    // 其他字段映射...
                });
                _repository.BulkUpsert(data); // 批量插入[11](@ref)
            }
        }
    }
}
