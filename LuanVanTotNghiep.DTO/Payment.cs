using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LuanVanTotNghiep.DTO
{
    public class Payment : BaseEntity
    {
        public float? Amount { get; set; }
        public string PaymentMethod { get; set; }
        public int? DetailCourseID { get; set; }
        public DateTime? PaymentDate { get; set; } = DateTime.Now;
        
        // navigation
        public DetailCourse DetailCourse { get; set; }
    }
}
