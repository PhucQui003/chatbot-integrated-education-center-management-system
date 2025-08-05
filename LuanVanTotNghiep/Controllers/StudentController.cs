using DocumentFormat.OpenXml.VariantTypes;
using LuanVanTotNghiep.Data;
using LuanVanTotNghiep.Data.Constants.AppConstant;
using LuanVanTotNghiep.Data.Interfaces.Services;
using LuanVanTotNghiep.DTO;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace LuanVanTotNghiep.Controllers
{
    [Authorize]
    public class StudentController : AppControllerBase
    {
        private IStudentService _studentService;
        private LuanVanTotNghiepDbContext _db;
        public StudentController(IStudentService studentService)
        {
            this._studentService = studentService;
            _db = new LuanVanTotNghiepDbContext();
        }

        [HttpGet]
        [Authorize(Roles = AppRolesConstant.ALL)]
        public async Task<IActionResult> List(string Name, string Email, string PhoneNumber)
        {
            if (this.CurrentRoleName == AppRolesConstant.SYSTEM_ADMIN)
            {
                var result = await _studentService.GetAll();

                if (!string.IsNullOrEmpty(Name))
                    result = result
                        .Where(x => x.FullName.ToLower().Contains(Name.ToLower()))
                        .ToList();

                if (!string.IsNullOrEmpty(Email))
                    result = result
                        .Where(x => x.Email.ToLower().Contains(Email.ToLower()))
                        .ToList();

                if (!string.IsNullOrEmpty(PhoneNumber))
                     result = result
                        .Where(x => x.Phone.ToLower().Contains(PhoneNumber.ToLower()))
                        .ToList();

                return View(result);
            }
            else
            {
                if(this.CurrentCenterID == AppConstant.DATA_IS_NULL)
                {
                    throw new Exception("CenterID is null");
                }

                var result = await _studentService.Get(Convert.ToInt32(this.CurrentCenterID));
                
                if (!string.IsNullOrEmpty(Name))
                    result = result
                        .Where(x => x.FullName.ToLower().Contains(Name.ToLower()))
                        .ToList();

                if (!string.IsNullOrEmpty(Email))
                    result = result
                        .Where(x => x.Email.ToLower().Contains(Email.ToLower()))
                        .ToList();

                if (!string.IsNullOrEmpty(PhoneNumber))
                    result = result
                       .Where(x => x.Phone.ToLower().Contains(PhoneNumber.ToLower()))
                       .ToList();

                return View(result);
            }
        }

        [HttpGet]
        public async Task<IActionResult> Create()
        {
            ViewBag.Centers = _db.Centers.Select(x => new SelectListItem()
            {
                Value = x.ID.ToString(),
                Text = x.Name
            }).ToList();

            return View();
        }

        [HttpPost]
        public async Task<IActionResult> Create(Student student)
        {
            ViewBag.Centers = _db.Centers.Select(x => new SelectListItem()
            {
                Value = x.ID.ToString(),
                Text = x.Name
            }).ToList();

            if (!ModelState.IsValid)
                return View(student);

            student.IsActive = true;
            _db.Students.Add(student);
            try
            {
                _db.SaveChanges();
                return RedirectToAction("List", "Student");
            }
            catch (Exception ex)
            {
                return View(student);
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

            var student = _db.Students.FirstOrDefault(x => x.ID == Id);
            
            if (student == null)
                return RedirectToAction("List", "Student");

            return View(student);
        }

        [HttpPost]
        public async Task<IActionResult> Edit(Student student)
        {
            ViewBag.Centers = _db.Centers.Select(x => new SelectListItem()
            {
                Value = x.ID.ToString(),
                Text = x.Name
            }).ToList();

            if (!ModelState.IsValid)
                return View(student);

            var oldStudent = _db.Students.FirstOrDefault(x => x.ID == student.ID);
            
            if (oldStudent == null)
                return RedirectToAction("List", "Student");

            oldStudent.IsActive = true;

            _db.Entry(oldStudent)
                .CurrentValues.SetValues(student);
            
            try
            {
                _db.SaveChanges();
                return RedirectToAction("List", "Student");
            }
            catch (Exception ex)
            {
                return View(student);
            }
        }

        [HttpGet]
        public async Task<IActionResult> SoftDelete(int Id)
        {
            var old = _db.Students
                .FirstOrDefault(x => x.ID == Id);

            if (old == null)
            {
                return Ok(new { isSuccess = false });
            }

            old.IsActive = false;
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
