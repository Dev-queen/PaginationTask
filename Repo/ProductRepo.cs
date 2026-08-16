using WebApplication6.Models;
using WebApplication6.Repo.Interfaces;

namespace WebApplication6.Repo
{
    public class ProductRepo : IProductRepo
    {
        private List<Product> _products = new List<Product>();

        public Product CreateProduct(Product product)
        {
            _products.Add(product); 

            return product;
        }

        public PagedResult<Product> GetAll(ProductFilter param)
        {
            IEnumerable<Product> products = _products;

            if (!string.IsNullOrEmpty(param.Search))
            {
                products = products.Where(p => p.Name.Contains(param.Search, StringComparison.OrdinalIgnoreCase));
            }

            if (param.IsAvalaible.HasValue)
            {
                products = products.Where(p => p.IsAvaliable == param.IsAvalaible);
            }

            if (param.Price.HasValue)
            {
                products = products.Where(p => p.Price ==  param.Price);
            }

            var allowedSort =
                new Dictionary<string, Func<Product, object>>
                {
                    ["Name"] = p => p.Name,
                    ["Price"] = p => p.Price,
                    ["IsAvaliable"] = p => p.IsAvaliable
                };

            if (allowedSort.TryGetValue(
                    param.SortBy ?? "Price", out var keySelector))
            {
                products = param.Order == "desc"
                    ? products.OrderByDescending(keySelector)
                    : products.OrderBy(keySelector);
            }

            products = products.OrderByDescending(p => p.Name);

            products = products.Skip((param.Page - 1) * param.PageSize).Take(param.PageSize).ToList();

            return new PagedResult<Product>
            {
                Data = products,
                Page = param.Page,
                PageSize = param.PageSize,
                TotalCount = _products.Count()
            };
        }
    }
}
