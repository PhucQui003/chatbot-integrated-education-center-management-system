using LuanVanTotNghiep.DTO;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LuanVanTotNghiep.Data.ViewModels.Exam
{
    public class AddExamViewModel
    {
        public ICollection<Teacher> AllTeachers { get; set; }
        public ICollection<LuanVanTotNghiep.DTO.Class> Classes { get; set; }
        public ICollection<Center> Centers { get; set; }
    }
}
