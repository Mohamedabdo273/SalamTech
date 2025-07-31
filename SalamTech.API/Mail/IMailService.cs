using SalamTech.DTO.MailRequest;
using System;
using System.Collections.Generic;
using System.Text;
using System.Threading.Tasks;

namespace SalamTech.API.Mail
{
    public interface IMailService
    {
        Task<bool> SendEmailAsync(MailRequestDto mailRequest);

    }
}
