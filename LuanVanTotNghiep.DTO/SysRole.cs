using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LuanVanTotNghiep.DTO
{
    public class SysRole : BaseEntity
    {
        public string Name { get; set; }
        public string IndentityCode { get; set; }

        // navigation
        public ICollection<User> UsersNavigation { get; set; }
    }
}
