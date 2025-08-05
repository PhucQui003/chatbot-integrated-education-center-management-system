using DocumentFormat.OpenXml.ExtendedProperties;
using DocumentFormat.OpenXml.Spreadsheet;
using LuanVanTotNghiep.Data;
using LuanVanTotNghiep.Data.Helper.PasswordHelper;
using LuanVanTotNghiep.Data.Interfaces.Services;
using LuanVanTotNghiep.Data.ModelHelper.HashResult;
using LuanVanTotNghiep.Data.Services;
using LuanVanTotNghiep.Data.ViewModels.UserViewModels;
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
    public class EmployeeController : AppControllerBase
    {
        private IUserService _userService;
        private LuanVanTotNghiepDbContext _db;
        public EmployeeController(IUserService userService)
        {
            this._userService = userService;
            _db = new LuanVanTotNghiepDbContext();
        }

        [HttpGet]
        public async Task<IActionResult> List(string Name, string Email, string PhoneNumber)
        {
            ListViewModel result = new()
            {
                Activate = await this._userService.Get(
                    x => x.IsBlocked == false,
                    x => x.OrderByDescending(x => x.CreatedAt),
                    x => x.Role
                    ),
                Blocked = await this._userService.Get(
                    x => x.IsBlocked == true,
                    x => x.OrderByDescending(x => x.CreatedAt),
                    x => x.Role
                    )
            };

            foreach (var user in result.Activate)
            {
                if (string.IsNullOrEmpty(user.AvatarPath))
                {
                    user.AvatarPath = "/assets/images/user.jpg";
                } 
            }

            foreach (var user in result.Blocked)
            {
                if (string.IsNullOrEmpty(user.AvatarPath))
                {
                    user.AvatarPath = "/assets/images/user.jpg";
                }
            }

            if (!string.IsNullOrEmpty(Name))
                result.Activate = result
                    .Activate
                    .Where(x => x.Name.ToLower().Contains(Name.ToLower()))
                    .ToList();

            if (!string.IsNullOrEmpty(Email))
                result.Activate = result
                    .Activate
                    .Where(x => x.Email.ToLower().Contains(Email.ToLower()))
                    .ToList();

            if (!string.IsNullOrEmpty(PhoneNumber))
                result.Activate = result
                    .Activate
                    .Where(x => x.PhoneNumber.ToLower().Contains(PhoneNumber.ToLower()))
                    .ToList();

            return View(result);
        }

        [HttpGet]
        public async Task<IActionResult> Create()
        {
            ViewBag.SysRoles = _db.SysRoles
                .Select(x => new SelectListItem()
                {
                    Value = x.ID.ToString(),
                    Text = x.Name
                }).ToList();

            ViewBag.Centers = _db.Centers
                .Select(x => new SelectListItem()
                {
                    Value = x.ID.ToString(),
                    Text = x.Name
                }).ToList();

            ViewBag.Students = _db.Students
                .Select(x => new SelectListItem()
                {
                    Value = x.ID.ToString(),
                    Text = x.FullName
                }).ToList();

            return View();
        }

        [HttpPost]
        public async Task<IActionResult> Create(User user)
        {
            ViewBag.SysRoles = _db.SysRoles
                .Select(x => new SelectListItem()
                {
                    Value = x.ID.ToString(),
                    Text = x.Name
                }).ToList();

            ViewBag.Centers = _db.Centers
                .Select(x => new SelectListItem()
                {
                    Value = x.ID.ToString(),
                    Text = x.Name
                }).ToList();

            ViewBag.Students = _db.Students
                .Select(x => new SelectListItem()
                {
                    Value = x.ID.ToString(),
                    Text = x.FullName
                }).ToList();

            if (!ModelState.IsValid)
                return View(user);
            HashResult hashedResult = PasswordHelper.HashHMACSHA512("123");
            user.PasswordHash = hashedResult.Value;
            user.PasswordSalt = hashedResult.Key;
            user.CreatedAt = DateTime.Now;
            user.IsActived = true;

            _db.Users.Add(user);
            
            try
            {
                await _db.SaveChangesAsync();
                return RedirectToAction("List", "Employee");
            }
            catch (Exception ex)
            {
                return View(user);
            }
        }

        [HttpGet]
        public async Task<IActionResult> Edit(int Id)
        {
            ViewBag.SysRoles = _db.SysRoles
                .Select(x => new SelectListItem()
                {
                    Value = x.ID.ToString(),
                    Text = x.Name
                }).ToList();

            ViewBag.Centers = _db.Centers
                .Select(x => new SelectListItem()
                {
                    Value = x.ID.ToString(),
                    Text = x.Name
                }).ToList();

            ViewBag.Students = _db.Students
                .Select(x => new SelectListItem()
                {
                    Value = x.ID.ToString(),
                    Text = x.FullName
                }).ToList();

            var user = _db.Users.FirstOrDefault(x => x.ID == Id);
            
            if (user == null)
            {
                return RedirectToAction("List", "Employee");
            }

            return View(user);
        }

        [HttpPost]
        public async Task<IActionResult> Edit(User user)
        {
            ViewBag.SysRoles = _db.SysRoles
                .Select(x => new SelectListItem()
                {
                    Value = x.ID.ToString(),
                    Text = x.Name
                }).ToList();

            ViewBag.Centers = _db.Centers
                .Select(x => new SelectListItem()
                {
                    Value = x.ID.ToString(),
                    Text = x.Name
                }).ToList();

            ViewBag.Students = _db.Students
                .Select(x => new SelectListItem()
                {
                    Value = x.ID.ToString(),
                    Text = x.FullName
                }).ToList();

            if (!ModelState.IsValid)
                return View(user);

            var oldUser = _db.Users.FirstOrDefault(x => x.ID == user.ID);

            if ( oldUser == null)
            {
                return RedirectToAction("List", "Employee");
            }

            user.IsActived = true;
            user.PasswordHash = oldUser.PasswordHash;
            user.PasswordSalt = oldUser.PasswordSalt;

            _db.Entry(oldUser)
                .CurrentValues.SetValues(user);

            try
            {
                await _db.SaveChangesAsync();
                return RedirectToAction("List", "Employee");
            }
            catch (Exception ex)
            {
                return View(user);
            }
        }

        [HttpGet]
        public async Task<IActionResult> SoftDelete(int Id)
        {
            var old = _db.Users
                .FirstOrDefault(x => x.ID == Id);
            
            if (old == null)
            {
                return Ok(new { isSuccess = false });
            }
            
            old.IsBlocked = true;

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
