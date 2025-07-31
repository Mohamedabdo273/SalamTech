using System;
using System.Collections.Generic;
using System.Text;

namespace SalamTech.Core.Entities
{
    public partial class DoctorVacations:EntityBase
    {
        public int id { get; set; }
        public int DoctorID { get; set; }
        public int? ClinicID { get; set; }
        public DateTime FromDate { get; set; }
        public DateTime ToDate { get; set; }
        public string VacationName { get; set; }
        public DateTime? CreateDate { get; set; }


    }
}
