using ClosedXML.Excel;
using LuanVanTotNghiep.Data;
using LuanVanTotNghiep.Data.Constants.AppConstant;
using LuanVanTotNghiep.Data.Helper.CurrencyHelper;
using LuanVanTotNghiep.Data.Interfaces.Services;
using LuanVanTotNghiep.Data.ViewModels.Course;
using LuanVanTotNghiep.DTO;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Threading.Tasks;

namespace LuanVanTotNghiep.Controllers
{
    [Authorize]
    public class CourseRegisterController : AppControllerBase
    {
        private ICourseService _courseService;
        private IStudentService _studentService;
        private IDetailCourseService _detailCourseService;
        private LuanVanTotNghiepDbContext db;

        public CourseRegisterController(ICourseService courseService
            , IStudentService studentService, IDetailCourseService detailCourseService)
        {
            this._courseService = courseService;
            this._studentService = studentService;
            this._detailCourseService = detailCourseService;
            db = new LuanVanTotNghiepDbContext();
        }

        [HttpGet]
        [Authorize(Roles = AppRolesConstant.ALL)]
        public async Task<IActionResult> List(int? centerID)
        {
            if (centerID == null)
            {
                if (this.CurrentCenterID != null && this.CurrentCenterID != AppConstant.DATA_IS_NULL)
                {
                    return View(await this._courseService.Get(Convert.ToInt32(this.CurrentCenterID)));
                }
                else
                    throw new Exception("CenterID is null");
            }
            else
            {
                return View(await this._courseService.Get(centerID ?? 0));
            }
        }

        [HttpGet]
        public async Task<IActionResult> GetClasses(int courseID)
        {
            return View(await this._courseService.GetClasses(courseID));
        }

        [HttpGet]
        public async Task<IActionResult> Create()
        {
            return View();
        }

        // Sinh viên đăng ký khoá học 
        [HttpGet]
        public async Task<IActionResult> Register(int courseId)
        {
            int currentLoginId = Convert.ToInt32(this.CurrentUserID);
            
            var account = db.Users.Where(x => x.IsActived && x.ID == currentLoginId)
                .FirstOrDefault();
            
            if (account == null)
            {
                TempData["ErrorMessage"] = "Người dùng không có quyền truy cập !";
                return RedirectToAction("List", "CourseRegister");
            }   
            
            if (!account.StudentID.HasValue)
            {
                TempData["ErrorMessage"] = "Không tìm thấy mã học viên gắn với thông tin tài khoản hiện tại !";
                return RedirectToAction("List", "CourseRegister");
            }    

            var student = db.Students
                .Where(x => x.IsActive && x.ID == account.StudentID.Value)
                .FirstOrDefault();

            if (student == null)
            {
                TempData["ErrorMessage"] = "Người dùng không phải học viên";
                return RedirectToAction("List", "CourseRegister");
            }

            var course = db
                .Courses.Where(x => x.ID == courseId)
                .FirstOrDefault();

            if (course == null)
            {
                TempData["ErrorMessage"] = "Không tìm thấy khoá học cần đăng ký !";
                return RedirectToAction("StudentHome", "Home");
            }

            // Kiểm tra sinh viên đã đăng ký course này chưa
            var temp = db.DetailCourses
                .Where(x => x.StudentID == student.ID 
                    && x.CourseID == course.ID)
                .FirstOrDefault();

            if (temp != null)
            {
                TempData["ErrorMessage"] = "Khoá học này đã được đăng ký !";
                return RedirectToAction("StudentHome", "Home");
            }

            DetailCourse obj = new DetailCourse();
            obj.StudentID = student.ID;
            obj.CourseID = course.ID;

            db.DetailCourses.Add(obj);

            try
            {
                db.SaveChanges();
            }
            catch (Exception ex)
            {
                TempData["ErrorMessage"] = "Lỗi khi lưu dữ liệu đăng ký !";
                return RedirectToAction("StudentHome", "Home");
            }

            TempData["SuccessMessage"] = "Lưu thông tin đăng ký thành công !";
            // Trở về trang chủ sinh viên
            return RedirectToAction("StudentHome", "Home");
            //return View(student);
        }

        [HttpGet]
        [Authorize(Roles = AppRolesConstant.ADMIN_AUDITOR_CENTER)]
        public async Task<IActionResult> AddFees(int courseID)
        {
            ViewBag.CourseID = courseID;
            return View(await this._studentService.GetAll());
        }

        [HttpGet]
        [Authorize(Roles = AppRolesConstant.ADMIN_AUDITOR_CENTER)]
        public async Task<IActionResult> ExportBill(int courseID, int studentID)
        {
            var course = await db.Courses
                .Include(x => x.Center)
                .SingleOrDefaultAsync(x => x.ID == courseID && x.DeletedAt == null);

            var student = await db.Students.
                SingleOrDefaultAsync(x => x.ID == studentID && x.DeletedAt == null);
            if (course != null && student != null)
            {
                using (var workbook = new XLWorkbook(@"Templates\Mau-phieu-thu.xlsx"))
                {
                    var workSheet = workbook.Worksheet(1);
                    var a = workSheet.Cell(1, 1).Value;
                    string currentDate = $"Ngày {DateTime.Now.Day} tháng {DateTime.Now.Month} năm {DateTime.Now.Year}";

                    workSheet.Cell(6, 6).Value = currentDate;
                    workSheet.Cell(7, 10).Value = "Quyển số: " + student.ID;
                    workSheet.Cell(11, 1).Value = $"Họ và tên người nộp tiền: {student.FullName.ToUpper()}";
                    workSheet.Cell(12, 1).Value = $"Địa chỉ: {student.Address}";
                    workSheet.Cell(13, 1).Value = $"Lý do nộp: Học phí khóa học {course.Name}";
                    workSheet.Cell(14, 1).Value = String.Format("Số tiền: {0:#,##0.##} VNĐ", course.Price ?? 0);
                    workSheet.Cell(14, 5).Value = $"(Viết bằng chữ): {Number2Letter.Convert(Convert.ToSingle(course.Price))}";
                    workSheet.Cell(16, 8).Value = currentDate;

                    if (course.Center != null)
                    {
                        workSheet.Cell(1, 1).Value = course.Center.Name;
                        workSheet.Cell(2, 1).Value = course.Center.Address;
                    }

                    using (var stream = new MemoryStream())
                    {
                        workbook.SaveAs(stream);
                        var content = stream.ToArray();

                        string fileName = $"phieuthu1.xlsx";

                        return File(content,
                                    "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet",
                                    fileName);
                    }
                }
            }
            else
            {
                throw new Exception("Student or Course not exists in system.");
            }
        }
    }
}
