using System;
using System.Collections.Generic;

#nullable disable

namespace SalamTech.Core.Entities
{
    public partial class UserType : EntityBase
    {
        public UserType()
        {
            Users = new HashSet<User>();
        }

        public int Id { get; set; }
        public string UserTypeNmae { get; set; }

        public virtual ICollection<User> Users { get; set; }
    }
}
