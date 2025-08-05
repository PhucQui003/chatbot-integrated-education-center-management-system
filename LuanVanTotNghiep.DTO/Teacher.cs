using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LuanVanTotNghiep.DTO
{
    public class Teacher : BaseEntity
    {
        public string Code { get; set; }
        public string FullName { get; set; }
        public string AvatarPath { get; set; }
        public string Email { get; set; }
        public string Phone { get; set; }
        public int CenterID { get; set; }
        public ICollection<Class> ClassesNavigation { get; set; }
        public ICollection<ExaminationInformation> ExaminationInformationsNavigation { get; set; }

        // navigation
        public Center Center { get; set; }
    }
}
