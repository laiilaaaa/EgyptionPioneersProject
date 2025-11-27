using EgyptionPioneersProject.Data;

namespace EgyptionPioneersProject.Repositories
{
    public interface IProductRepository : IRepository<Product> { }

    public class ProductRepository : Repository<Product>, IProductRepository
    {
        public ProductRepository(AppDbContext context) : base(context) { }
    }

}
