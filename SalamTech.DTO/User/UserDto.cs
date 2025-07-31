using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text;

namespace SalamTech.DTO
{
    public class CreateUserDto
    {

        public string Email { get; set; }
        [Required]
        public string Phone { get; set; }

        [Required]
        public string Password { get; set; }
        [Required]
        public string Name { get; set; }
        [Required]
        public int UserTypeId { get; set; }

    }

    public class GetUserDto
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public string NameAR { get; set; }
        public string Phone { get; set; }
        public string Token { get; set; }
        public string Image { get; set; }
        public int ProfileStatus { get; set; }
        public int? RoleID { get; set; }
        public string Email { get; set; }
        public int? OwnerID { get; set; }
        public int? InfoID { get; set; }
        public LabOwnerDto LabOwner { get; set; }


    }
    public class LabOwnerDto
    {
        public int? LabId { get; set; }
        public int? BranchId { get; set; }
        public int? RoleId { get; set; }
    }
    public class GetUserToken
    {

        public string Token { get; set; }

    }

    public class UserLoginDto
    {
        [Required]
        public string Phone { get; set; }
        [Required]
        public string Password { get; set; }
        [Required]
        public int UserTypeId { get; set; }
        public string  FCM { get; set; }
         

    }
    public class UserForgetPasswordDto
    {
        [Required]
        
        public int ResetMethod { get; set; }
        public string Phone { get; set; }
        public string Email { get; set; }
        [Required]
        public int UserTypeId { get; set; }

    }
    public class VerificationCodeDto
    {
        public int Code { get; set; }
        public int UserId { get; set; }
        public int ReSendCounter { get; set; }

    }
    public class ResendCodeDTO
    {
        public string  Phone { get; set; }
       

    }
    public class UserUpdatePasswordDto
    {
        
        public int? UserId { get; set; }
        [Required]
        public string Password { get; set; }
        public string OldPassword { get; set; }


    }

    public class VerificationMessageConfigration
    {
        public string username { get; set; } = "info@salam-tech.com";
        public string password { get; set; } = "salamtech21";

        public string sender { get; set; } = "Salamtak";

        public string mobile { get; set; }

        public string lang { get; set; } = "en";




        //public string message { get; set; }
    }

    //public class SmsMessageConfigration
    //{
    //    public string username { get; set; } = "info@salam-tech.com";
    //    public string password { get; set; } = "salamtech21";
    //    public string sendername { get; set; } = "Salamtak";

    //    public string mobiles { get; set; }

    //    public string message { get; set; }
    //}
    public class VerificationMessageDto
    {
        public string AccountId { get; set; }
        public string Password { get; set; }

        public string SecureHash { get; set; }

        public SMSList SMSList { get; set; }

    }
    public class SMSList
    {
        public string SenderName { get; set; }
        public int ReceiverMSISDN { get; set; }
        public string SMSText { get; set; }

    }
    public class GetUserInfoDto
    {

        public int Id { get; set; }
        public string Email { get; set; }
        public string Phone { get; set; }
        public string Password { get; set; }
        public string Name { get; set; }
        public int UserTypeId { get; set; }
    }
    public class GetUSerNotVerify
    {
        public int Id { get; set; }
        public string Email { get; set; }
        public string Phone { get; set; }
         public string Name { get; set; }
        public int UserTypeId { get; set; }
        public bool IsVerified { get; set; }
    }
    public class GetAllCSUser
    {
        public int Id { get; set; }

    }
    public class CreateUserByCSDto
    {
        
        public string Email { get; set; }
        [Required]
        public string Phone { get; set; }

        [Required]
        public string Password { get; set; }
        [Required]
        public string Name { get; set; }
        [Required]
        public int UserTypeId { get; set; }
        public int? CreatedBy { get; set; }
        public bool IsVerified { get; set; }
        public bool Inactive { get; set; }



    }


    public class NotificationDTO
    {
        public int NotificationCount { get; set; }
        public int DoctorResponseCount { get; set; }
    }



    public class SMSRequestData
    {
        public string AccountId { get; set; }
        public string Password { get; set; }
        public string SecretKey { get; set; }
        public string SenderName { get; set; }
        public string Mobiles { get; set; }
        public string Message { get; set; }
    }
    public class GetAllUserTypesDto
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public int UserTypeId { get; set; }
        public string Image { get; set; }
        public bool active { get; set; }

    }



}
