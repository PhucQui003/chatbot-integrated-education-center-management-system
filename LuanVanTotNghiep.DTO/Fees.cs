using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LuanVanTotNghiep.DTO
{
    public class Fees : BaseEntity
    {
        public int? CourseID { get; set; }
        public Course Course { get; set; }
        public string PaidContent { get; set; }
        public string Unit { get; set; }
        public int Amount { get; set; }
        public double Money { get; set; }
        public double Sum { get; set; }
    }
}
