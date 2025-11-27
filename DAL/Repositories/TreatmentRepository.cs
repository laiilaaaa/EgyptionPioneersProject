using EgyptionPioneersProject.Data;
using EgyptionPioneersProject.Models;

namespace EgyptionPioneersProject.Repositories
{
    public interface ITreatmentRepository : IRepository<Treatment> { }

    public class TreatmentRepository : Repository<Treatment>, ITreatmentRepository
    {
        public TreatmentRepository(AppDbContext context) : base(context) { }
    }

}
