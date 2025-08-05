using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LuanVanTotNghiep.DTO
{
    public enum Subject
    {
        English,
        IT
    }

    public class Center : BaseEntity
    {
        public string Name { get; set; }
        public string Address { get; set; }
        public string Email { get; set; }
        public string PhoneNumber { get; set; }
        public string Manager { get; set; }
        public string Introduce { get; set; }
        public Subject Subject { get; set; }

        // navigation
        public ICollection<User> UsersNavigation { get; set; }
        public ICollection<Course> CoursesNavigation { get; set; }
        public ICollection<Class> ClassesNavigation { get; set; }
        public ICollection<Teacher> TeachersNavigation { get; set; }
        public ICollection<Student> StudentsNavigation { get; set; }
        public ICollection<DetailCourse> DetailCoursesNavigation { get; set; }
        public ICollection<Examination> ExaminationNavigation { get; set; }
    }
}
