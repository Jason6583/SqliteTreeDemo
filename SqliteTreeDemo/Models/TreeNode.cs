using System.Collections.ObjectModel;

namespace SqliteTreeDemo.Models
{
    // 树节点模型
    public class TreeNode
    {
        public string DisplayName { get; set; }
        public string Platform { get; set; }
        public string Symbol { get; set; }
        public string Timeframe { get; set; }
        public ObservableCollection<TreeNode> Children { get; set; } = new ObservableCollection<TreeNode>();
    }
}
