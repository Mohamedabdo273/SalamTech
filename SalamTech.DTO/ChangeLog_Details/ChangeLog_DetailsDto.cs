using System;
using System.Collections.Generic;
using System.Text;

namespace SalamTech.DTO
{
    public class GetChangeLog_DetailsDto
    {

        public int id { get; set; }
        public int ChangeID { get; set; }
        public string FieldName { get; set; }
        public string OldValue { get; set; }
        public string NewValue { get; set; }
        public string OldValueName { get; set; }
        public string NewValueName { get; set; }
        public int status { get; set; }
        public int UserID { get; set; }
        public DateTime updateDate { get; set; }
        public int? ForignKeySub { get; set; }
        public int? ForignKeyMain { get; set; }
    }
    public  class LogSearchInput: PagedResultRequestDto
    {
        public int StatusID { get; set; }
        public int? ChangeType { get; set; }
        public DateTime? ChangeDate { get; set; }
        public DateTime? FromDate { get; set; } // New property
        public DateTime? ToDate { get; set; }   // New property
        public int? TableEnumID { get; set; }
    }
}
