using System;
using System.Collections.Generic;
using System.Text;

namespace SalamTech.DTO.Validation
{
   public class ValidationImageDto
    {
        public decimal ImageSize { get; set; } 
        public List<string> ImageExtensions { get; set; }
        public string ExtensionErrorMessage { get; set; }
        public string SizeErrorMessage { get; set; }

    }
}
