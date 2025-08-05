using LuanVanTotNghiep.DTO;
using PagedList.Core;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LuanVanTotNghiep.Data.ViewModels.CenterViewModels
{
    public class ListViewModel
    {
        public ICollection<Center> Activate { get; set; }
        public ICollection<Center> Deleted { get; set; }
    }
}
