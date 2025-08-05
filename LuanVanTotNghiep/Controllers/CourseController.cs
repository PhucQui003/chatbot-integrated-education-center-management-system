using DocumentFormat.OpenXml.Office2010.Excel;
using LuanVanTotNghiep.Data;
using LuanVanTotNghiep.DTO;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using System;
using System.Linq;
using System.Threading.Tasks;

namespace LuanVanTotNghiep.Controllers
{

    public class CourseController : Controller
    {
        private LuanVanTotNghiepDbContext _db;

        public CourseController()
        {
            _db = new LuanVanTotNghiepDbContext();
        }

        public IActionResult Index(string Name = "")
        {

            var course = _db.Courses
                .Include(x => x.Center)
                .Include(x => x.SysLevel)
                .Where(x => x.DeletedAt == null)
                .ToList();

            if (!string.IsNullOrEmpty(Name))
            {
                var q = Name.ToLower();
                course = course.Where(x => x.Name.ToLower().Contains(q))
                    .ToList();
            }

            return View(course);
        }

        [HttpGet]
        public IActionResult Create()
        {
            ViewBag.Centers = _db.Centers.Select(x => new SelectListItem()
            {
                Value = x.ID.ToString(),
                Text = x.Name
            }).ToList();

            ViewBag.Levels = _db.SysLevels.Select(x => new SelectListItem()
            {
                Value = x.ID.ToString(),
                Text = x.Name.ToString()
            }).ToList();

            return View();
        }

        [HttpPost]
        public IActionResult Create(Course course)
        {
            ViewBag.Centers = _db.Centers.Select(x => new SelectListItem()
            {
                Value = x.ID.ToString(),
                Text = x.Name
            }).ToList();

            ViewBag.Levels = _db.SysLevels.Select(x => new SelectListItem()
            {
                Value = x.ID.ToString(),
                Text = x.Name.ToString()
            }).ToList();

            if(!ModelState.IsValid)
            {
                TempData["ErrorMessage"] = "Giá trị nhập vào khoá học không hợp lệ !";
                return View(course);
            }

            course.CreatedAt = DateTime.Now;

            _db.Courses.Add(course);

            try
            {
                _db.SaveChanges();
                TempData["SuccessMessage"] = "Thêm mới khoá học thành công !";
                return RedirectToAction("Index", "Course");
            }
            catch (Exception ex)
            {
                TempData["ErrorMessage"] = "Lỗi khi thêm mới khoá học !";
                return View(course);
            }
        }

        [HttpGet]
        public async Task<IActionResult> Edit(int Id)
        {
            ViewBag.Centers = _db.Centers.Select(x => new SelectListItem()
            {
                Value = x.ID.ToString(),
                Text = x.Name
            }).ToList();

            ViewBag.Levels = _db.SysLevels.Select(x => new SelectListItem()
            {
                Value = x.ID.ToString(),
                Text = x.Name.ToString()
            }).ToList();

            var course = _db.Courses.FirstOrDefault(x => x.ID == Id);

            if (course == null)
            {
                TempData["ErrorMessage"] = "Không tìm thấy khoá học cần sửa !";
                return RedirectToAction("Index", "Course");
            }

            return View(course);
        }

        [HttpPost]
        public async Task<IActionResult> Edit(Course course)
        {
            ViewBag.Centers = _db.Centers.Select(x => new SelectListItem()
            {
                Value = x.ID.ToString(),
                Text = x.Name
            }).ToList();

            ViewBag.Levels = _db.SysLevels.Select(x => new SelectListItem()
            {
                Value = x.ID.ToString(),
                Text = x.Name.ToString()
            }).ToList();

            if (!ModelState.IsValid)
            {
                TempData["ErrorMessage"] = "Giá trị nhập vào không hợp lệ !";
                return View(course);
            }

            var oldCourse = _db.Courses.FirstOrDefault(x => x.ID == course.ID);

            if (oldCourse == null)
            {
                TempData["ErrorMessage"] = "Không tìm thấy khoá học cần sửa !";
                return RedirectToAction("Index", "Course");
            }

            _db.Entry(oldCourse)
                .CurrentValues.SetValues(course);

            try
            {
                _db.SaveChanges();
                TempData["SuccessMessage"] = "Sửa thông tin khoá học thành công !";
                return RedirectToAction("Index", "Course");
            }
            catch (Exception ex)
            {
                TempData["ErrorMessage"] = "Sửa thông tin khoá học không thành công !";
                return View(course);
            }
        }


        public ActionResult softDelete(int id)
        {
            var old = _db.Courses
               .FirstOrDefault(x => x.ID == id);

            if (old == null)
            {
                return Ok(new { isSuccess = false });
            }

            old.DeletedAt = DateTime.Now;
            _db.Update(old);

            try
            {
                _db.SaveChanges();
                return Ok(new { isSuccess = true });
            }
            catch (Exception ex)
            {
                return Ok(new { isSucess = false });
            }
        }
    }
}
