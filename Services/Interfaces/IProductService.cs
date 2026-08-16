using WebApplication6.Models;

namespace WebApplication6.Services.Interfaces
{
    public interface IProductService
    {
        public Product CreateProduct(Product product);
        public PagedResult<Product> GetAll(ProductFilter param);
    }
}
