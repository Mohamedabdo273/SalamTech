using System;
using System.Collections.Generic;

namespace SalamTech.Core.Entities
{
    public partial class ChangeLog_Details : EntityBase
    {
        public int id { get; set; }
        public int ChangeID { get; set; }
        public string FieldName { get; set; }
        public string OldValue { get; set; }
        public string NewValue { get; set; }
        public int status { get; set; }
        public int? UserID { get; set; }
        public DateTime? updateDate { get; set; }
        public int? ForignKeySub { get; set; }
        public int? ForignKeyMain { get; set; }

        public string OldValueName { get; set; }
        
        public string NewValueName { get; set; }


    }
}
