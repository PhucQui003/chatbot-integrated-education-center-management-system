using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LuanVanTotNghiep.DTO
{
    public class ITMark : BaseEntity
    {
        public float? Word { get; set; }
        public float? Excel { get; set; }
        public float? Powerpoint { get; set; }
        public float? Access { get; set; }
        public float? Average { get; set; }
        public string Result { get; set; }
        public int? DetailCourseID { get; set; }
        public ICollection<ExaminationResult> ExaminationResultNavigation { get; set; }
    }
}
