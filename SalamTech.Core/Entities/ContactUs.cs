using System;
using System.Collections.Generic;
using System.Text;

namespace SalamTech.Core.Entities
{
    public partial class ContactUs : EntityBase
    {

        public int Id { get; set; }
        public string Name { get; set; }
        public string Email { get; set; }
        public string Phone { get; set; }
        public string Subject { get; set; }
        public string Message { get; set; }


    }
}
