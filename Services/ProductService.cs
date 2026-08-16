using WebApplication6.Models;
using WebApplication6.Repo.Interfaces;
using WebApplication6.Services.Interfaces;

namespace WebApplication6.Services
{
    public class ProductService: IProductService
    {
        private readonly IProductRepo _repo;

        public ProductService(IProductRepo repo)
        {
            _repo = repo;
        }

        public Product CreateProduct(Product product)
        {
            return _repo.CreateProduct(product);
        }

        public PagedResult<Product> GetAll(ProductFilter param)
        {
            return _repo.GetAll(param);
        }
    }
}
