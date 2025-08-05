using System;

namespace LuanVanTotNghiep.Models
{
    public class FeeByYearModel
    {
        public int ID { get; set; }
        public string CenterName { get; set; }
        public DateTime? CreatedAt { get; set; }
        public double? TotalIncome { get; set; }
    }
}
