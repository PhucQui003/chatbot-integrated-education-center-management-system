using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LuanVanTotNghiep.DTO
{
    public class User : BaseEntity
    {
        public string Name { get; set; }
        public string Email { get; set; }
        public string AvatarPath { get; set; }
        public byte[] PasswordHash { get; set; }
        public byte[] PasswordSalt { get; set; }
        public int SysRoleID { get; set; }
        public string PhoneNumber { get; set; }
        public int? CenterID { get; set; }
        public bool IsActived { get; set; } = false;
        public bool IsBlocked { get; set; } = false;
        public int? StudentID { get; set; }

        // navigation
        public Student Student { get; set; }
        public SysRole Role { get; set; }
        public Center Center { get; set; }
    }
}
