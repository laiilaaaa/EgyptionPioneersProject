using EgyptionPioneersProject.Data;
using EgyptionPioneersProject.Models;
using Microsoft.EntityFrameworkCore;

namespace EgyptionPioneersProject.Repositories
{
    public interface IDiseaseRepository : IRepository<Disease>
    {
        Task<Disease?> GetByNameAsync(string name);
    }

    public class DiseaseRepository : Repository<Disease>, IDiseaseRepository
    {
        public DiseaseRepository(AppDbContext context) : base(context) { }

        public async Task<Disease?> GetByNameAsync(string name)
            => await _dbSet.FirstOrDefaultAsync(d => d.Dis_Name == name);
    }

}
