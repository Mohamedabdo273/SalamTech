using System;
using System.Collections.Generic;
using System.Text;

namespace SalamTech.DTO
{
    public class GetChangeTypeDto
    {
        public int id { get; set; }
        public int? TablePK { get; set; }
        public int? TableEnumID { get; set; }
        public int? ChangeTypeID { get; set; }
        public DateTime? ChangeDate { get; set; }
        public int? userID { get; set; }
        public int? NewStatus { get; set; }
        public string  Docname { get; set; }
        public int? ForignKeySub { get; set; }
        public int? ForignKeyMain { get; set; }
        public int? IsCritical { get; set; }

    }
    public class CreateChangeTypeDto: GetChangeTypeDto
    {


    }
    public class UpdateChangeTypeDto: GetChangeTypeDto
    {

    }
    
}
