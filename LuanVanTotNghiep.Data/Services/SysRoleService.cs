using LuanVanTotNghiep.Data.Interfaces.IUnitOfWork;
using LuanVanTotNghiep.Data.Interfaces.Services;
using LuanVanTotNghiep.Data.Repositories;
using LuanVanTotNghiep.DTO;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LuanVanTotNghiep.Data.Services
{
    public class SysRoleService : ISysRoleService
    {
        protected IUnitOfWork _unitOfWork;
        public SysRoleService(IUnitOfWork _IUnitOfWork)
        {
            this._unitOfWork = _IUnitOfWork;
        }
    }
}
