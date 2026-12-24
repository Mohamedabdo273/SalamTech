using System.Threading.Tasks;

namespace SalamTech.BLL
{
    public interface IHealthEntityAccessService
    {
        /// <summary>True if the given user is a doctor linked to this HealthEntity and it is the doctor's own clinic (not part of a polyclinic/hospital).</summary>
        Task<bool> IsOwnerOfHealthEntityAsync(int userId, int healthEntityId);

        /// <summary>True if the user owns this clinic or is an active employee of it (day-to-day operations such as dispensing stock).</summary>
        Task<bool> CanOperateHealthEntityAsync(int userId, int healthEntityId);

        /// <summary>True if the given user is the same person as this employee record.</summary>
        Task<bool> IsSameEmployeeAsync(int userId, int employeeId);
    }
}
