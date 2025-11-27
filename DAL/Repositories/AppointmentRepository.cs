using EgyptionPioneersProject.Data;
using EgyptionPioneersProject.Models;
using Microsoft.EntityFrameworkCore;

namespace EgyptionPioneersProject.Repositories
{
    public interface IAppointmentRepository : IRepository<Appointment>
    {
        Task<List<Appointment>> GetByPatientIdAsync(int patientId);
        Task<List<Appointment>> GetByDoctorIdAsync(int doctorId);
    }

    public class AppointmentRepository : Repository<Appointment>, IAppointmentRepository
    {
        public AppointmentRepository(AppDbContext context) : base(context) { }

        public async Task<List<Appointment>> GetByPatientIdAsync(int patientId)
            => await _dbSet.Where(a => a.Ap_Id == patientId).ToListAsync();

        public async Task<List<Appointment>> GetByDoctorIdAsync(int doctorId)
            => await _dbSet.Where(a => a.D_Id == doctorId).ToListAsync();
    }

}
