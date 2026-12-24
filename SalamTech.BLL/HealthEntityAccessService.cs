using Microsoft.EntityFrameworkCore;
using SalamTech.Core.Entities;
using SalamTech.Repositroy.Base;
using System.Threading.Tasks;

namespace SalamTech.BLL
{
    public class HealthEntityAccessService : IHealthEntityAccessService
    {
        private readonly IRepository<Doctor> _doctorRepository;
        private readonly IRepository<HealthEntityDoctor> _healthEntityDoctorRepository;
        private readonly IRepository<Employee> _employeeRepository;

        public HealthEntityAccessService(
            IRepository<Doctor> doctorRepository,
            IRepository<HealthEntityDoctor> healthEntityDoctorRepository,
            IRepository<Employee> employeeRepository)
        {
            _doctorRepository = doctorRepository;
            _healthEntityDoctorRepository = healthEntityDoctorRepository;
            _employeeRepository = employeeRepository;
        }

        public async Task<bool> IsOwnerOfHealthEntityAsync(int userId, int healthEntityId)
        {
            if (userId <= 0)
                return false;

            var doctor = await _doctorRepository.GetAsync(d => d.UserId == userId);
            if (doctor == null)
                return false;

            // Clinics inside a polyclinic or hospital belong to that facility, not to the doctor
            return await _healthEntityDoctorRepository
                .Where(h => h.DoctorId == doctor.Id && h.HealthEntityId == healthEntityId
                    && h.HealthEntity.Poly_infoID == null && h.HealthEntity.Hospital_InfoID == null)
                .AnyAsync();
        }

        public async Task<bool> CanOperateHealthEntityAsync(int userId, int healthEntityId)
        {
            if (userId <= 0)
                return false;

            var isEmployee = await _employeeRepository
                .Where(e => e.UserId == userId && e.HealthEntityId == healthEntityId && e.IsActive)
                .AnyAsync();

            return isEmployee || await IsOwnerOfHealthEntityAsync(userId, healthEntityId);
        }

        public async Task<bool> IsSameEmployeeAsync(int userId, int employeeId)
        {
            if (userId <= 0)
                return false;

            var employee = _employeeRepository.GetById(employeeId);
            return employee != null && employee.UserId == userId;
        }
    }
}
