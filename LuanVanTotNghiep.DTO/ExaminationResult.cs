using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LuanVanTotNghiep.DTO
{
    public class ExaminationResult : BaseEntity
    {
        public int StudentID { get; set; }
        public Student Student { get; set; }
        public int ExamID { get; set; }
        public Examination Examination { get; set; }
        public int? EnglishMarkID { get; set; }
        public EnglishMark EnglishMark { get; set; }
        public int? ITMarkID { get; set; }
        public ITMark ITMark { get; set; }
        public string Remarks { get; set; }
    }
}
