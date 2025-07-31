using System;
using System.Collections.Generic;
using System.Text;
using Microsoft.AspNetCore.Http;

namespace SalamTech.DTO.SMSRequest
{
   public class SMSRequestDto
    {
        public string message { get; set; }
        public string mobiles { get; set; }
        public string username { get; set; }
        public string Password { get; set; }
        public string sendername { get; set; }
    }
}
