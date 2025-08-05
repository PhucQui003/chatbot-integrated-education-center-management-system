using DocumentFormat.OpenXml.VariantTypes;
using LuanVanTotNghiep.Data;
using LuanVanTotNghiep.Data.Constants.AppConstant;
using LuanVanTotNghiep.Data.Interfaces.Services;
using LuanVanTotNghiep.Data.ViewModels.Home;
using LuanVanTotNghiep.DTO;
using LuanVanTotNghiep.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Filters;
using Microsoft.CodeAnalysis.CSharp.Syntax;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Threading.Tasks;

namespace LuanVanTotNghiep.Controllers
{
    public class HomeController : AppControllerBase
    {
        private IHomeService _homeService;
        private ICourseService _courseService;
        private LuanVanTotNghiepDbContext db;
        public HomeController(IHomeService homeService
            , ICourseService courseService)
        {
            this._homeService = homeService;
            this._courseService = courseService;
            db = new LuanVanTotNghiepDbContext();
        }

        [Authorize(Roles = AppRolesConstant.ALL)]
        public async Task<IActionResult> Index()
        {
            string currentRole = this.CurrentRoleName;
            if (currentRole == AppRolesConstant.SYSTEM_ADMIN)
            {
                return View(await this._homeService.Home(centerID: null));
            }
            else if (currentRole == AppRolesConstant.CENTER_ADMIN 
                || currentRole == AppRolesConstant.CENTER_AUDITOR
                || currentRole == AppRolesConstant.TEACHER)
            {
                string currentCenter = this.CurrentCenterID;
                if (currentCenter != AppConstant.DATA_IS_NULL)
                {
                    var model = await this._homeService.Home(Convert.ToInt32(currentCenter));
                    return View(model);
                }
                throw new Exception("User is center admin but CenterID is null");
            }
            else if(currentRole == AppRolesConstant.STUDENT)
            {
                return RedirectToAction(nameof(StudentHome));
            }
   
            return View(new HomeViewModel());
        }

        [HttpGet]
        [Authorize]
        public async Task<IActionResult> StudentHome()
        {
            if(this.CurrentCenterID == null)
            {
                throw new Exception("CenterID is null");
            }
            var model = await this._courseService
                .StudentHome(Convert.ToInt32(this.CurrentCenterID));
            return View(model);
        }

        public IActionResult Privacy()
        {
            return View();
        }

        [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
        public IActionResult Error()
        {
            return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
        }

        public IActionResult Profile()
        {
            string currentRole = this.CurrentRoleName;

            if (currentRole == AppRolesConstant.SYSTEM_ADMIN)
            {
                ViewBag.Role = "Quản trị viên";
                return View();
            }
            else if (currentRole == AppRolesConstant.CENTER_ADMIN
                || currentRole == AppRolesConstant.CENTER_AUDITOR)
            {
                string currentCenter = this.CurrentCenterID;

                if (currentCenter != AppConstant.DATA_IS_NULL)
                {
                    ViewBag.Role = "Quản lý trung tâm";
                    return View();
                }
                throw new Exception("User is center admin but CenterID is null");
            }
            else if (currentRole == AppRolesConstant.STUDENT)
            {
                ViewBag.Role = "Học viên";
                return View();
            }

            ViewBag.Role = "Không xác định";
            return View();
        }

        public IActionResult Contact()
        {
            string currentCenter = this.CurrentCenterID;

            if (currentCenter != AppConstant.DATA_IS_NULL)
            {
                var currentCenterObj = db.Centers.FirstOrDefault(x => x.ID == int.Parse(currentCenter));
                
                if (currentCenterObj != null)
                    return View(currentCenterObj);
            }

            var center = db.Centers.FirstOrDefault();

            return View(center);
        }

        [HttpGet]
        public IActionResult LichHoc()
        {
            var user = db.Users.Where(x => x.ID == this.CurrentUserID)
                .FirstOrDefault();
            
            if (user == null)
            {
                return RedirectToAction("Index", "Home");
            }

            if (this.CurrentRoleName != AppRolesConstant.STUDENT)
            {
                return RedirectToAction(nameof(Index), "Home");
            }

            var classes = db.Classes
                .Include(x => x.Course)
                .Include(x => x.Center)
                .Include(x => x.Teacher)
                .Include(x => x.Students)
                .Where(x => x.Status == ClassStatus.Started 
                    && x.Students.Any(y => y.AccountID == user.ID))
                .ToList();

            return View(classes);
        }

        [HttpGet]
        public IActionResult LichThi()
        {
            var user = db.Users.Where(x => x.ID == this.CurrentUserID)
                .FirstOrDefault();

            if (user == null)
            {
                return RedirectToAction("Index", "Home");
            }

            if (this.CurrentRoleName != AppRolesConstant.STUDENT)
            {
                return RedirectToAction(nameof(Index), "Home");
            }

            var exams = db.Examinations
                .Include(x => x.Center)
                .Include(x => x.Course)
                .Include(x => x.ExaminationInformationsNavigation)
                .ThenInclude(x => x.Teachers)
                .ToList();

            var examsInfo = db.ExaminationInformations
                .Where(x => x.StudentsNavigation.Any(x => x.AccountID == user.ID))
                .ToList();

            List<Examination> studentExams = new List<Examination>();

            foreach (var exam in exams)
            {
                if (examsInfo.Any(x => x.ExaminationID == exam.ID)) 
                    studentExams.Add(exam);
            }

            return View(studentExams);
        }
    }
}
