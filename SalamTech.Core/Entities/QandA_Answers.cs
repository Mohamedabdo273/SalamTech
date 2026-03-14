using System;
using System.Collections.Generic;

#nullable disable

namespace SalamTech.Core.Entities
{
    public partial class QandA_Answers : EntityBase
    {
        public int id { get; set; }
        public int QandAID { get; set; }
        public int DoctorID { get; set; }
        public string  Answer { get; set; }
        public DateTime AnswerDate { get; set; }
        public bool IsCancelled { get; set; }
        public bool IsNoShow { get; set; }
        
        


       
        public virtual Doctor Doctor { get; set; }
        public virtual QandA Qand { get; set; }
    }
}
