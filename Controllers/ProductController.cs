using Microsoft.AspNetCore.Mvc;
using WebApplication6.Models;
using WebApplication6.Services.Interfaces;

namespace WebApplication6.Controllers
{
    [ApiController]
    [Route("/api/product")]
    public class ProductController: ControllerBase
    {
        private IProductService _productService;

        public ProductController(IProductService productService) 
        {
            _productService = productService;
        }


        [HttpPost]
        public ActionResult CreateProduct(Product newProduct)
        {
            return Ok(_productService.CreateProduct(newProduct));
        }

        [HttpGet]
        public ActionResult GetAll([FromQuery] ProductFilter param)
        {
            return Ok(_productService.GetAll(param));
        }


    }
}
