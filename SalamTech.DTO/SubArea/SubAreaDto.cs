using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text;

namespace SalamTech.DTO.SubArea
{
    public class SubAreaDto
    {

        public string NameEn { get; set; }

        public string NameAr { get; set; }

        public int AreaId { get; set; }
 
    }
        public class GetSubAreaDto
        {

            public int Id { get; set; }
            public string Name { get; set; }

        }
    public class CreateSubArea:SubAreaDto
    {

    }
    public class UpdateSubAreaDto : SubAreaDto
    {
        [Required]
        public int Id { get; set; }
    }
    public class SubAreaInputDto
    {
        public int Id { get; set; }
    }
    public class GetAllSubAreaDto : SubAreaDto
    {

        public int Id { get; set; }
        public string AreaName { get; set; }
        public string CityName { get; set; }


    }
    public class subAreaSearchDto : PagedResultRequestDto
    {
        public string search { get; set; }
    }
    public class GetSubAreaInputDto
    {
        public int Id { get; set; }
    }

}
