using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LuanVanTotNghiep.DTO
{
    public class ExaminationInformation : BaseEntity
    {
        public int ExaminationID { get; set; }
        public DateTime? ExamTime { get; set; }
        public string ExamClassroom { get; set; }
        public ICollection<Student> StudentsNavigation { get; set; }
        public ICollection<Teacher> Teachers { get; set; }
        public string Remarks { get; set; }
        public Examination Examination { get; set; }
    }
}
