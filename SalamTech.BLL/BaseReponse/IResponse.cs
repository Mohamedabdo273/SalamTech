using System;
using System.Collections.Generic;
using System.Text;

namespace SalamTech.BLL.BaseReponse
{
    public interface IResponse<T>
    {
        public string Message { get; set; }

        public int MessageCode { get; set; }

        public T Data { get; set; }

        public bool Success { get; set; }
    }
}
