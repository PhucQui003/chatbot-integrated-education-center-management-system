using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LuanVanTotNghiep.Data.ModelHelper.ResponseResult
{
    public class ResponseResult
    {
        public bool IsSuccess { get; set; }
        public object Payload { get; set; } = null;
        public ErrorModel Error { get; set; } = null;
    }

    public class ErrorModel
    {
        public string ErrorCode { get; set; } = null;
        public string ErrorMessage { get; set; }
    }
}
