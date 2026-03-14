using System;
using System.Collections.Generic;
using System.Text;

namespace SalamTech.DTO.ImportHealthEntity
{
    public class ImportHealthEntityExcelDto
    {
        public string NationalId { get; set; }
        public string HealthEntityNameAr { get; set; }
        public string CityName { get; set; }
        public string AreaName { get; set; }
        public string Address { get; set; }
        public string BlockNo { get; set; }
        public string FloorNo { get; set; }
        public string ApartmentNo { get; set; }
        public string Street { get; set; }
        public string MobilePhone1 { get; set; }
        public string MobilePhone2 { get; set; }
        public string MobilePhone3 { get; set; }
        public string MobilePhone4 { get; set; }
        public string MobilePhone5 { get; set; }
        public string Days { get; set; } // Semicolon-separated Arabic day names
        public string StartTimes { get; set; } // Semicolon-separated times
        public string EndTimes { get; set; } // Semicolon-separated times
        public string BookingFees { get; set; } // Semicolon-separated fees
    }

    public class ImportHealthEntityResultDto
    {
        public int TotalRecords { get; set; }
        public int SuccessCount { get; set; }
        public int ErrorCount { get; set; }
        public List<string> ErrorMessages { get; set; } = new List<string>();
    }
}
