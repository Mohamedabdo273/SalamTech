using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text;

namespace SalamTech.DTO
{
   public class AreaDto
    {
       
        public string Name { get; set; }
   
        public string NameAr { get; set; }
        public float Latitude { get; set; }
        public float Longitude { get; set; }
        public int CityId { get; set; }
        public bool Inactive { get; set; } = false;
    }

    public class GetAreaDto 
    {

        public int Id { get; set; }
        public string Name { get; set; }
        public float Latitude { get; set; }
        public float Longitude { get; set; }

    }

    public class CreateAreaDto : AreaDto
    { 
    }

    public class UpdateAreaDto : AreaDto
    {
        [Required]
        public int Id { get; set; }
    }
    //public class GetAreaInfoDto
    //{
    //    public int Id { get; set; }
    //    public string Name { get; set; }
    //    public int cityId { get; set; }
    //}
    public class GetAllAreaDto:AreaDto
    {

        public int Id { get; set; }
        public string CityName { get; set; }


    }
    public class GetAreaInputDto
    {

        public int Id { get; set; }

    }


}
