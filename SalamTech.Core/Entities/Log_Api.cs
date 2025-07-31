using System;
using System.Collections.Generic;

#nullable disable

namespace SalamTech.Core.Entities
{
    public partial class Log_Api : EntityBase
    {
        
        public long Id { get; set; }
        public string _Schema { get; set; }
        public string _Host { get; set; }
        public string  _Path { get; set; }
        public string _QueryString { get; set; }
        public string _Body { get; set; }
        public string UserID { get; set; }
        public string UserToken { get; set; }
        public bool IsRequest { get; set; }
        

    }
}
