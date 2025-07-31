using System;
using System.Collections.Generic;

#nullable disable

namespace SalamTech.Core.Entities
{
    public partial class UserTypes : EntityBase
    {

        public int Id { get; set; }
        public string Name { get; set; }
        public string NameAr { get; set; }
        public int UserTypeId { get; set; }
        public string Image { get; set; }
        public bool active { get; set; }

     }
}
