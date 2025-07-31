using System;
using System.Collections.Generic;
using System.Text;

namespace SalamTech.DTO.Features
{
   public class FeatuersDto
    {
         public string Name { get; set; }
        public string NameAr { get; set; }
    }
    public class CreateFeatureDto : FeatuersDto
    {
    }
    public class GetFeaturesDto
    {
        public int Id { get; set; }
        public string Name { get; set; }
    }
}
