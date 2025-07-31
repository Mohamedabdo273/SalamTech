using System;
using System.Collections.Generic;
using System.Text;

namespace SalamTech.DTO
{
    public class GetHomeServiceDto
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public string Image { get; set; }
        public bool Inactive { get; set; }
        public int SpecialityId { get; set; }
    }
}
