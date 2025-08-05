using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LuanVanTotNghiep.DTO
{
    public enum AttendanceEnum
    {
        Absent,
        Present
    }

    public class Attendance
    {
        public int ID { get; set; }
        public int? StudentID { get; set; }
        public int? ClassID { get; set; }
        public DateTime? Date { get; set; }
        public AttendanceEnum Status { get; set; }

        // navigation
        public Class Class { get; set; }
        public Student Student { get; set; }
    }
}
