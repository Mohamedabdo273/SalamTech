using SalamTech.DTO.HealthEntityDto;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text;

namespace SalamTech.DTO.Offers
{
    public class Offer_CategoriesMainDTO : Offer_CategoriesSubDTO
    {


        public string image { get; set; }


    }
    public class ActiveOffersCountDTO : Offer_CategoriesMainDTO
    {


        public int OfferCount { get; set; }


    }
    public class CreateActiveOffers_TotalsDto
    {
        [Required]
        public string NameEn { get; set; }

        [Required]
        public string NameAr { get; set; }

        public string Image { get; set; }

        [Required]
        public int SpecID { get; set; }

        public int OfferCount { get; set; } = 0;
    }

    public class UpdateActiveOffers_TotalsDto
    {
        [Required]
        public int Id { get; set; }

        public string NameEn { get; set; }

        public string NameAr { get; set; }

        public string Image { get; set; }

        public int? SpecID { get; set; }

        public int? OfferCount { get; set; }
    }

    public class GetActiveOffers_TotalsDto
    {
        public int Id { get; set; }
        public string NameEn { get; set; }
        public string NameAr { get; set; }
        public string Image { get; set; }
        public int SpecID { get; set; }
        public int OfferCount { get; set; }
    }
    public class Offer_CategoriesSubDTO
    {
        public int id { get; set; }

        public string Name { get; set; }




    }
    public class GetOffer_CategoriesDTO
    {

        public int ParentID { get; set; }


    }
    public class ActiveOffersDTO
    {

        public int Id { get; set; }
        public int HealthEntityId { get; set; }
        public int Offer_Categoriesid { get; set; }
        public decimal PriceBefore { get; set; }
        public int DiscountPerc { get; set; }
        public decimal PriceAfter { get; set; }
        public DateTime StartDate { get; set; }
        public DateTime EndDate { get; set; }
        public string ServiceName { get; set; }
         
        public string DeviceName { get; set; }
     
        public string Desc { get; set; }
       
       
       
        public int OfferSubCategoryID { get; set; }
        public int SessionCount { get; set; }
        public int OfferStatus { get; set; }
        public string CS_Comment { get; set; }
        public string Doctor_Comment { get; set; }
        public string L3name { get; set; }
        
        public string L2Name { get; set; }
        
      
        public string L1name { get; set; }
        public int SpecID { get; set; }
        public string L1image { get; set; }

        public int L3ID { get; set; }
        public int L2ID { get; set; }
        public int L1ID { get; set; }
        public int bookings { get; set; }
        public GetDoctorDto doctorDto { get; set; }
        public GetHealthEntityDoctorDto HealthEntityDTO { get; set; }
        public List<GetDoctorWorkingSchedualDto> getDoctorWorkingSchedualDtos { get; set; }
    }
    public class ClinicOfferDetailsDTO
    {
        public int id { get; set; }
        public int HealthEntityId { get; set; }
        public int CountOfReservations { get; set; }
        public string HealthEntityName { get; set; }
        public string DoctorName { get; set; }
        public string AreaName { get; set; }
        public double PriceBefore { get; set; }
        public int DiscountPerc { get; set; }
        public double PriceAfter { get; set; }
        public string ServiceDes { get; set; }
        public string DeviceName { get; set; }
        public string ImageURL { get; set; }
    }
    public class GetHealthEntityOffersDTO
    {
        public int id { get; set; }
        public int HealthEntityId { get; set; }
        public string  HealthEntityName { get; set; }
        public int Offer_Categoriesid { get; set; }
        public double PriceBefore { get; set; }
        public int DiscountPerc { get; set; }
        public double PriceAfter { get; set; }
        public DateTime StartDate { get; set; }
        public DateTime EndDate { get; set; }
        public string ServiceNameEn { get; set; }
        public string ServiceDescEn { get; set; }
        public string DeviceNameEn { get; set; }
        public string DeviceNameAr { get; set; }
        public int? SessionCount { get; set; }
        public string DescAr { get; set; }
        public string DescEn { get; set; }
        public int OfferSubCategoryID { get; set; }
        public int OfferMainCategoryID { get; set; }
        public int OfferSubCategoryL1ID { get; set; }
        public string OfferMainCategoryName { get; set; }
        public string OfferSubCategoryL1Name { get; set; }


        public string ServiceNameAr { get; set; }
        public string ServiceDescAr { get; set; }
        public string Doctor_Comment { get; set; }
        public string CS_Comment { get; set; }
        public int OfferStatus { get; set; }
        public List<GetHealthEntityOfferGalleryDto> offerGalleryDtos { get; set; }
    }
   
    public class HealthEntityOfferGalleryDto
    {
        public int ClinicOfferId { get; set; }

    }
    public class GetHealthEntityGallaryDto
    {
        public int Id { get; set; }
        public string ImageUrl { get; set; }
    }
    public class GetHealthEntityOfferGalleryDto
    {
        public int Id { get; set; }
        public string ImageUrl { get; set; }
    }
    public class CreateHealthEntityOffersDTO
    {
 
       
        public int HealthEntityId { get; set; }
        public int Offer_Categoriesid { get; set; }
        public double PriceBefore { get; set; }
        public int DiscountPerc { get; set; }
        public double PriceAfter { get; set; }
        public DateTime StartDate { get; set; }
        public DateTime EndDate { get; set; }
        public string ServiceNameEn { get; set; }
        public string ServiceDescEn { get; set; }
        public string DeviceNameEn { get; set; }
        public string DeviceNameAr { get; set; }
        public int? SessionCount { get; set; }
        public string DescAr { get; set; }
        public string DescEn { get; set; }
        public int OfferSubCategoryID { get; set; }


        public string ServiceNameAr { get; set; }
        public string ServiceDescAr { get; set; }

    }
    public class UpdateHealthEntityOffer: CreateHealthEntityOffersDTO
    {
        public int OfferId { get; set; }
        public string Doctor_Comment { get; set; }
        public string CS_Comment { get; set; }
        public int OfferStatus { get; set; }

    }
    public class HealthEntityOffer
    {
        public int offerId { set; get; }
    }
    public class HelthEntityOfferGallaryInputDto
    {
        [Required]
        public int ClinicOfferGalleryId { get; set; }
    }
}
