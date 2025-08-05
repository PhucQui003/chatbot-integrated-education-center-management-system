using LuanVanTotNghiep.Data.Constants.AppConstant;
using LuanVanTotNghiep.Data.Constants.ErrorConstant;
using LuanVanTotNghiep.Data.Helper.JwtHelper;
using LuanVanTotNghiep.Data.Interfaces.Services;
using LuanVanTotNghiep.Data.ModelHelper.ResponseResult;
using LuanVanTotNghiep.Data.ViewModels.UserViewModels;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace LuanVanTotNghiep.Controllers
{
    public class AuthenticationController : AppControllerBase
    {
        private readonly IUserService _userService;

        public AuthenticationController(IUserService userService)
        {
            this._userService = userService;
        }

        [AllowAnonymous]
        [HttpGet]
        public async Task<IActionResult> Register()
        {
            return View();
        }

        [AllowAnonymous]
        [HttpPost]
        public async Task<JsonResult> Register([FromBody] RegisterViewModel model)
        {
            try
            {
                await this._userService.Register(model);
                await this._userService.SendMailForNewUser(model.Email);
                return Json(new ResponseResult()
                {
                    IsSuccess = true
                });
            }
            catch (Exception ex)
            {
                Console.WriteLine(ex.Message);
                return Json(new ResponseResult()
                {
                    IsSuccess = false,
                    Payload = model,
                    Error = new ErrorModel()
                    {
                        ErrorMessage = ex.Message
                    }
                });
            }
        }

        [AllowAnonymous]
        [HttpPost]
        public async Task<JsonResult> OTPAuthentication([FromBody] OTPAuthenticationViewModel model)
        {
            if (model != null || !String.IsNullOrEmpty(model.OTP) || !String.IsNullOrEmpty(model.Email))
            {
                try
                {
                    bool isCorrectOTPCode = await this._userService.RegisterOTPAuthentication(model.Email, model.OTP);
                    if (isCorrectOTPCode)
                    {
                        await this._userService.ActivateUser(model.Email);
                        return Json(new ResponseResult()
                        {
                            IsSuccess = true
                        });
                    }
                }
                catch (Exception ex)
                {
                    return Json(new ResponseResult()
                    {
                        IsSuccess = false,
                        Error = new ErrorModel()
                        {
                            ErrorMessage = ex.Message
                        }
                    });
                }
            }
            return Json(new ResponseResult()
            {
                IsSuccess = false,
                Error = new ErrorModel()
                {
                    ErrorCode = ErrorConstant.ErrorCode.EmailOrOTPIsNull.ToString(),
                    ErrorMessage = ErrorConstant.ErrorMessage[ErrorConstant.ErrorCode.EmailOrOTPIsNull]
                }
            });
        }

        [AllowAnonymous]
        [HttpGet]
        public async Task<IActionResult> Login()
        {
            if (User.Identity.IsAuthenticated)
            {
                if (User.IsInRole(AppRolesConstant.STUDENT))
                {
                    return RedirectToAction("StudentHome", "Home");
                }
                return RedirectToAction("Index", "Home");
            }
            return View();
        }

        [AllowAnonymous]
        [HttpPost]
        public async Task<JsonResult> Login([FromBody] LoginViewModel model)
        {
            if (model != null || !String.IsNullOrEmpty(model.Email) || !String.IsNullOrEmpty(model.Password))
            {
                try
                {
                    string token = await _userService.Verify(model.Email, model.Password);
                    Response.Cookies.Append(JwtBearerDefaults.AuthenticationScheme, token);
                    return Json(new ResponseResult()
                    {
                        IsSuccess = true,
                        Payload = token
                    });
                }
                catch (Exception ex)
                {
                    return Json(new ResponseResult()
                    {
                        IsSuccess = false,
                        Error = new ErrorModel()
                        {
                            ErrorMessage = ex.Message
                        }
                    });
                }
            }
            else
            {
                return Json(new ResponseResult()
                {
                    IsSuccess = false,
                    Error = new ErrorModel()
                    {
                        ErrorMessage = ErrorConstant.ErrorMessage[ErrorConstant.ErrorCode.EmailOrPasswordIsNull]
                    }
                });
            }
        }

        [Authorize]
        public async Task<IActionResult> LogOut()
        {
            Response.Cookies.Delete(JwtBearerDefaults.AuthenticationScheme);
            return RedirectToAction(nameof(Login));
        }

        [HttpGet]
        [Route("/403")]
        public IActionResult Forbiden()
        {
            return View();
        }

        [HttpGet]
        [Route("/400")]
        public IActionResult NotFound()
        {
            return View();
        }
    }
}
