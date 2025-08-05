using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LuanVanTotNghiep.DTO
{
    public class SysLevel : BaseEntity
    {
        public int Sign { get; set; }
        public int Name { get; set; }

        // navigation
        public ICollection<Course> CourseNavigation { get; set; }
    }
}
