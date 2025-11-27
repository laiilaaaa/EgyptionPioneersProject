using EgyptionPioneersProject.Data;
using EgyptionPioneersProject.Models;
using Microsoft.EntityFrameworkCore;

namespace EgyptionPioneersProject.Repositories
{
    public interface IDoctorRepository : IRepository<Doctor>
    {
        Task<List<Doctor>> GetBySpecializationAsync(string specialization);
    }

    public class DoctorRepository : Repository<Doctor>, IDoctorRepository
    {
        public DoctorRepository(AppDbContext context) : base(context) { }

        public async Task<List<Doctor>> GetBySpecializationAsync(string specialization)
        {
            return await _dbSet.Where(d => d.D_Specialization == specialization).ToListAsync();
        }
    }

}
