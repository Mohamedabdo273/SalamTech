using System;
using System.Collections.Generic;
using System.Text;

namespace SalamTech.DTO.QandA
{
    public class QandADto
    {
        public int SpecialistID { get; set; }
        public string Question { get; set; }
       
        public bool IsForMe { get; set; }
        public int GenderID { get; set; }
        public int Age { get; set; }
        public string PrevSurgery { get; set; }
        public string Chronic_disease { get; set; }

    }
    public class CreateQandADto:QandADto
    {

    }
    public class AnswerQandADto 
    {
        public int id { get; set; }
      
       
        public string Answer { get; set; }
    }
    public class getAnswerQandADto
    {
        public int? ClinicID { get; set; }
        public int DoctorID { get; set; }
        public DateTime AnswerDate { get; set; }
        public string Answer { get; set; }
        public string DoctorName { get; set; }
    }
    public class GetQandADto
    {
        public int id { get; set; }
        public int SpecialistID { get; set; }
        
        public int PatientID { get; set; }
     
        public string DoctorImage { get; set; }
        public string Question { get; set; }
        
        public bool IsForMe { get; set; }
        public int GenderID { get; set; }
        public int Age { get; set; }
        public DateTime? QDate { get; set; }
        public string PrevSurgery { get; set; } = string.Empty;
        public string Chronic_disease { get; set; } = string.Empty;
        public string SpecialityName { get; set; }
        public string SpecialityImage { get; set; }
        public string PatientFirstname { get; set; }
        public string PatientFulltname { get; set; }
        public bool IsNoShow { get; set; }
        public List<getAnswerQandADto> getAnswers { get; set; }
    }
}
