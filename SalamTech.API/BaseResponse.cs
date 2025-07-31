using Microsoft.AspNetCore.Http;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace SalamTech.API
{
    public class BaseResponse
    {
        public string Message { get; set; } = "Success";

        public int MessageCode { get; set; } = StatusCodes.Status200OK;

        public object Data { get; set; }
        public bool Sucess { get; set; } = true;
    }
}
