using System;
using System.Collections.Generic;
using System.Text;

namespace SalamTech.DTO.NationalVacations
{
    public class GetNationalVacationsDto
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public DateTime TimeFrom { get; set; }
        public DateTime TimeTo { get; set; }

    }
}
