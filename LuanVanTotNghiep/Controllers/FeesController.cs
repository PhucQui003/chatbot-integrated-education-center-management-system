using DocumentFormat.OpenXml.Drawing.Charts;
using DocumentFormat.OpenXml.VariantTypes;
using LuanVanTotNghiep.Data;
using LuanVanTotNghiep.Data.Constants.AppConstant;
using LuanVanTotNghiep.DTO;
using LuanVanTotNghiep.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace LuanVanTotNghiep.Controllers
{
    [Authorize]
    public class FeesController : AppControllerBase
    {
        private LuanVanTotNghiepDbContext db;

        public FeesController()
        {
            db = new LuanVanTotNghiepDbContext();
        }

        [HttpGet]
        [Authorize(Roles = AppRolesConstant.SYSTEM_CENTER_AUDITOR_ADMIN)]
        public IActionResult ByCenter(string Name = "")
        {
            var center = db.Centers
                .Include(x => x.CoursesNavigation)
                .Include(x => x.StudentsNavigation)
                .ToList();
            
            if (!string.IsNullOrEmpty(Name))
            {
                center = center
                    .Where(x => x.Name.ToLower().Contains(Name.ToLower()))
                    .ToList();
            }

            if (this.CurrentRoleName == AppRolesConstant.SYSTEM_ADMIN)
            {
                return View(center);
            }    
            
            if (this.CurrentRoleName == AppRolesConstant.CENTER_ADMIN
                || this.CurrentRoleName == AppRolesConstant.CENTER_AUDITOR)
            {
                if (this.CurrentCenterID != AppConstant.DATA_IS_NULL)
                {
                    center = center
                        .Where(x => x.ID == Convert.ToInt32(this.CurrentCenterID))
                        .ToList();
                    return View(center);
                }
            }

            return Forbid();
        }

        [HttpGet]
        [Authorize(Roles = AppRolesConstant.SYSTEM_CENTER_AUDITOR_ADMIN)]
        public IActionResult ByClass(string Name = "")
        {
            var classes = db.Classes
                .Include(x => x.Students)
                .Include(x => x.Center)
                .Include(x => x.Course)
                .ToList();

            if (!string.IsNullOrEmpty(Name))
            {
                classes = classes
                    .Where(x => x.Name.ToLower().Contains(Name.ToLower()))
                    .ToList();
            }

            if (this.CurrentRoleName == AppRolesConstant.SYSTEM_ADMIN)
            {
                return View(classes);
            }

            if (this.CurrentRoleName == AppRolesConstant.CENTER_ADMIN
                || this.CurrentRoleName == AppRolesConstant.CENTER_AUDITOR)
            {
                if (this.CurrentCenterID != AppConstant.DATA_IS_NULL)
                {
                    classes = classes
                        .Where(x => x.CenterID == Convert.ToInt32(this.CurrentCenterID))
                        .ToList();
                    return View(classes);
                }
            }

            return Forbid();
        }

        [HttpGet]
        [Authorize(Roles = AppRolesConstant.SYSTEM_CENTER_AUDITOR_ADMIN)]
        public IActionResult ByYear(string Name = "")
        {
            ViewBag.FromYear = DateTime.Now.Year - 1;
            ViewBag.ToYear = DateTime.Now.Year;

            var centers = db.Centers
                .Include(x => x.CoursesNavigation)
                .ThenInclude(x => x.DetailCourses)
                .Select(x => new FeeByYearModel()
                {
                    ID = x.ID,
                    CenterName = x.Name,
                    CreatedAt = x.CreatedAt ?? DateTime.Now,
                    TotalIncome = 0
                }).ToList();

            if (!string.IsNullOrEmpty(Name))
            {
                centers = centers
                    .Where(x => x.CenterName.ToLower().Contains(Name.ToLower()))
                    .ToList();
            }

            foreach (var center in centers)
            {
                double totalIncome = 0;

                var courses = db.Courses
                    .Where(x => x.CenterID == center.ID)
                    .ToList();

                foreach (var course in courses)
                {
                    var totalRegisterCourse = db.DetailCourses
                        .Where(x => x.CourseID == course.ID)
                        .Count();

                    totalIncome += (course.Price ?? 0) * totalRegisterCourse;
                }

                center.TotalIncome = totalIncome;
            }

            if (this.CurrentRoleName == AppRolesConstant.SYSTEM_ADMIN)
            {
                return View(centers);
            }

            if (this.CurrentRoleName == AppRolesConstant.CENTER_ADMIN
                || this.CurrentRoleName == AppRolesConstant.CENTER_AUDITOR)
            {
                if (this.CurrentCenterID != AppConstant.DATA_IS_NULL)
                {
                    centers = centers
                        .Where(x => x.ID == Convert.ToInt32(this.CurrentCenterID))
                        .ToList();
                    return View(centers);
                }
            }
            return Forbid();
        }
    }
}
