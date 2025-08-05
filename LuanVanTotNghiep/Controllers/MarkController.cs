using LuanVanTotNghiep.Data;
using LuanVanTotNghiep.Data.Constants.AppConstant;
using LuanVanTotNghiep.Data.Extension;
using LuanVanTotNghiep.Data.Interfaces.Services;
using LuanVanTotNghiep.Data.ViewModels.Mark;
using LuanVanTotNghiep.DTO;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace LuanVanTotNghiep.Controllers
{
    public class MarkController : Controller
    {
        protected IExamService _examService;
        private LuanVanTotNghiepDbContext db;
        private int _currentExamID = 0;

        public MarkController(IExamService examService)
        {
            this._examService = examService;
            db = new LuanVanTotNghiepDbContext();
        }

        [Authorize(Roles = AppRolesConstant.SYSTEM_AND_CENTER_ADMIN)]
        [HttpGet]
        public async Task<IActionResult> EnterScore(int examID)
        {
            this._currentExamID = examID;
            Subject subject = await this._examService.GetSubject(examID);
            if (subject == Subject.English)
            {
                return RedirectToAction(nameof(EnterScoreEnglish), new { examID = examID });
            }
            else
            {
                return RedirectToAction(nameof(EnterScoreIT), new { examID = examID });
            }
        }

        [HttpGet]
        [Authorize(Roles = AppRolesConstant.SYSTEM_AND_CENTER_ADMIN)]
        public async Task<IActionResult> EnterScoreIT(int examID)
        {
            TempData["ExamID"] = examID;
            return View(await this._examService.GetExam(examID));
        }

        [HttpGet]
        [Authorize(Roles = AppRolesConstant.SYSTEM_AND_CENTER_ADMIN)]
        public async Task<IActionResult> EnterScoreEnglish(int examID)
        {
            TempData["ExamID"] = examID;
            return View(await this._examService.GetExam(examID));
        }

        [HttpPost]
        public async Task<JsonResult> EnterScoreEnglish([FromBody] ICollection<EnterScoreViewModel> model)
        {
            foreach (var item in model)
            {
                float listening = item.Listening.Float();
                float writting = item.Writting.Float();
                float reading = item.Reading.Float();
                float speaking = item.Speaking.Float();

                float average = (float)((listening + writting + reading + speaking) / 4);

                ExaminationResult newResult = new()
                {
                    StudentID = Convert.ToInt32(item.ID),
                    ExamID = Convert.ToInt32(TempData["ExamID"]),
                    EnglishMark = new()
                    {
                        Listening = listening,
                        Writting = writting,
                        Reading = reading,
                        Speaking = speaking,
                        Average = average
                    }
                };
                await db.AddAsync(newResult);
                await db.SaveChangesAsync();
            }
            return Json(true);
        }

        [HttpPost]
        public async Task<JsonResult> EnterScoreIT([FromBody] ICollection<EnterScoreViewModel> model)
        {
            foreach (var item in model)
            {
                float word = item.Word.Float();
                float excel = item.Excel.Float();
                float powerpoint = item.Powerpoint.Float();
                float access = item.Access.Float();

                float average = (float)((word + excel + powerpoint + access) / 4);

                ExaminationResult newResult = new()
                {
                    StudentID = Convert.ToInt32(item.ID),
                    ExamID = Convert.ToInt32(TempData["ExamID"]),
                    ITMark = new()
                    {
                        Word = word,
                        Excel = excel,
                        Powerpoint = powerpoint,
                        Access = access,
                        Average = average
                    }
                };
                await db.AddAsync(newResult);
                await db.SaveChangesAsync();
            }
            return Json(true);
        }

        [HttpGet]
        public async Task<IActionResult> ShowMark(int examID)
        {
            var exam = await db.Examinations
                .Where(x => x.ID == examID)
                .Include(x => x.Center)
                .Include(x => x.ExaminationResultNavigation)
                .ThenInclude(x => x.Student)

                .Include(x => x.ExaminationResultNavigation)
                .ThenInclude(x => x.EnglishMark)

                .Include(x => x.ExaminationResultNavigation)
                .ThenInclude(x => x.ITMark)

                .SingleOrDefaultAsync();

            ViewBag.ExamName = exam.ExamName;
            ViewBag.Subject = exam.Center.Subject;
            return View(exam.ExaminationResultNavigation);
        }
    }
}
