using LuanVanTotNghiep.DTO;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LuanVanTotNghiep.Data.ViewModels.UserViewModels
{
    public class ListViewModel
    {
        public IEnumerable<User> Activate { get; set; }
        public IEnumerable<User> Blocked { get; set; }
    }
}
