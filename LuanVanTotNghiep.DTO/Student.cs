using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LuanVanTotNghiep.DTO
{
    public class Student : BaseEntity
    {
        public string Code { get; set; }
        public int? CenterID { get; set; }
        public DateTime? BirthDay { get; set; }
        public string FullName { get; set; }
        public string AvatarPath { get; set; }
        public string Email { get; set; }
        public string Phone { get; set; }
        public string Address { get; set; }
        public bool IsActive { get; set; }
        public int? AccountID { get; set; }

        // navigation
        public User Account { get; set; }
        public Center Center { get; set; }
        public ICollection<Class> Classes { get; set; }
        public ICollection<Attendance> AttendancesNavigation { get; set; }
        public ICollection<DetailCourse> DetailCoursesNavigation { get; set; }
        public ICollection<ExaminationInformation> ExaminationInformationsNavigation { get; set; }
        public ICollection<ExaminationResult> ExaminationResultNavigation { get; set; }
    }
}
