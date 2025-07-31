using System;
using System.Collections.Generic;
using System.Text;

namespace SalamTech.DTO
{
    public class GetSurveyDto
    {
        public int ID { get; set; }
        public int TypeID { get; set; }
        public int Q1 { get; set; }
        public int Q2 { get; set; }
        public int Q3 { get; set; }
        public int Q4 { get; set; }
        public int Q5 { get; set; }
        public int Q6 { get; set; }
        public int Q7 { get; set; }
        public int Q8 { get; set; }
        public int Q9 { get; set; }
        public int Q10 { get; set; }
        public string Notes { get; set; }
        public DateTime? CreateDate { get; set; }
    }
    public class CreateSurvey : GetSurveyDto
    {

    }

}
