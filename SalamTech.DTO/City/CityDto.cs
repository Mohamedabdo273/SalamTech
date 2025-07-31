using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text;

namespace SalamTech.DTO
{
    public class CityDto
    {
        [Required]
        public string Name { get; set; }
        [Required]
        public string NameAr { get; set; }
        [Required]
        public int CountryId { get; set; }
        public bool Inactive { get; set; }
    }
    public class CreateCityDto : CityDto
    {

    }
    public class UpdateCityDto : CityDto
    {
        [Required]
        public int Id { get; set; }

    }

    public class GetCityDto
    {

        public int Id { get; set; }
        public string Name { get; set; }



    }

    public class GetAllCitiesDto : CityDto
    {

        public int Id { get; set; }
        public string CountryName { get; set; }


    }
    public class CityInputDto
    {

        public int CountryId { get; set; }



    }

    public class GetCityInputDto
    {

        public int Id { get; set; }

    }
}