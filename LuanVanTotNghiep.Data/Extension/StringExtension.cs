using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LuanVanTotNghiep.Data.Extension
{
    public static class StringExtension
    {
        public static float Float(this string str)
        {
            return Convert.ToSingle(str);
        }
    }
}
