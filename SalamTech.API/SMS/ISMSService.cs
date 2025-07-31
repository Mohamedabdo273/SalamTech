using SalamTech.DTO.SMSRequest;
using System;
using System.Collections.Generic;
using System.Text;
using System.Threading.Tasks;

namespace SalamTech.API.SMS
{
    public interface ISMSService
    {
        Task<bool> SendSMSAsync(SMSRequestDto sMSRequestDto);

    }
}
