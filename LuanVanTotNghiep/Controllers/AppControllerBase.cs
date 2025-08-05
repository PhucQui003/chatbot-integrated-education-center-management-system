using LuanVanTotNghiep.Data.Constants.AppConstant;
using LuanVanTotNghiep.Data.Interfaces.Services;
using LuanVanTotNghiep.DTO;
using Microsoft.AspNetCore.Mvc;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Claims;
using System.Threading;
using System.Threading.Tasks;

namespace LuanVanTotNghiep.Controllers
{
    public class AppControllerBase : Controller
    {
        protected string CurrentName
        {
            get
            {
                return HttpContext.User.Identity.Name;
            }
        }

        protected int CurrentUserID
        {
            get
            {
                return Convert.ToInt32(HttpContext.User.FindFirstValue(ClaimTypes.NameIdentifier));
            }
        }

        protected string CurrentRoleName
        {
            get
            {
                return HttpContext.User.FindFirstValue(ClaimTypes.Role);
            }
        }

        protected string CurrentEmail
        {
            get
            {
                return HttpContext.User.FindFirstValue(ClaimTypes.Email);
            }
        }

        protected string CurrentCenterID
        {
            get
            {
                return HttpContext.User.FindFirstValue(AppClaimTypes.CenterID);
            }
        }
    }
}
