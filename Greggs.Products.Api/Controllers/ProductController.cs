// Controllers/ProductController.cs
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Logging;
using Greggs.Products.Api.Models;
using Greggs.Products.Api.Services;
using System.Net.Mime;

namespace Greggs.Products.Api.Controllers
{
    [ApiController]
    [Route("product")]
    [Produces(MediaTypeNames.Application.Json)]
    public class ProductController : ControllerBase
    {
        private readonly IProductService _productService;
        private readonly ILogger<ProductController> _logger;

        public ProductController(IProductService productService, ILogger<ProductController> logger)
        {
            _productService = productService;
            _logger = logger;
        }

        // GET /product?pageStart=0&pageSize=5&currency=GBP|EUR
        [HttpGet]
        [ProducesResponseType(typeof(PagedResult<ProductDto>), 200)]
        public IActionResult Get([FromQuery] int pageStart = 0, [FromQuery] int pageSize = 5, [FromQuery] string currency = "GBP")
        {
            var products = _productService.GetProducts(pageStart, pageSize, currency);
            return Ok(products);
        }

        // GET /product/{id}?currency=GBP|EUR
        [HttpGet("{id:int}")]
        [ProducesResponseType(typeof(ProductDto), 200)]
        [ProducesResponseType(404)]
        public IActionResult GetById([FromRoute] int id, [FromQuery] string currency = "GBP")
        {
            var product = _productService.GetById(id, currency);
            if (product == null) return NotFound();
            return Ok(product);
        }

        // POST /product
        [HttpPost]
        [ProducesResponseType(typeof(ProductDto), 201)]
        [ProducesResponseType(400)]
        public IActionResult Create([FromBody] ProductCreateUpdateDto dto, [FromQuery] string currency = "GBP")
        {
            if (!ModelState.IsValid) return ValidationProblem(ModelState);

            var created = _productService.Create(dto, currency);
            return CreatedAtAction(nameof(GetById), new { id = created.Id, currency }, created);
        }

        // PUT /product/{id}
        [HttpPut("{id:int}")]
        [ProducesResponseType(204)]
        [ProducesResponseType(404)]
        [ProducesResponseType(400)]
        public IActionResult Update([FromRoute] int id, [FromBody] ProductCreateUpdateDto dto)
        {
            if (!ModelState.IsValid) return ValidationProblem(ModelState);

            var ok = _productService.Update(id, dto);
            if (!ok) return NotFound();
            return NoContent();
        }

        // DELETE /product/{id}
        [HttpDelete("{id:int}")]
        [ProducesResponseType(204)]
        [ProducesResponseType(404)]
        public IActionResult Delete([FromRoute] int id)
        {
            var ok = _productService.Delete(id);
            if (!ok) return NotFound();
            return NoContent();
        }

        // GET /product/search?name=roll&minPrice=1&maxPrice=2&pageStart=0&pageSize=5&currency=EUR
        [HttpGet("search")]
        [ProducesResponseType(typeof(PagedResult<ProductDto>), 200)]
        public IActionResult Search(
            [FromQuery] string name = null,
            [FromQuery] decimal? minPrice = null,
            [FromQuery] decimal? maxPrice = null,
            [FromQuery] int pageStart = 0,
            [FromQuery] int pageSize = 5,
            [FromQuery] string currency = "GBP")
        {
            var result = _productService.Search(name, minPrice, maxPrice, pageStart, pageSize, currency);
            return Ok(result);
        }
    }
}
