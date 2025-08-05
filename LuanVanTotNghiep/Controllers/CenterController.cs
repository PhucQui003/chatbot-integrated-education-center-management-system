using LuanVanTotNghiep.Data.Constants.AppConstant;
using LuanVanTotNghiep.Data.Constants.ErrorConstant;
using LuanVanTotNghiep.Data.Interfaces.Services;
using LuanVanTotNghiep.Data.ModelHelper.CenterFilterCriteria;
using LuanVanTotNghiep.Data.ModelHelper.ResponseResult;
using LuanVanTotNghiep.Data.ViewModels.CenterViewModels;
using LuanVanTotNghiep.DTO;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace LuanVanTotNghiep.Controllers
{
    public class CenterController : AppControllerBase
    {
        protected ICenterService _centerService;
        public CenterController(ICenterService _ICenterService)
        {
            this._centerService = _ICenterService;
        }

        [Authorize(Roles = AppRolesConstant.SYSTEM_AND_CENTER_ADMIN)]
        [HttpGet]
        public async Task<IActionResult> List(string Name, string Email, string PhoneNumber, string Manager)
        {
            var result = await _centerService.All();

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

            if (!string.IsNullOrEmpty(Manager))
                result.Activate = result
                    .Activate.Where(x => x.Manager.ToLower().Contains(Manager.ToLower()))
                    .ToList();

            return View(result);
        }

        [HttpPost]
        public JsonResult Filter([FromBody] CenterFilterCriteria data)
        {
            if (data == null)
            {
                return Json(new ResponseResult()
                {
                    IsSuccess = false,
                    Error = new ErrorModel()
                    {
                        ErrorMessage = ErrorConstant.ErrorMessage[ErrorConstant.ErrorCode.FilterIsNull]
                    }
                });
            }
            var result = this._centerService.Filter(data);
            return Json(new ResponseResult()
            {
                IsSuccess = true,
                Payload = result
            });
        }


        [HttpGet]
        public async Task<IActionResult> Create()
        {
            return View();
        }

        [HttpPost]
        public async Task<IActionResult> Create(Center model)
        {
            await this._centerService.Create(model);
            return RedirectToAction("List");
        }

        [HttpGet]
        public async Task<IActionResult> Edit(int id)
        {
            var center = await this._centerService.Find(id);
            return View(center);
        }

        [HttpPost]
        public JsonResult Edit([FromBody] Center model)
        {
            try
            {
                this._centerService.Update(model);
                return Json(new ResponseResult()
                {
                    IsSuccess = true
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

        [HttpGet]
        public async Task<JsonResult> SoftDelete(int id)
        {
            try
            {
                await this._centerService.SoftDelete(id);
                return Json(new ResponseResult()
                {
                    IsSuccess = true
                });
            }
            catch (Exception ex)
            {

                return Json(new ResponseResult()
                {
                    IsSuccess = true,
                    Error = new ErrorModel()
                    {
                        ErrorMessage = ex.Message
                    }
                });
            }
        }
    }
}
