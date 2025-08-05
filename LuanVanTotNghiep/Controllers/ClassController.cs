using ClosedXML.Excel;
using LuanVanTotNghiep.Data;
using LuanVanTotNghiep.Data.Constants.AppConstant;
using LuanVanTotNghiep.Data.Interfaces.Services;
using LuanVanTotNghiep.Data.ViewModels.Class;
using LuanVanTotNghiep.DTO;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Threading.Tasks;

namespace LuanVanTotNghiep.Controllers
{
    public class ClassController : AppControllerBase
    {
        private IClassService _classService;
        private ICenterService _centerService;
        private ITeacherService _teacherService;
        private LuanVanTotNghiepDbContext db;

        public ClassController(IClassService classService, ICenterService centerService, ITeacherService teacherService)
        {
            this._classService = classService;
            this._centerService = centerService;
            this._teacherService = teacherService;
            this.db = new LuanVanTotNghiepDbContext();
        }

        [Authorize(Roles = AppRolesConstant.ALL)]
        [HttpGet]
        public async Task<IActionResult> List()
        {
            string currentRole = this.CurrentRoleName;
            if (currentRole == AppRolesConstant.SYSTEM_ADMIN)
            {
                return View(await this._classService.GetAll());
            }
            else
            {
                if (this.CurrentCenterID != AppConstant.DATA_IS_NULL)
                {
                    int currentCenterID = Convert.ToInt32(this.CurrentCenterID);
                    string centerName = await this._centerService.GetName(currentCenterID);
                    return View(await this._classService.GetAll(currentCenterID));
                }
            }
            return Forbid();
        }

        [Authorize(Roles = AppRolesConstant.SYSTEM_AND_CENTER_ADMIN)]
        [HttpGet]
        public async Task<IActionResult> Edit(int id)
        {
            ViewBag.Courses = db.Courses
               .Select(x => new SelectListItem()
               {
                   Value = x.ID.ToString(),
                   Text = x.Name.ToString()
               }).ToList();
            return View(await this._classService.Get(id));
        }

        [Authorize(Roles = AppRolesConstant.SYSTEM_AND_CENTER_ADMIN)]
        [HttpPost]
        public async Task<IActionResult> Edit(Class model)
        {
            return RedirectToAction(nameof(List));
        }

        [HttpGet]
        public async Task<IActionResult> Allocation(int classID)
        {
            ViewBag.ClassID = classID;
            
            var students = await this._classService.StudentHaveNoClass(classID);
            
            students.ForEach(x =>
            {
                if (string.IsNullOrEmpty(x.AvatarPath))
                    x.AvatarPath = "/assets/images/user.jpg";
            });

            return View(students);
        }

        [HttpPost]
        public async Task<IActionResult> Allocation(int classID, string[] students)
        {
            await this._classService.AddStudents(classID, students.ToList());
            return RedirectToAction(nameof(ViewClass), new { classID = classID });
        }

        [HttpGet]
        [Authorize(Roles = AppRolesConstant.ALL)]
        public async Task<IActionResult> ViewClass(int classID)
        {
            string className = await this._classService.GetClassName(classID);
            ViewBag.ClassID = classID;
            ViewBag.ClassName = className;
            return View(await this._classService.GetStudents(classID));
        }

        [HttpGet]
        public async Task<IActionResult> Delete(int id)
        {
            await this._classService.Remove(id);
            return RedirectToAction(nameof(List));
        }

        [HttpGet]
        [Authorize(Roles = AppRolesConstant.ADMIN_AUDITOR_CENTER)]
        public async Task<IActionResult> Create(int courseID)
        {
            ViewBag.AllTeacher = null;
            ViewBag.CourseID = courseID;
            ViewBag.Courses = db.Courses
                .Select(x =>  new SelectListItem()
                {
                    Value = x.ID.ToString(),
                    Text = x.Name.ToString()
                }).ToList();
            if (this.CurrentCenterID != AppConstant.DATA_IS_NULL)
            {
                ViewBag.AllTeacher = await this._teacherService.GetInCenter(Convert.ToInt32(this.CurrentCenterID));
            }
            return View();
        }

        [HttpPost]
        [Authorize(Roles = AppRolesConstant.ADMIN_AUDITOR_CENTER)]
        public async Task<IActionResult> Create(Class newClass)
        {
            var centerID = this.CurrentCenterID;
            if (centerID == null)
            {
                throw new Exception("CenterID is null");
            }
            newClass.CenterID = Convert.ToInt32(centerID);
            await this._classService.Create(newClass);
            return RedirectToAction(nameof(List));
        }

        [HttpGet]
        [Authorize(Roles = AppRolesConstant.ALL)]
        public async Task<IActionResult> ExportExcel(int classID)
        {
            var currentClass = await this._classService.Get(classID);

            using (var workbook = new XLWorkbook())
            {
                var worksheet = workbook.Worksheets.Add(currentClass.Name);
                var currentRow = 2;
                worksheet.Cell(currentRow, 1).Value = "STT";
                worksheet.Cell(currentRow, 2).Value = "Mã sinh viên";
                worksheet.Cell(currentRow, 3).Value = "Họ và tên";
                worksheet.Cell(currentRow, 4).Value = "Ngày sinh";
                worksheet.Cell(currentRow, 5).Value = "Địa chỉ";
                worksheet.Cell(currentRow, 6).Value = "Số điện thoại";

                if (currentClass.Students == null)
                    throw new Exception("Student is null");

                int i = 1;
                foreach (var item in currentClass.Students)
                {
                    currentRow++;
                    worksheet.Cell(currentRow, 1).Value = i;
                    worksheet.Cell(currentRow, 2).Value = item.Code;
                    worksheet.Cell(currentRow, 3).Value = item.FullName;
                    worksheet.Cell(currentRow, 4).Value = item.BirthDay;
                    worksheet.Cell(currentRow, 5).Value = item.Address;
                    worksheet.Cell(currentRow, 6).Value = item.Phone;
                    i++;
                }
                using (var stream = new MemoryStream())
                {
                    workbook.SaveAs(stream);
                    var content = stream.ToArray();

                    string fileName = currentClass.Name + "(" + DateTime.Now.ToString() + ")" + ".xlsx";

                    return File(content,
                                "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet",
                                fileName);
                }
            }
        }

        [HttpPost]
        [Authorize]
        public async Task<IActionResult> Filter(ClassFilterCriteria model)
        {
            try
            {
                var query = db.Classes.AsQueryable();
                if (!String.IsNullOrEmpty(model.Name))
                {
                    query = query.Where(_ => _.Name.ToLower().Contains(model.Name.ToLower().Trim()));
                }
                if (!String.IsNullOrEmpty(model.Code))
                {
                    query = query.Where(_ => _.Code == model.Code);
                }
                if (!String.IsNullOrEmpty(model.Code))
                {
                    query = query.Include(x => x.Teacher).Where(_ => _.Teacher.FullName.ToLower().Contains(model.Manager.ToLower().Trim()));
                }
                return View("List", query.ToList());
            }
            catch(Exception ex)
            {
                return RedirectToAction("List");
            }
        }
    }
}
