using SalamTech.DTO.Appointment;
using SalamTech.DTO.Patient;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text;

namespace SalamTech.DTO
{
    public class PackageDTO
    {

        public string AreaName { get; set; }

        public string SpecName { get; set; }
        public string Packagename { get; set; }
        public string Doctorname { get; set; }
        public string DoctornameAr { get; set; }
        
        public int? PackageID { get; set; }
        public int PackagePrice { get; set; }
        public string DoctorMobile { get; set; }
        public string CityName { get; set; }
        public int Month { get; set; }
        public int Year { get; set; }
        public int Extra_inclinic_patientPrice { get; set; }
        public int Extra_inclinic_patientCount { get; set; }
        public int Package_inclinic_patient { get; set; }
        public int Complete_inclinic_patientCount { get; set; }
        public int LastMonth_inclinic_patientCount { get; set; }
        public int Extra_teleconsultationPrice { get; set; }
        public int Extra_teleconsultationCount { get; set; }
        public int Package_teleconsultation { get; set; }
        public int Complete_teleconsultation { get; set; }
        public int Extra_inclinic_insurancePrice { get; set; }
        public int Extra_inclinic_insuranceCount { get; set; }
        public int Package_inclinic_insurance { get; set; }
        public int Complete_inclinic_insurance { get; set; }
        public int PackageCashBackValue { get; set; }
        public int CashBack_Patient_Count { get; set; }
        public int PrevMonth_Patient_Count { get; set; }
        public List<DoctorSearchAppointmentOutPutDto> InclinicAppointments { get; set; }
        public List<DoctorSearchAppointmentOutPutDto> insuranceAppointments { get; set; }
        public List<DoctorSearchAppointmentOutPutDto> TeleCommunicationAppointments { get; set; }
    }





}
