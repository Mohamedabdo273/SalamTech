using System.Threading.Tasks;

namespace SalamTech.BLL.Interfaces
{
    public interface IZohoTokenService
    {
        Task<string> GetAccessTokenAsync();
        Task<string> ForceRefreshAsync();

        /// <summary>
        /// Call when Zoho answered INVALID_TOKEN for <paramref name="rejectedToken"/>: drops it and returns a new token.
        /// If another request already replaced it, the newer cached token is returned without a second refresh.
        /// </summary>
        Task<string> RefreshAfterRejectionAsync(string rejectedToken);
    }
}
