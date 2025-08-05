using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LuanVanTotNghiep.Data.Constants.Entity
{
    public class Global
    {
        public const string CREATED_AT_DEFAULT_VALUE = "GETDATE()";
        public const int EMAIL_MAX_LENGTH = 100;
        public const int PHONE_NUMBER_MAX_LENGTH = 20;
        public const string DELETED_AT_DEFAULT_VALUE = "NULL";
        public const int FULLNAME_MAX_LENGTH = 1000;
    }
}
