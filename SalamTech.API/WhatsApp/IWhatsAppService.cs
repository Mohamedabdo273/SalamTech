using System.Threading.Tasks;
using SalamTech.DTO.WhatsAppRequest;

namespace SalamTech.API.WhatsApp
{
    public interface IWhatsAppService
    {
        Task<bool> SendOtpAsync(WhatsAppOtpRequestDto request);
    }
}
