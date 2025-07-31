using System;
using System.Collections.Generic;

namespace SalamTech.Core.Entities
{
    public partial class ChangeLog : EntityBase
    {
        public int id { get; set; }
        public int TablePK { get; set; }
        public int TableEnumID { get; set; }
        public int ChangeTypeID { get; set; }
        public DateTime ChangeDate { get; set; }
        public int? userID { get; set; }
        public int? ChangeStatus { get; set; }
        public int? ForignKeySub { get; set; }
        public int? ForignKeyMain { get; set; }
        public int? IsCritical { get; set; }
        public bool? IsSeen { get; set; }
    }
}
