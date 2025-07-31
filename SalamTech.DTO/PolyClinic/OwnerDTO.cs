using SalamTech.DTO.Appointment;
using SalamTech.DTO.Patient;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text;

namespace SalamTech.DTO
{
    public class OwnerDTO
    {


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
        public int? ID { get; set; }
    }


    public class OwnerIdDto
    {
        public int OwnerID { get; set; }
        public int ProfileStatus { get; set; }
    }

}
