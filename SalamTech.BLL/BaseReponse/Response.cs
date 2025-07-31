using Microsoft.AspNetCore.Http;
using System;
using System.Collections.Generic;
using System.Text;

namespace SalamTech.BLL.BaseReponse
{
    internal class Response<T> : IResponse<T> where T : class
    {
        public string Message { get; set; } = "Success";

        public int MessageCode { get; set; } = StatusCodes.Status200OK;

        public T Data { get; set; }
        public bool Success { get; set; } = true;
    }
}
