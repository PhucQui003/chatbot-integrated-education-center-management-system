using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LuanVanTotNghiep.Data.Constants.AppConstant
{
    public class AppRolesConstant
    {
        public const string SYSTEM_ADMIN = "SystemAdmin";
        public const string CENTER_ADMIN = "CenterAdmin";
        public const string CENTER_AUDITOR = "CenterAuditor";
        public const string STUDENT = "Student";
        public const string TEACHER = "Teacher";

        public const string SYSTEM_AND_CENTER_ADMIN = "SystemAdmin, CenterAdmin";
        public const string SYSTEM_CENTER_AUDITOR_ADMIN = "SystemAdmin, CenterAdmin, CenterAuditor";
        public const string ALL = "SystemAdmin, CenterAdmin, CenterAuditor, Student, Teacher";
        public const string ADMIN_AUDITOR_CENTER = "CenterAdmin, CenterAuditor";
    }
}
