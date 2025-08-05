using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LuanVanTotNghiep.DTO
{
    public enum ClassStatus
    {
        NotStart,
        Started,
        Ended
    }

    public class Class : BaseEntity
    {
        public string Name { get; set; }
        public string Code { get; set; }
        public int? ExpectedStudentNumber { get; set; }
        public DateTime? ExpectedStartDate { get; set; }
        public DateTime? ExpectedEndDate { get; set; }
        public DateTime? ActualStartDate { get; set; }
        public DateTime? ActualEndDate { get; set; }
        public int? TeacherID { get; set; }
        public int? CourseID { get; set; }
        public int? CenterID { get; set; }
        public ClassStatus Status { get; set; } = ClassStatus.NotStart;
        public string Remark { get; set; }

        // navigation
        public Course Course { get; set; }
        public ICollection<DetailCourse> DetailCoursesNavigation { get; set; }
        public Center Center { get; set; }
        public Teacher Teacher { get; set; }
        public ICollection<Attendance> AttendancesNavigation { get; set; }
        public ICollection<Student> Students { get; set; }
    }
}
