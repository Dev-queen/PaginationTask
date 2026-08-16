using WebApplication6.Models;

namespace WebApplication6.Repo.Interfaces
{
    public interface IProductRepo
    {
        public Product CreateProduct(Product product);
        public PagedResult<Product> GetAll(ProductFilter param);
    }
}
