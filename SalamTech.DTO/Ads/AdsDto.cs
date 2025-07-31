using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
namespace SalamTech.DTO.Ads
{
   public class GetAdsDto
    {
        public int Id { get; set; }
        public string CompName { get; set; }
        public string VideoLink { get; set; }
        public bool IsVideo { get; set; }
        public bool Deleted { get; set; }
        public bool IsDoctor { get; set; }
        public int PageID { get; set; }
        public int? CategoryID { get; set; }
        public string Discription { get; set; }
        public string URL { get; set; }
        //public string Img3 { get; set; }
        //public string Img4 { get; set; }
        //public string Img5 { get; set; }
        public bool IsDefault { get; set; }
        public int AdOrder { get; set; }
        public List<GetAd_ImagesDto>  getAd_ImagesDtos { get; set; }
     //   public List<GetAd_periodDto>  getAd_PeriodDtos { get; set; }


    }
    public class GetAd_ImagesDto
    {
        public int Id { get; set; }
        public int AdID { get; set; }
        public string ImageURL { get; set; }
        public int ImageOrder { get; set; }
        public bool Deleted { get; set; }
    }
    public class GetAd_periodDto
    {
        public int Id { get; set; }
        public DateTime StartDate { get; set; }
        public DateTime EndDate { get; set; }
        public bool Deleted { get; set; }
        public int AdID { get; set; }
    }
    public class GetHomeAdsDto
    {

        public string VideoLink { get; set; }
        public bool IsVideo { get; set; }




    }
}
