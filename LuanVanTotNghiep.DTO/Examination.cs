using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LuanVanTotNghiep.DTO
{
    public enum ExamStatus
    {
        NotStart,
        Starting,
        End
    }

    public class Examination : BaseEntity
    {
        public string ExamName { get; set; }
        public DateTime StartDate { get; set; }
        public DateTime EndDate { get; set; }
        public int CourseID { get; set; }
        public int CenterID { get; set; }
        public Course Course { get; set; }
        public Center Center { get; set; }
        public ExamStatus Status { get; set; }
        public ICollection<ExaminationInformation> ExaminationInformationsNavigation { get; set; }
        public ICollection<ExaminationResult> ExaminationResultNavigation { get; set; }
    }
}
