using System.Threading.Tasks;

namespace SalamTech.BLL.Interfaces
{
    public interface IZohoTokenService
    {
        Task<string> GetAccessTokenAsync();
        Task<string> ForceRefreshAsync();
    }
}
