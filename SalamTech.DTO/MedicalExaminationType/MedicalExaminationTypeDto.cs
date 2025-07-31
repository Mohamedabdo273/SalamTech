using System;
using System.Collections.Generic;
using System.Text;

namespace SalamTech.DTO.MedicalExaminationType
{
    public class GetMedicalExaminationTypeDto
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public string Image { get; set; }
        public bool Inactive { get; set; }
        public string description { get; set; }
     }

}
