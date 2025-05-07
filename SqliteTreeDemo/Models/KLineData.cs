using SQLite;

namespace SqliteTreeDemo.Models
{
    // 实体类定义
    [Table("kline_data")]
    public class KLineData
    {
        [PrimaryKey]
        public string Id { get; set; } // 组合ID：Platform_Symbol_Period_Time
        public string Platform { get; set; }
        public string Symbol { get; set; }
        public string Period { get; set; }
        public DateTime Time { get; set; }
        public decimal Open { get; set; }
        public decimal High { get; set; }
        // 其他K线字段...
    }
}
