using LuanVanTotNghiep.Data;
using LuanVanTotNghiep.Data.Constants.AppConstant;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace LuanVanTotNghiep.Controllers
{
    public class CalendarController : AppControllerBase
    {
        private LuanVanTotNghiepDbContext db = new LuanVanTotNghiepDbContext();

        [Authorize(Roles = AppRolesConstant.ADMIN_AUDITOR_CENTER)]
        public async Task<IActionResult> ListOfTeacher()
        {
            if (this.CurrentCenterID != null 
                && this.CurrentCenterID != AppConstant.DATA_IS_NULL)
            {
                var allTeacher = await db.Classes.Where(x => x.CenterID == int.Parse(this.CurrentCenterID)).ToListAsync();
                return View(allTeacher);
            }
            throw new Exception("CenterID is null");
        }

        public async Task<IActionResult> Calendar(int classID)
        {
            var a = await db.Teachers.Where(x => x.CenterID == int.Parse(this.CurrentCenterID)).ToListAsync();
            ViewBag.Classes = a;
            ViewBag.ClassName = await db.Classes.Where(x => x.ID == classID).Select(x => x.Name).SingleOrDefaultAsync();
            return View();
        }
    }
}
