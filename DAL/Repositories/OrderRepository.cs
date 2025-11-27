using EgyptionPioneersProject.Data;
using Microsoft.EntityFrameworkCore;

namespace EgyptionPioneersProject.Repositories
{
    public interface IOrderRepository : IRepository<Order>
    {
        Task<List<Order>> GetByPatientIdAsync(int patientId);
    }

    public class OrderRepository : Repository<Order>, IOrderRepository
    {
        public OrderRepository(AppDbContext context) : base(context) { }

        public async Task<List<Order>> GetByPatientIdAsync(int patientId)
            => await _dbSet.Where(o => o.P_Id == patientId).ToListAsync();
    }

}
