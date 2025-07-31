using System;
using System.Collections.Generic;

#nullable disable

namespace SalamTech.Core.Entities
{
    public partial class Poly_owner : EntityBase
    {
        public Poly_owner()
        {

        }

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
        public int UserType { get; set; }
        public int UserID { get; set; }


    }
}
