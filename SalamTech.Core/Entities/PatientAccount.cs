using System;
using System.Collections.Generic;
using System.Text;

namespace SalamTech.Core.Entities
{
    public partial class PatientAccount:EntityBase
    {
        public int Id { get; set; }
        public int PatientId { get; set; }
        public DateTime? Date { get; set; }
        public string Service { get; set; }
        public string DoctorName { get; set; }
        public int DoctorId { get; set; }
        public decimal ServiceFee { get; set; }
        public decimal Paid { get; set; }
        public bool? Deleted { get; set; }
        public virtual Patient Patient { get; set; }

    }
}
