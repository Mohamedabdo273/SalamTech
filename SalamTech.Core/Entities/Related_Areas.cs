using System;
using System.Collections.Generic;

#nullable disable

namespace SalamTech.Core.Entities
{
    public partial class Related_Areas : EntityBase
    {
        public Related_Areas()
        {
           
        }

        public int Id { get; set; }
        public int MainAreaID { get; set; }
        public int SubAreaID { get; set; }
        public int SubAreaOrder { get; set; }
        

        
    }
}
