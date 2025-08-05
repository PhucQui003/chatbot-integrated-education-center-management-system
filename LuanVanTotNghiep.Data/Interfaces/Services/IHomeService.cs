using LuanVanTotNghiep.Data.ViewModels.Home;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LuanVanTotNghiep.Data.Interfaces.Services
{
    public interface IHomeService
    {
        Task<HomeViewModel> Home(int? centerID);
    }
}
