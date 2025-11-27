using EgyptionPioneersProject.Data;
using EgyptionPioneersProject.Models;

namespace EgyptionPioneersProject.Repositories
{
    public interface ISymptomRepository : IRepository<Symptom> { }

    public class SymptomRepository : Repository<Symptom>, ISymptomRepository
    {
        public SymptomRepository(AppDbContext context) : base(context) { }
    }

}
