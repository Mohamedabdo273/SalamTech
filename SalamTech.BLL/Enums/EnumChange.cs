using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Text;
namespace SalamTech.BLL.Enums
{
    public enum EnumChange
    {
       
        [Description("Doctor")]
        Doctor = 1,

        [Description("Clinic")]
        Clinic = 2,

        [Description("Scheduele")]
        Scheduele = 3,

        [Description("DoctorSubSpecialist")]
        DoctorSubSpecialist = 4,

        [Description("HealthEntityPhone")]
        HealthEntityPhone = 5,

        [Description("DoctorCertificate")]
        DoctorCertificate = 6,

        [Description("ClinicGallary")]
        HealthEntityGallery = 7,

        
        [Description("DoctorDocuments")]
        DoctorDocuments = 8,

        [Description("CancelAppointment")]
        CancelAppointment = 9,

        [Description("Vacation")]
        Vacation = 10,

        [Description("User")]
        User = 11,
               

        [Description("Clinic Video")]
        ClinicVideo = 12,
        [Description("Doctor Video")]
        DoctorVideo = 13,
    }
}
