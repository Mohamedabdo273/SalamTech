using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text;

namespace SalamTech.DTO
{
    public class NotificationsDto
    {

        public int Id { get; set; }
        public int UserID { get; set; }
        public string Message { get; set; }
        public DateTime SentDate { get; set; }
        public bool IsSeen { get; set; }
        public string Title { get; set; }
    }






    //public class GetAreaInfoDto
    //{
    //    public int Id { get; set; }
    //    public string Name { get; set; }
    //    public int cityId { get; set; }
    //}



}
