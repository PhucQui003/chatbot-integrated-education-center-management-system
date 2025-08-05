using LuanVanTotNghiep.Data.Constants.AppConstant;
using LuanVanTotNghiep.Data.Interfaces.Services;
using LuanVanTotNghiep.DTO;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.VisualBasic;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace LuanVanTotNghiep.Controllers
{
    [Authorize]
    public class ExamController : AppControllerBase
    {
        private readonly IExamService _examService;
        private readonly ICenterService _centerService;
        private readonly IStudentService _studentService;

        public ExamController(IExamService examService, ICenterService centerService, IStudentService studentService)
        {
            this._examService = examService;
            this._centerService = centerService;
            this._studentService = studentService;
        }

        [HttpGet]
        [Authorize(Roles = AppRolesConstant.ALL)]
        public async Task<IActionResult> List()
        {
            List<Examination> examinations = new List<Examination>();

            if (this.CurrentRoleName == AppRolesConstant.SYSTEM_ADMIN)
            {
                examinations = await this._examService.All(centerID: null);

                examinations.ForEach(x =>
                {
                    if (DateTime.Now < x.StartDate)
                    {
                        x.Status = ExamStatus.NotStart;
                    }

                    if ((x.StartDate <= DateTime.Now) && (DateTime.Now <= x.EndDate))
                    {
                        x.Status = ExamStatus.Starting;
                    }

                    if (DateTime.Now > x.EndDate)
                    {
                        x.Status = ExamStatus.End;
                    }
                });
                return View(examinations);
            }
            else if (this.CurrentRoleName == AppRolesConstant.CENTER_ADMIN 
                || this.CurrentRoleName == AppRolesConstant.TEACHER)
            {
                if (this.CurrentCenterID != AppConstant.DATA_IS_NULL)
                {
                    examinations = await this._examService.All(Convert.ToInt32(this.CurrentCenterID));
                    examinations.ForEach(x =>
                    {
                        if (DateTime.Now < x.StartDate)
                        {
                            x.Status = ExamStatus.NotStart;
                        }

                        if ((x.StartDate <= DateTime.Now) && (DateTime.Now <= x.EndDate))
                        {
                            x.Status = ExamStatus.Starting;
                        }

                        if (DateTime.Now > x.EndDate)
                        {
                            x.Status = ExamStatus.End;
                        }
                    });
                    return View(examinations);
                }
            }

            return Forbid();
        }

        [HttpGet]
        public async Task<JsonResult> GetCourses(int centerID)
        {
            var coursesInCenter = await this._centerService.GetCourses(centerID);
            return Json(coursesInCenter);
        }

        [HttpGet]
        public async Task<IActionResult> Create()
        {
            var model = await this._examService.GetInforForAddExam();
            return View(model);
        }

        [HttpPost]
        public async Task<IActionResult> Create(string name, int centerID, int courseID, DateTime startDate, DateTime endDate)
        {
            await this._examService.Create(name, centerID, courseID, startDate, endDate);
            return RedirectToAction(nameof(List));
        }

        [HttpGet]
        public async Task<IActionResult> Schedule(int examID)
        {
            return View();
        }

        [HttpGet]
        public async Task<IActionResult> AddStudent(int examID)
        {
            return View(await this._studentService.StudentNoInExam(examID));
        }
    }
}
