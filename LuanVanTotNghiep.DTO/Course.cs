using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LuanVanTotNghiep.DTO
{
    public class Course : BaseEntity
    {
        public string Name { get; set; }
        public int? Lesson { get; set; } // số bài học
        public double? Price { get; set; }
        public int? CenterID { get; set; }
        public int? LevelID { get; set; }
        public int? ExamID { get; set; }

        // navigation
        public SysLevel SysLevel { get; set; }
        public Examination Examination { get; set; }
        public Center Center { get; set; }
        public ICollection<DetailCourse> DetailCourses { get; set; }
        public ICollection<Class> ClassesNavigation { get; set; }
        public ICollection<Fees> FeesNavigation { get; set; }
    }
}
