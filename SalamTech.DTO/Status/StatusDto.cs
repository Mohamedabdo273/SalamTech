using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text;

namespace SalamTech.DTO.Status
{
   
    public class GetStatusDto
    {
        public int Id { get; set; }
        public string Name { get; set; }
    }
    //public class GetAppVersion
    //{
    //    public int ID { get; set; }
    //    public string AndroidVersion { get; set; }
    //    public string IOSVersion { get; set; }
    //    public bool IsMandatory { get; set; }
    //}

}
