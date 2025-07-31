
using System;
using System.Collections.Generic;

#nullable disable

namespace SalamTech.Core.Entities
{
    public partial class Related_Spec : EntityBase
    {
        public Related_Spec()
        {
      
        }

        public int Id { get; set; }
        public int MainSpecID { get; set; }
        public int RelatedSpecID { get; set; }
        public int OrderId { get; set; }

 }
    }

