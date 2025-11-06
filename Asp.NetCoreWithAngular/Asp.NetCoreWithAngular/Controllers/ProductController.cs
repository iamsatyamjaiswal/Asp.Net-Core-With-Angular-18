using Asp.NetCoreWithAngular.Model;
using Asp.NetCoreWithAngular.Repository;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using System.Runtime.InteropServices;

namespace Asp.NetCoreWithAngular.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class ProductController : ControllerBase
    {
        private readonly ProductRepository _ProductRepository;
        public ProductController(ProductRepository productRepository)
        {
            this._ProductRepository = productRepository;
        }
        [HttpGet]
        public async Task<ActionResult> Productlist()
        {
            var allProduct = await _ProductRepository.getAllProduct();
            return Ok(allProduct);
        }
        [HttpPost]
        public async Task<ActionResult> AddProduct(Product vm)
        {
            await _ProductRepository.SaveProduct(vm);
            return Ok(vm);
        }

        [HttpPut("{id}")]
        public async Task<ActionResult> updateProduct(int id, [FromBody] Product vm)
        {
            await _ProductRepository.updateProduct(id, vm);
            return Ok(vm);
        }

        [HttpDelete("{id}")]
        public async Task<ActionResult> deleteProduct(int id)
        {
            await _ProductRepository.deleteProduct(id);
            return Ok();
        }
    }
}
