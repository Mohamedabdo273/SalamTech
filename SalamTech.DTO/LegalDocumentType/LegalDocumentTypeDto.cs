using System;
using System.Collections.Generic;
using System.Text;

namespace SalamTech.DTO.LegalDocumentType
{
  public  class GetLegalDocumentTypeDto
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public string Doc_Desc { get; set; }
        public bool Csdocumnet { get; set; }
        public bool Inactive { get; set; }


    }
}
