using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text;

namespace SalamTech.DTO
{
    public class Patient_InsuranceDTO
    {

        public int Id { get; set; }
        public int PatientID { get; set; }
        public string Insurance_CompanyID { get; set; }
        public DateTime IssueDate { get; set; }
        public DateTime EndDate { get; set; }
        public string ImageURL { get; set; }


    }
    public class CreatePatient_InsuranceDTO
    {


        public string Insurance_CompanyID { get; set; }
        public DateTime IssueDate { get; set; }
        public DateTime EndDate { get; set; }
      


    }
    public class getPatient_InsuranceDTO
    {
        public int Id { get; set; }
        public int PatientID { get; set; }
        public string InsCompanyID { get; set; }
        public DateTime IssueDate { get; set; }
        public DateTime EndDate { get; set; }
        public string ImageURL { get; set; }
        public string PatientName { get; set; }
        public string InsCompanyName { get; set; }


    }

}