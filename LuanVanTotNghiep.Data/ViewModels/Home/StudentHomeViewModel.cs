using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LuanVanTotNghiep.Data.ViewModels.Home
{
    public class StudentHomeViewModel
    {
        public IEnumerable<LuanVanTotNghiep.DTO.Course> CenterCourse { get; set; }
        public IEnumerable<LuanVanTotNghiep.DTO.Course> SystemCourse { get; set; }
    }
}
