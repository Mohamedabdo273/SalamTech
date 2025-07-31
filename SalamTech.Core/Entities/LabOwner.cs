using System;
using System.Collections.Generic;

#nullable disable

namespace SalamTech.Core.Entities
{
    public partial class LabOwner : EntityBase
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public string NameAr { get; set; }
        public string IdNumber { get; set; }
        public string IdImageFront { get; set; }
        public string IdImageBack { get; set; }
        public string Email { get; set; }
        public string Phone { get; set; }
        public string Mobile1 { get; set; }
        public string Mobile2 { get; set; }
        public int UserId { get; set; }
        public int LabId { get; set; }
        public int BranchId { get; set; }
        public int RoleId { get; set; }
        

    }
}
