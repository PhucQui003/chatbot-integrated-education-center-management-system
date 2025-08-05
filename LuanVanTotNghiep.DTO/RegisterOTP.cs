using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LuanVanTotNghiep.DTO
{
    public class RegisterOTP : BaseEntity
    {
        public string Email { get; set; }
        public string OTP { get; set; }
        public bool IsActive { get; set; } = true;
    }
}
