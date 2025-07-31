using System;
using System.Collections.Generic;
using System.Text;

namespace SalamTech.Core.Entities
{
    public partial class Doctor_Videos : EntityBase
    {
        public int Id { get; set; }
        public int DoctorID { get; set; }
        public string VideoURL { get; set; }
        public virtual Doctor Doctor { get; set; }

    }
}
