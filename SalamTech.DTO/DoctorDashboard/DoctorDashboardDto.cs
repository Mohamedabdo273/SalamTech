using System;
using System.Collections.Generic;
using System.Text;

namespace SalamTech.DTO.DoctorDashboard
{
  
    public class GetDoctorDashboardDto
    {

        public int TotalAppointmentCount { get; set; }
        public int UpComingAppointmentCount { get; set; }
        public decimal TodayAppointmentCount { get; set; }
        public int ClinicId { get; set; }
        public List<GetMedicalEximationListDto> getMedicalEximationListDtos { get; set; }
        public List<HealthEntityDto.GetDoctorClinicDto> Clinics { get; set; }
        public int ClinicsCount { get; set; }
        public int StatusId { get; set; }
        public int Notification_Count { get; set; }
    }

    public class GetMedicalEximationListDto
    { 
        public int MedicalTypeId { get; set; }
        public string MedicalTypeName { get; set; }
        public int MedicalTypeCount { get; set; }
        public string Image { get; set; }
    }
    public class GetDoctorDashboardDtoDet
    {

        public int TotalAppointmentCount { get; set; }
        public int UpComingAppointmentCount { get; set; }
        public decimal TodayAppointmentCount { get; set; }
        public int ClinicId { get; set; }


        public List<GetMedicalEximationListDto> getMedicalEximationListDtos { get; set; }

    }
    public class GetDoctorDashboardDtoo
    {




        public List<GetDoctorDashboardDtoDet> getMedicalEximationListDtosMain { get; set; }

    }

}
