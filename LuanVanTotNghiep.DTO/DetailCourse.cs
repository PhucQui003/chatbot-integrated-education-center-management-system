using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LuanVanTotNghiep.DTO
{
    public enum DetailCourseActive
    {
        NotActive,
        Active
    }

    public class DetailCourse : BaseEntity
    {
        public int? StudentID { get; set; }
        public int? CourseID { get; set; }
        public DetailCourseActive Active { get; set; } = DetailCourseActive.Active;
        public DateTime DateRegister { get; set; } = DateTime.Now;

        // navigation
        public Course Course { get; set; }
        public ICollection<EnglishMark> EnglishMarksNavigation { get; set; }
        public ICollection<ITMark> ITMarkNavigation { get; set; }
        public ICollection<Payment> PaymentsNavigation { get; set; }
    }
}
