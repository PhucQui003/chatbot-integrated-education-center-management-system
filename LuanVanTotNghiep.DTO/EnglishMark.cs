using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LuanVanTotNghiep.DTO
{
    public class EnglishMark : BaseEntity
    {
        public float? Listening { get; set; }
        public float? Writting { get; set; }
        public float? Reading { get; set; }
        public float? Speaking { get; set; }
        public float? Average { get; set; }
        public string Result { get; set; }
        public int? DetailCourseID { get; set; }

        // navigation
        public DetailCourse DetailCourse { get; set; }
        public ICollection<ExaminationResult> ExaminationResultNavigation { get; set; }
    }
}
