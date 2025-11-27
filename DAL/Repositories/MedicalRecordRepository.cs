using EgyptionPioneersProject.Data;
using EgyptionPioneersProject.Models;
using Microsoft.EntityFrameworkCore;

namespace EgyptionPioneersProject.Repositories
{
    public interface IMedicalRecordRepository : IRepository<MedicalRecord>
    {
        Task<List<MedicalRecord>> GetByPatientIdAsync(int patientId);
    }

    public class MedicalRecordRepository : Repository<MedicalRecord>, IMedicalRecordRepository
    {
        public MedicalRecordRepository(AppDbContext context) : base(context) { }

        public async Task<List<MedicalRecord>> GetByPatientIdAsync(int patientId)
            => await _dbSet.Where(m => m.P_Id == patientId).ToListAsync();
    }

}
