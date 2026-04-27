using System;
using System.Collections.Generic;

#nullable disable

namespace SalamTech.Core.Entities
{
    public partial class User : EntityBase
    {
        public User()
        {
            Doctors = new HashSet<Doctor>();
            InverseCreatedByNavigation = new HashSet<User>();
            MobileClinicForms = new HashSet<MobileClinicForm>();
            Patients = new HashSet<Patient>();
            Activities = new HashSet<CRM_Activities>();
        }

        public int Id { get; set; }
        public string Email { get; set; }
        public string Phone { get; set; }
        public string Password { get; set; }
        public int UserTypeId { get; set; }
        public bool Inactive { get; set; }
        public DateTime CreatedDate { get; set; }
        public int? CreatedBy { get; set; }
        public int? RoleID { get; set; }
        public string Name { get; set; }
        public string FCM { get; set; }
        public bool IsVerified { get; set; }

        public virtual User CreatedByNavigation { get; set; }
        public virtual UserType UserType { get; set; }
        public virtual ICollection<Doctor> Doctors { get; set; }
        public virtual ICollection<CRM_Activities> Activities { get; set; }
        public virtual ICollection<User> InverseCreatedByNavigation { get; set; }
        public virtual ICollection<MobileClinicForm> MobileClinicForms { get; set; }
        public virtual ICollection<Patient> Patients { get; set; }
         
    }
}
